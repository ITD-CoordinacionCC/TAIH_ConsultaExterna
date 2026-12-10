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

    [Theory]
    [InlineData(Rutas.Citas)]
    public async Task AgendarCita_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).PostJsonAsync(ruta, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
