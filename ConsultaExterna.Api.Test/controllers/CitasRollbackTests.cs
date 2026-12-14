using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class CitasRollbackTests(FabricaApiConFalla fabrica) : IClassFixture<FabricaApiConFalla>
{
    /// <summary>La cita se guarda y el repositorio falla al ocupar el espacio: no queda la cita y el espacio sigue libre.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionRollbackCita, PacientesPrueba.ClaveVigente, UsuariosPrueba.MedicoCitas + "|2026-12-11|09:30")]
    public async Task AgendarCita_SiFallaAMitadDelGuardado_ElEspacioSigueLibre(string usuario, string paciente, string espacio)
    {
        var solicitud = new SolicitudCita(paciente, espacio, "Control");
        var claveEspacio = await solicitud.ClaveEspacioAsync(fabrica.CadenaConexion);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Citas, solicitud.Cuerpo(claveEspacio));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("0 citas · libre", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio!.Value));
    }

    /// <summary>
    /// La cita que atiende una solicitud de Piso Hospitalario (REC-003) se guarda y se liga a la solicitud,
    /// y el repositorio falla al ocupar el espacio: no queda la cita, el espacio sigue libre y la solicitud
    /// sigue pendiente.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionRollbackSolicitud, SolicitudesPrueba.PorAgendarRollback, UsuariosPrueba.MedicoDeLasSolicitudes + "|2026-12-23|11:00")]
    public async Task AgendarCitaDeSolicitud_SiFallaAMitadDelGuardado_LaSolicitudSiguePendiente(string usuario, string referencia, string espacio)
    {
        var claveEspacio = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, espacio))!.Value;
        var claveSolicitud = await SolicitudesPrueba.ClaveAsync(fabrica.CadenaConexion, referencia);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(
            Rutas.Citas, new { clavePaciente = PacientesPrueba.ClaveVigente, claveEspacio, motivo = SolicitudesPrueba.Motivo, claveSolicitud });

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("0 citas · libre", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, claveEspacio));
        Assert.EndsWith(" · pendiente", await SolicitudesPrueba.GuardadaAsync(fabrica.CadenaConexion, SolicitudesPrueba.ModuloOrigen, referencia));
    }

    /// <summary>La cita se mueve y el repositorio falla al liberar su espacio: la cita queda en su espacio original.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionRollbackReprogramar,
        UsuariosPrueba.MedicoReprogramacion + "|2026-12-14|09:30", UsuariosPrueba.MedicoReprogramacion + "|2026-12-14|11:30")]
    public async Task ReprogramarCita_SiFallaAMitadDelGuardado_LaCitaQuedaEnSuEspacio(string usuario, string cita, string espacio)
    {
        var espacioActual = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita))!.Value;
        var espacioNuevo = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, espacio))!.Value;
        var claveCita = await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacioActual);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Reprogramacion(claveCita), new { claveEspacio = espacioNuevo });

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal(claveCita, await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacioActual));
        Assert.Equal("1 citas · ocupado", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, espacioActual));
        Assert.Equal("0 citas · libre", await ConsultasPrueba.EstadoEspacioAsync(fabrica.CadenaConexion, espacioNuevo));
    }

    /// <summary>La cita se cancela y el repositorio falla al liberar su espacio: la cita sigue agendada y su espacio ocupado.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionRollbackCancelar, UsuariosPrueba.MedicoDeCancelaciones + "|2026-12-16|10:00", "Agendada · - · - · ocupado")]
    public async Task CancelarCita_SiFallaAMitadDelGuardado_LaCitaSigueAgendada(string usuario, string cita, string guardada)
    {
        var espacio = (await SolicitudCita.ClaveEspacioAsync(fabrica.CadenaConexion, cita))!.Value;
        var claveCita = await ConsultasPrueba.ClaveCitaAsync(fabrica.CadenaConexion, espacio);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Cancelacion(claveCita), new { motivo = "Ya no puede asistir" });

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal(guardada, await ConsultasPrueba.CancelacionAsync(fabrica.CadenaConexion, claveCita));
    }
}
