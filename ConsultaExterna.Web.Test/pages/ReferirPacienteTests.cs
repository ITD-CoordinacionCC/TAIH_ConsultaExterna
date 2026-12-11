using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.ReferenciasFalso;
using R = ConsultaExterna.Api.Test.BaseDatos.ReferenciaPrueba;

namespace ConsultaExterna.Web.Test.pages;

public sealed class ReferirPacienteTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoReferencia;
    private const string Sin = "sin referencias";

    /// <summary>En los resultados esperados, el folio de Consulta Externa y el del destino de la última referencia de la consulta.</summary>
    private const string Folio = "{folio}";
    private const string FolioDestino = "{destino}";

    /// <summary>
    /// CU-18 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita con el médico de la referencia (<see cref="ReferenciaPrueba"/>), o
    /// es la de otro médico; la referencia llega como "destino|motivo|código|prioridad". La página
    /// muestra al paciente si la consulta está en la agenda de hoy, y después de cada referencia el folio
    /// del destino y el de Consulta Externa. Al final se revisan las referencias de la consulta: los
    /// rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medico, R.Quirofano, EntradaReferencia.Quirofano + "|Colecistitis crónica litiásica|E11.9|" + EntradaReferencia.Preferente,
        "Paciente de la referencia · 12:00 a 12:30 · Consultorio 2",
        "Paciente referido a Quirófano con el folio " + FolioDestino + " (folio de Consulta Externa " + Folio + ").",
        "Quirofano · Colecistitis crónica litiásica · E11.9 · Preferente · " + Folio + " · " + FolioDestino + " · 2026-12-10T15:00:00Z")]
    [InlineData(Medico, R.Validacion, EntradaReferencia.TrabajoSocial + "||E11.9|" + EntradaReferencia.Ordinaria,
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2", "Captura el motivo de la referencia.", Sin)]
    [InlineData(Medico, R.Validacion, EntradaReferencia.Quirofano + "|Amigdalectomía|J00|" + EntradaReferencia.Ordinaria,
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2", MensajesError.DiagnosticoAjeno, Sin)]
    [InlineData(Medico, R.Rechazada, EntradaReferencia.PisoHospitalario + "|" + F.MotivoRechazado + "|E11.9|" + EntradaReferencia.Ordinaria,
        "Paciente de la referencia · 14:30 a 15:00 · Consultorio 2",
        "Piso Hospitalario rechazó la referencia: " + F.MotivoCupo + "; " + F.MotivoDatos, Sin)]
    [InlineData(Medico, R.Fallas, EntradaReferencia.Urgencias + "|" + F.FallaConError + "|I10|" + EntradaReferencia.Urgente,
        "Paciente de la referencia · 15:00 a 15:30 · Consultorio 2", MensajesError.UrgenciasNoDisponible, Sin)]
    [InlineData(Medico, R.Cerrada, EntradaReferencia.Quirofano + "|Apendicitis|E11.9|" + EntradaReferencia.Urgente,
        "Paciente de la referencia · 15:30 a 16:00 · Consultorio 2", MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, EntradaReferencia.Quirofano + "|Lipoma|E11.9|" + EntradaReferencia.Ordinaria,
        "", MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task ReferirPaciente(string usuario, string consulta, string referencia, string paciente, string mensajes, string guardadas)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReferencia, consulta);
        var campos = referencia.Split('|');
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (pagina, respuesta) = await cliente.ReferirPacienteAsync(claveConsulta, new()
        {
            ["Entrada.ServicioDestino"] = campos[0],
            ["Entrada.Motivo"] = campos[1],
            ["Entrada.CodigoCie10"] = campos[2],
            ["Entrada.Prioridad"] = campos[3],
        });
        using var _ = respuesta;

        var ultima = await ConsultasPrueba.UltimaReferenciaAsync(fabrica.CadenaConexion, claveConsulta) ?? (Folio, FolioDestino);
        Assert.Equal(paciente, ClienteWeb.Datos(pagina));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(Reemplazar(mensajes, ultima), ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(Reemplazar(guardadas, ultima), await ConsultasPrueba.ReferenciasAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Referir pacientes es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebReferencia, RutasWeb.ReferirPaciente)]
    public async Task ReferirPaciente_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico, EntradaReferencia.Quirofano, EntradaReferencia.Ordinaria)]
    public async Task ReferirPaciente_SinTokenAntifalsificacion_Regresa400(string usuario, string destino, string prioridad)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.ReferirPaciente, new Dictionary<string, string>
        {
            ["ClaveConsulta"] = Guid.NewGuid().ToString(),
            ["Entrada.ServicioDestino"] = destino,
            ["Entrada.Motivo"] = "Hernia inguinal",
            ["Entrada.CodigoCie10"] = "E11.9",
            ["Entrada.Prioridad"] = prioridad,
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    private static string Reemplazar(string texto, (string Folio, string FolioDestino) ultima) =>
        texto.Replace(Folio, ultima.Folio).Replace(FolioDestino, ultima.FolioDestino);
}
