using System.Net;
using System.Text.Json;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

namespace ConsultaExterna.Api.Test.hubs;

public sealed class DisponibilidadHubTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Un cliente conectado por WebSocket, con el token en el query string, recibe los espacios nuevos
    /// en un solo mensaje, y para entonces ya están guardados.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionSocket, UsuariosPrueba.JefeSocket,
        "Hugo Pardo Sosa|Consultorio 4|2026-12-21|10:00|11:00|30", "Medicina Interna · 10:00:00, 10:30:00")]
    public async Task ProgramarHorario_NotificaLosEspaciosNuevosDespuesDeGuardarlos(
        string oyente, string jefe, string horario, string esperado)
    {
        var solicitud = SolicitudHorario.Desde(horario);
        var cliente = new ApiCliente(fabrica.CreateClient());
        var recibido = new TaskCompletionSource<List<JsonElement>>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = Conectar(await cliente.GetToken(oyente, UsuariosPrueba.Contrasena));
        conexion.On<List<JsonElement>>(MensajesSocket.DisponibilidadAgendaCambiada, espacios => recibido.TrySetResult(espacios));
        await conexion.StartAsync();

        await cliente.AutenticarAsync(jefe);
        var medicos = await cliente.CatalogoAsync(Rutas.Medicos);
        var consultorios = await cliente.CatalogoAsync(Rutas.Consultorios);
        using var respuesta = await cliente.PostJsonAsync(Rutas.Horarios, solicitud.Cuerpo(medicos, consultorios));
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        var espacios = await recibido.Task.WaitAsync(EsperaMaxima);
        Assert.All(espacios, espacio =>
        {
            Assert.Equal(medicos[solicitud.Medico], espacio.GetProperty("claveMedico").GetGuid());
            Assert.Equal(consultorios[solicitud.Consultorio], espacio.GetProperty("claveConsultorio").GetGuid());
            Assert.Equal(solicitud.Fecha, DateOnly.Parse(espacio.GetProperty("fecha").GetString()!));
            Assert.True(espacio.GetProperty("libre").GetBoolean());
        });
        var especialidades = espacios.Select(espacio => espacio.GetProperty("especialidad").GetString()).Distinct();
        var horas = espacios.Select(espacio => espacio.GetProperty("hora").GetString());
        Assert.Equal(esperado, $"{string.Join(", ", especialidades)} · {string.Join(", ", horas)}");
        var claves = espacios.ConvertAll(espacio => espacio.GetProperty("claveEspacio").GetGuid());
        Assert.Equal(espacios.Count, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, claves));
    }

    /// <summary>Al agendar una cita, el socket anuncia el espacio ocupado, y para entonces la cita ya está guardada.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionSocketCita, PacientesPrueba.ClaveVigente,
        UsuariosPrueba.MedicoCitas + "|2026-12-11|11:00", "Medicina Interna · 2026-12-11 11:00:00 · ocupado")]
    public async Task AgendarCita_NotificaElEspacioOcupadoDespuesDeGuardarla(
        string recepcion, string paciente, string espacio, string esperado)
    {
        var solicitud = new SolicitudCita(paciente, espacio, "Control");
        var claveEspacio = await solicitud.ClaveEspacioAsync(fabrica.CadenaConexion);
        var cliente = new ApiCliente(fabrica.CreateClient());
        var recibido = new TaskCompletionSource<List<JsonElement>>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = Conectar(await cliente.GetToken(recepcion, UsuariosPrueba.Contrasena));
        conexion.On<List<JsonElement>>(MensajesSocket.DisponibilidadAgendaCambiada, espacios => recibido.TrySetResult(espacios));
        await conexion.StartAsync();

        await cliente.AutenticarAsync(recepcion);
        using var respuesta = await cliente.PostJsonAsync(Rutas.Citas, solicitud.Cuerpo(claveEspacio));
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        var anunciado = Assert.Single(await recibido.Task.WaitAsync(EsperaMaxima));
        Assert.Equal(claveEspacio, anunciado.GetProperty("claveEspacio").GetGuid());
        var libre = anunciado.GetProperty("libre").GetBoolean() ? "libre" : "ocupado";
        Assert.Equal(esperado,
            $"{anunciado.GetProperty("especialidad").GetString()} · {anunciado.GetProperty("fecha").GetString()} " +
            $"{anunciado.GetProperty("hora").GetString()} · {libre}");
        Assert.Equal("1 citas · ocupado", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio!.Value));
    }

    /// <summary>
    /// Al reprogramar una cita, el socket anuncia en un solo mensaje el espacio que se libera y el que
    /// se ocupa, y para entonces la cita ya está en el nuevo.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionSocketReprogramar, UsuariosPrueba.MedicoReprogramacion + "|2026-12-14|10:30",
        UsuariosPrueba.MedicoReprogramacion + "|2026-12-14|11:00", "10:30:00 libre; 11:00:00 ocupado")]
    public async Task ReprogramarCita_NotificaAmbosEspaciosDespuesDeGuardarla(
        string recepcion, string cita, string espacio, string esperado)
    {
        var espacioActual = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita))!.Value;
        var espacioNuevo = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, espacio))!.Value;
        var claveCita = await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacioActual);
        var cliente = new ApiCliente(fabrica.CreateClient());
        var recibido = new TaskCompletionSource<List<JsonElement>>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = Conectar(await cliente.GetToken(recepcion, UsuariosPrueba.Contrasena));
        conexion.On<List<JsonElement>>(MensajesSocket.DisponibilidadAgendaCambiada, espacios => recibido.TrySetResult(espacios));
        await conexion.StartAsync();

        await cliente.AutenticarAsync(recepcion);
        using var respuesta = await cliente.PostJsonAsync(Rutas.Reprogramacion(claveCita), new { claveEspacio = espacioNuevo });
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var anunciados = await recibido.Task.WaitAsync(EsperaMaxima);
        Assert.Equal([espacioActual, espacioNuevo], anunciados.ConvertAll(anunciado => anunciado.GetProperty("claveEspacio").GetGuid()));
        Assert.Equal(esperado, string.Join("; ", anunciados.Select(anunciado =>
            $"{anunciado.GetProperty("hora").GetString()} {(anunciado.GetProperty("libre").GetBoolean() ? "libre" : "ocupado")}")));
        Assert.Equal(claveCita, await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacioNuevo));
    }

    [Theory]
    [InlineData(UsuariosPrueba.RecepcionSocketCancelar, UsuariosPrueba.MedicoDeCancelaciones + "|2026-12-16|09:30", "09:30:00 libre")]
    public async Task CancelarCita_NotificaElEspacioLibreDespuesDeGuardarla(string recepcion, string cita, string esperado)
    {
        var espacio = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita))!.Value;
        var claveCita = await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacio);
        var cliente = new ApiCliente(fabrica.CreateClient());
        var recibido = new TaskCompletionSource<List<JsonElement>>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var conexion = Conectar(await cliente.GetToken(recepcion, UsuariosPrueba.Contrasena));
        conexion.On<List<JsonElement>>(MensajesSocket.DisponibilidadAgendaCambiada, espacios => recibido.TrySetResult(espacios));
        await conexion.StartAsync();

        await cliente.AutenticarAsync(recepcion);
        using var respuesta = await cliente.PostJsonAsync(Rutas.Cancelacion(claveCita), new { motivo = "Ya no puede asistir" });
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var anunciados = await recibido.Task.WaitAsync(EsperaMaxima);
        Assert.Equal([espacio], anunciados.ConvertAll(anunciado => anunciado.GetProperty("claveEspacio").GetGuid()));
        Assert.Equal(esperado, string.Join("; ", anunciados.Select(anunciado =>
            $"{anunciado.GetProperty("hora").GetString()} {(anunciado.GetProperty("libre").GetBoolean() ? "libre" : "ocupado")}")));
        Assert.Equal("1 citas · libre", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, espacio));
    }

    [Theory]
    [InlineData(Rutas.NegociarHub)]
    public async Task Conectar_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await fabrica.CreateClient().PostAsync(ruta, null);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>Conexión por WebSocket al servidor de pruebas, como la abre un navegador.</summary>
    private HubConnection Conectar(string token) =>
        new HubConnectionBuilder()
            .WithUrl(
                new Uri(fabrica.Server.BaseAddress, $"{Rutas.HubDisponibilidad}?{Rutas.TokenHub}={token}"),
                opciones =>
                {
                    opciones.Transports = HttpTransportType.WebSockets;
                    opciones.SkipNegotiation = true;
                    opciones.WebSocketFactory = async (contexto, cancellationToken) =>
                        await fabrica.Server.CreateWebSocketClient().ConnectAsync(contexto.Uri, cancellationToken);
                })
            .Build();
}
