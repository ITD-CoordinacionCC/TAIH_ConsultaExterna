using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class CitasControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Recepcion = UsuariosPrueba.RecepcionCitas;
    private const string Diego = UsuariosPrueba.MedicoCitas + "|2026-12-11|";
    private const string Vigente = PacientesPrueba.ClaveVigente;
    private const string RecepcionReprogramar = UsuariosPrueba.RecepcionReprogramar;
    private const string Elena = UsuariosPrueba.MedicoReprogramacion + "|2026-12-14|";
    private const string RecepcionLlegada = UsuariosPrueba.RecepcionLlegada;
    private const string RamiroHoy = UsuariosPrueba.MedicoLlegada + "|2026-12-10|";
    private const string RamiroOtroDia = UsuariosPrueba.MedicoLlegada + "|2026-12-17|";
    private const string RecepcionCancelar = UsuariosPrueba.RecepcionCancelar;
    private const string Sergio = UsuariosPrueba.MedicoDeCancelaciones + "|2026-12-16|";
    private const string Motivo = "El paciente ya no puede asistir";

    /// <summary>
    /// CU-04 · Agendar cita. El reloj marca el 2026-12-10 a las 09:00 en Durango. El médico de las
    /// citas atiende el 2026-12-11 y su espacio de 08:30 ya está ocupado; el de las 08:00 del
    /// 2026-12-10 ya pasó. Al final se revisa el espacio: los rechazos no guardan ninguna cita ni lo ocupan.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, Vigente, Diego + "08:00", "Dolor de cabeza", HttpStatusCode.Created,
        "2026-12-11 08:00:00-08:30:00 Diego Salas Rey Consultorio 10", "1 citas · ocupado")]
    [InlineData(Recepcion, PacientesPrueba.ClaveSinVigencia, Diego + "10:30", "Revisión", HttpStatusCode.BadRequest,
        MensajesError.PacienteSinVigencia, "0 citas · libre")]
    [InlineData(Recepcion, PacientesPrueba.ClaveDesconocida, Diego + "10:30", "Revisión", HttpStatusCode.NotFound,
        MensajesError.PacienteNoRegistrado, "0 citas · libre")]
    [InlineData(Recepcion, PacientesPrueba.ClaveConError, Diego + "10:30", "Revisión", HttpStatusCode.ServiceUnavailable,
        MensajesError.TrabajoSocialNoDisponible, "0 citas · libre")]
    [InlineData(Recepcion, Vigente, SolicitudCita.EspacioInexistente, "Revisión", HttpStatusCode.NotFound,
        MensajesError.EspacioNoEncontrado, "0 citas · sin espacio")]
    [InlineData(Recepcion, Vigente, UsuariosPrueba.MedicoTraumaManana + "|2026-12-10|08:00", "Revisión", HttpStatusCode.BadRequest,
        MensajesError.EspacioPasado, "0 citas · libre")]
    [InlineData(Recepcion, Vigente, Diego + "08:30", "Revisión", HttpStatusCode.Conflict,
        MensajesError.EspacioOcupado, "0 citas · ocupado")]
    [InlineData(Recepcion, Vigente, Diego + "10:30", "", HttpStatusCode.BadRequest,
        "El campo motivo es obligatorio.", "0 citas · libre")]
    [InlineData(Recepcion, Vigente, Diego + "10:30", "#201", HttpStatusCode.BadRequest,
        "El campo motivo admite como máximo 200 caracteres.", "0 citas · libre")]
    [InlineData(Recepcion, "", Diego + "10:30", "Revisión", HttpStatusCode.BadRequest,
        "El campo clavePaciente es obligatorio.", "0 citas · libre")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, Vigente, Diego + "10:30", "Revisión", HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, "0 citas · libre")]
    public async Task AgendarCita(
        string usuario, string paciente, string espacio, string motivo, HttpStatusCode codigo, string resultado, string estadoEspacio)
    {
        var solicitud = new SolicitudCita(paciente, espacio, motivo);
        var claveEspacio = await solicitud.ClaveEspacioAsync(fabrica.CadenaConexion);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Citas, solicitud.Cuerpo(claveEspacio));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCita.Resumir(json));
        Assert.Equal(estadoEspacio, await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio!.Value));
    }

    /// <summary>
    /// CU-05 · Reprogramar cita. La cita se indica por el espacio que ocupa (<c>Médico|fecha|hora</c>).
    /// La médica de las reprogramaciones atiende el 2026-12-14; su cita de las 09:00 está EnEspera y el
    /// espacio de las 08:00 del 2026-12-10 ya pasó. Al final se revisan el espacio de la cita y el nuevo:
    /// los rechazos no mueven la cita ni cambian los espacios.
    /// </summary>
    [Theory]
    [InlineData(RecepcionReprogramar, Elena + "08:00", Elena + "10:00", HttpStatusCode.OK,
        "2026-12-14 10:00:00-10:30:00 Elena Vargas Ruiz Consultorio 8", "0 citas · libre → 1 citas · ocupado")]
    [InlineData(RecepcionReprogramar, Elena + "08:30", Elena + "09:00", HttpStatusCode.Conflict,
        MensajesError.EspacioOcupado, "1 citas · ocupado → 1 citas · ocupado")]
    [InlineData(RecepcionReprogramar, Elena + "08:30", Elena + "08:30", HttpStatusCode.Conflict,
        MensajesError.EspacioOcupado, "1 citas · ocupado → 1 citas · ocupado")]
    [InlineData(RecepcionReprogramar, Elena + "09:00", Elena + "11:30", HttpStatusCode.BadRequest,
        MensajesError.CitaNoAgendada, "1 citas · ocupado → 0 citas · libre")]
    [InlineData(RecepcionReprogramar, Elena + "08:30", UsuariosPrueba.MedicoTraumaManana + "|2026-12-10|08:00", HttpStatusCode.BadRequest,
        MensajesError.EspacioPasado, "1 citas · ocupado → 0 citas · libre")]
    [InlineData(RecepcionReprogramar, SolicitudCita.EspacioInexistente, Elena + "11:30", HttpStatusCode.NotFound,
        MensajesError.CitaNoEncontrada, "0 citas · libre")]
    [InlineData(RecepcionReprogramar, Elena + "08:30", SolicitudCita.EspacioInexistente, HttpStatusCode.NotFound,
        MensajesError.EspacioNoEncontrado, "1 citas · ocupado → 0 citas · sin espacio")]
    [InlineData(RecepcionReprogramar, Elena + "08:30", "", HttpStatusCode.BadRequest,
        "El campo claveEspacio es obligatorio.", "1 citas · ocupado")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, Elena + "08:30", Elena + "11:30", HttpStatusCode.Forbidden,
        MensajesError.SinPermiso, "1 citas · ocupado → 0 citas · libre")]
    public async Task ReprogramarCita(
        string usuario, string cita, string espacio, HttpStatusCode codigo, string resultado, string estadoEspacios)
    {
        var espacioActual = cita == SolicitudCita.EspacioInexistente ? null : await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita);
        var claveCita = espacioActual is { } actual ? await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, actual) : Guid.NewGuid();
        var espacioNuevo = await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, espacio);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Reprogramacion(claveCita), new { claveEspacio = espacioNuevo });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCita.Resumir(json));
        Assert.Equal(estadoEspacios, await EstadoEspaciosAsync(espacioActual, espacioNuevo));
    }

    /// <summary>
    /// Búsqueda de las citas de un paciente para elegir la que se reprograma o a la que llegó: solo las
    /// agendadas, en orden de fecha y hora, y con <c>soloHoy</c> solo las del 2026-12-10. El paciente
    /// del listado tiene una cita agendada y otra cancelada el 2026-12-14; el del listado de hoy, una
    /// agendada hoy y otra el 2026-12-17.
    /// </summary>
    [Theory]
    [InlineData(RecepcionReprogramar, PacientesPrueba.ClaveListado, false, HttpStatusCode.OK,
        "2026-12-14 12:00:00-12:30:00 Elena Vargas Ruiz Consultorio 8")]
    [InlineData(RecepcionReprogramar, PacientesPrueba.ClaveListadoHoy, false, HttpStatusCode.OK,
        "2026-12-10 10:00:00-10:30:00 Ramiro Lugo Paz Consultorio 3; 2026-12-17 08:30:00-09:00:00 Ramiro Lugo Paz Consultorio 3")]
    [InlineData(RecepcionReprogramar, PacientesPrueba.ClaveListadoHoy, true, HttpStatusCode.OK,
        "2026-12-10 10:00:00-10:30:00 Ramiro Lugo Paz Consultorio 3")]
    [InlineData(RecepcionReprogramar, PacientesPrueba.ClaveListado, true, HttpStatusCode.OK, "")]
    [InlineData(RecepcionReprogramar, PacientesPrueba.ClaveDesconocida, false, HttpStatusCode.OK, "")]
    [InlineData(RecepcionReprogramar, "", false, HttpStatusCode.BadRequest, "El campo clavePaciente es obligatorio.")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, PacientesPrueba.ClaveListado, false, HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ListarCitasPaciente(string usuario, string paciente, bool soloHoy, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.GetAsync($"{Rutas.Citas}?clavePaciente={paciente}&soloHoy={soloHoy}");

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, SolicitudCita.ResumirLista(json));
    }

    /// <summary>
    /// CU-07 · Registrar llegada. La cita se indica por el espacio que ocupa (<c>Médico|fecha|hora</c>).
    /// Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). El médico de las llegadas tiene hoy citas
    /// agendadas a las 08:00 y 08:30 y una en espera a las 09:00, y otra agendada el 2026-12-17. Al
    /// final se revisa la cita: los rechazos no cambian su estado ni guardan la llegada.
    /// </summary>
    [Theory]
    [InlineData(RecepcionLlegada, RamiroHoy + "08:00", HttpStatusCode.OK, "EN_ESPERA 2026-12-10T15:00:00Z", "EnEspera · 2026-12-10T15:00:00Z")]
    [InlineData(RecepcionLlegada, RamiroHoy + "09:00", HttpStatusCode.BadRequest, MensajesError.CitaNoAgendada, "EnEspera · sin llegada")]
    [InlineData(RecepcionLlegada, RamiroOtroDia + "08:00", HttpStatusCode.BadRequest, MensajesError.CitaNoEsDeHoy, "Agendada · sin llegada")]
    [InlineData(RecepcionLlegada, SolicitudCita.EspacioInexistente, HttpStatusCode.NotFound, MensajesError.CitaNoEncontrada, "sin cita")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, RamiroHoy + "08:30", HttpStatusCode.Forbidden, MensajesError.SinPermiso, "Agendada · sin llegada")]
    public async Task RegistrarLlegada(string usuario, string cita, HttpStatusCode codigo, string resultado, string estadoCita)
    {
        var espacio = cita == SolicitudCita.EspacioInexistente ? null : await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita);
        var claveCita = espacio is { } ocupado ? await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, ocupado) : Guid.NewGuid();
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Llegada(claveCita), new { });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, ResumirLlegada(json, claveCita));
        Assert.Equal(estadoCita, await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, claveCita));
    }

    /// <summary>
    /// CU-06 · Cancelar cita. La cita se indica por el espacio que ocupa (<c>Médico|fecha|hora</c>).
    /// Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). El médico de las cancelaciones tiene el
    /// 2026-12-16 citas agendadas a las 08:00 y 08:30 y una en espera a las 09:00. El motivo se guarda
    /// sin espacios a los lados. Al final se revisan la cita y su espacio: los rechazos no cancelan la
    /// cita ni liberan el espacio.
    /// </summary>
    [Theory]
    [InlineData(RecepcionCancelar, Sergio + "08:00", " " + Motivo + " ", HttpStatusCode.OK,
        "CANCELADA " + Motivo + " 2026-12-10T15:00:00Z", "Cancelada · " + Motivo + " · 2026-12-10T15:00:00Z · libre")]
    [InlineData(RecepcionCancelar, Sergio + "08:30", " ", HttpStatusCode.BadRequest, "El campo motivo es obligatorio.", "Agendada · - · - · ocupado")]
    [InlineData(RecepcionCancelar, Sergio + "09:00", Motivo, HttpStatusCode.BadRequest, MensajesError.CitaNoAgendada, "EnEspera · - · - · ocupado")]
    [InlineData(RecepcionCancelar, SolicitudCita.EspacioInexistente, Motivo, HttpStatusCode.NotFound, MensajesError.CitaNoEncontrada, "sin cita")]
    [InlineData(UsuariosPrueba.MedicoSinPermisoCitas, Sergio + "08:30", Motivo, HttpStatusCode.Forbidden, MensajesError.SinPermiso,
        "Agendada · - · - · ocupado")]
    public async Task CancelarCita(string usuario, string cita, string motivo, HttpStatusCode codigo, string resultado, string guardada)
    {
        var espacio = cita == SolicitudCita.EspacioInexistente ? null : await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita);
        var claveCita = espacio is { } ocupado ? await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, ocupado) : Guid.NewGuid();
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Cancelacion(claveCita), new { motivo });

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, ResumirCancelacion(json, claveCita));
        Assert.Equal(guardada, await ConsultasPrueba.CancelacionAsync(fabrica.CadenaConexion, claveCita));
    }

    /// <summary>Ningún endpoint de citas responde sin token.</summary>
    [Theory]
    [InlineData("POST", Rutas.Citas)]
    [InlineData("GET", Rutas.Citas + "?clavePaciente=" + PacientesPrueba.ClaveListado)]
    [InlineData("POST", Rutas.Citas + "/" + PacientesPrueba.ClaveListado + "/reprogramacion")]
    [InlineData("POST", Rutas.Citas + "/" + PacientesPrueba.ClaveListado + "/llegada")]
    [InlineData("POST", Rutas.Citas + "/" + PacientesPrueba.ClaveListado + "/cancelacion")]
    public async Task Citas_SinToken_Regresa401(string metodo, string ruta)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());

        using var respuesta = metodo == "GET" ? await cliente.GetAsync(ruta) : await cliente.PostJsonAsync(ruta, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }

    /// <summary>El estado del espacio actual de la cita y el del nuevo, los que existan, separados por " → ".</summary>
    private async Task<string> EstadoEspaciosAsync(Guid? actual, Guid? nuevo)
    {
        var estados = new List<string>();
        foreach (var espacio in new List<Guid?> { actual, nuevo }.OfType<Guid>())
        {
            estados.Add(await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, espacio));
        }

        return string.Join(" → ", estados);
    }

    /// <summary>"ESTADO llegadaEn" de la cita en espera, si es la que se pidió, o los errores.</summary>
    /// <summary>"ESTADO motivo canceladaEn" de la cita cancelada, si es la pedida, o los errores.</summary>
    private static string ResumirCancelacion(System.Text.Json.JsonDocument json, Guid claveCita)
    {
        if (json.RootElement.TryGetProperty("errors", out _))
        {
            return SolicitudCita.Resumir(json);
        }

        var atributos = ApiCliente.Atributos(json);
        Assert.Equal(claveCita, atributos.GetProperty("clave").GetGuid());
        return $"{atributos.GetProperty("estado").GetString()} {atributos.GetProperty("motivo").GetString()} " +
            atributos.GetProperty("canceladaEn").GetString();
    }

    private static string ResumirLlegada(System.Text.Json.JsonDocument json, Guid claveCita)
    {
        if (json.RootElement.TryGetProperty("errors", out _))
        {
            return SolicitudCita.Resumir(json);
        }

        var atributos = ApiCliente.Atributos(json);
        Assert.Equal(claveCita, atributos.GetProperty("clave").GetGuid());
        return $"{atributos.GetProperty("estado").GetString()} {atributos.GetProperty("llegadaEn").GetString()}";
    }
}
