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

    private const string Q = EntradaReferencia.Quirofano;

    /// <summary>Los procedimientos del catálogo de Quirófano (<see cref="QuirofanoFalso"/>) como los lista la página.</summary>
    private const string Catalogo = "PRC-001 · Apendicectomía; PRC-002 · Colecistectomía laparoscópica";

    /// <summary>
    /// CU-18 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita con el médico de la referencia (<see cref="ReferenciaPrueba"/>), o
    /// es la de otro médico; la referencia llega como "destino|motivo|código|prioridad|cirugía", con la
    /// cirugía como "procedimiento,tipo,requiere sangre,componente,unidades". El catálogo de Quirófano
    /// responde o falla según <paramref name="catalogo"/>. La página muestra al paciente si la consulta
    /// está en la agenda de hoy y los procedimientos de Quirófano (o el aviso de que no cargaron), y
    /// después de cada referencia el folio del destino y el de Consulta Externa. Al final se revisan las
    /// referencias de la consulta: los rechazos no guardan nada.
    /// </summary>
    [Theory]
    [InlineData(Medico, R.Quirofano, "", Q + "|Colecistitis crónica litiásica|E11.9|" + EntradaReferencia.Preferente + "|PRC-002,URGENTE,true,ERITROCITOS,2",
        "Paciente de la referencia · 12:00 a 12:30 · Consultorio 2 · " + Catalogo,
        "Paciente referido a Quirófano con el folio " + FolioDestino + " (folio de Consulta Externa " + Folio + ").",
        "Quirofano · Colecistitis crónica litiásica · E11.9 · Preferente · " + Folio + " · " + FolioDestino + " · 2026-12-10T15:00:00Z")]
    [InlineData(Medico, R.Urgencias, F.FallaConError, EntradaReferencia.Urgencias + "|Crisis hipertensiva|I10|" + EntradaReferencia.Urgente,
        "Paciente de la referencia · 13:00 a 13:30 · Consultorio 2 · " + MensajesError.QuirofanoNoDisponible,
        "Paciente referido a Urgencias con el folio " + FolioDestino + " (folio de Consulta Externa " + Folio + "). " + MensajesError.QuirofanoNoDisponible,
        "Urgencias · Crisis hipertensiva · I10 · Urgente · " + Folio + " · " + FolioDestino + " · 2026-12-10T15:00:00Z")]
    [InlineData(Medico, R.Validacion, "", EntradaReferencia.TrabajoSocial + "||E11.9|" + EntradaReferencia.Ordinaria,
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2 · " + Catalogo, "Captura el motivo de la referencia.", Sin)]
    [InlineData(Medico, R.Validacion, "", Q + "|Hernia inguinal|E11.9|" + EntradaReferencia.Ordinaria + "|,,false,,",
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2 · " + Catalogo, "Para Quirófano elige el procedimiento y el tipo de cirugía.", Sin)]
    [InlineData(Medico, R.Validacion, "", Q + "|Hernia inguinal|E11.9|" + EntradaReferencia.Ordinaria + "|PRC-001,ELECTIVA,true,,",
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2 · " + Catalogo, "Si la cirugía requiere sangre, elige el componente y las unidades.", Sin)]
    [InlineData(Medico, R.Validacion, "", Q + "|Hernia inguinal|E11.9|" + EntradaReferencia.Ordinaria + "|PRC-001,ELECTIVA,true,PLAQUETAS,30",
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2 · " + Catalogo, "Las unidades de sangre van de 1 a 20.", Sin)]
    [InlineData(Medico, R.Validacion, "", Q + "|Amigdalectomía|J00|" + EntradaReferencia.Ordinaria + "|PRC-001,ELECTIVA,false,,",
        "Paciente de la referencia · 14:00 a 14:30 · Consultorio 2 · " + Catalogo, MensajesError.DiagnosticoAjeno, Sin)]
    [InlineData(Medico, R.Rechazada, "", EntradaReferencia.PisoHospitalario + "|" + F.MotivoRechazado + "|E11.9|" + EntradaReferencia.Ordinaria,
        "Paciente de la referencia · 14:30 a 15:00 · Consultorio 2 · " + Catalogo,
        "Piso Hospitalario rechazó la referencia: " + F.MotivoCupo + "; " + F.MotivoDatos, Sin)]
    [InlineData(Medico, R.Rechazada, "", Q + "|Hernia inguinal|E11.9|" + EntradaReferencia.Ordinaria + "|PRC-999,ELECTIVA,false,,",
        "Paciente de la referencia · 14:30 a 15:00 · Consultorio 2 · " + Catalogo,
        "Quirófano rechazó la referencia: claveProcedimiento no existe en el catálogo.", Sin)]
    [InlineData(Medico, R.Fallas, "", EntradaReferencia.Urgencias + "|" + F.FallaConError + "|I10|" + EntradaReferencia.Urgente,
        "Paciente de la referencia · 15:00 a 15:30 · Consultorio 2 · " + Catalogo, MensajesError.UrgenciasNoDisponible, Sin)]
    [InlineData(Medico, R.Cerrada, "", Q + "|Apendicitis|E11.9|" + EntradaReferencia.Urgente + "|PRC-001,EMERGENCIA,false,,",
        "Paciente de la referencia · 15:30 a 16:00 · Consultorio 2 · " + Catalogo, MensajesError.ConsultaCerrada, Sin)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, "", Q + "|Lipoma|E11.9|" + EntradaReferencia.Ordinaria + "|PRC-001,ELECTIVA,false,,",
        Catalogo, MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task ReferirPaciente(
        string usuario,
        string consulta,
        string catalogo,
        string referencia,
        string pagina,
        string mensajes,
        string guardadas)
    {
        fabrica.CatalogoQuirofano.Falla = catalogo;
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReferencia, consulta);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (abierta, respuesta) = await cliente.ReferirPacienteAsync(claveConsulta, Campos(referencia));
        using var _ = respuesta;

        var ultima = await ConsultasPrueba.UltimaReferenciaAsync(fabrica.CadenaConexion, claveConsulta) ?? (Folio, FolioDestino);
        Assert.Equal(pagina, string.Join(" · ", new List<string>
        {
            ClienteWeb.Datos(abierta), ClienteWeb.Mensajes(abierta), ClienteWeb.TextoOpciones(abierta, "Entrada_ClaveProcedimiento"),
        }.Where(parte => parte.Length > 0)));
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

    /// <summary>Los campos del formulario de "destino|motivo|código|prioridad|cirugía"; sin cirugía no se envían sus campos.</summary>
    private static Dictionary<string, string> Campos(string referencia)
    {
        var campos = referencia.Split('|');
        var formulario = new Dictionary<string, string>
        {
            ["Entrada.ServicioDestino"] = campos[0],
            ["Entrada.Motivo"] = campos[1],
            ["Entrada.CodigoCie10"] = campos[2],
            ["Entrada.Prioridad"] = campos[3],
        };
        var cirugia = campos.ElementAtOrDefault(4)?.Split(',') ?? [];
        foreach (var (campo, valor) in new List<string> { "ClaveProcedimiento", "TipoCirugia", "RequiereSangre", "ComponenteSangre", "UnidadesSangre" }.Zip(cirugia))
        {
            formulario["Entrada." + campo] = valor;
        }

        return formulario;
    }

    private static string Reemplazar(string texto, (string Folio, string FolioDestino) ultima) =>
        texto.Replace(Folio, ultima.Folio).Replace(FolioDestino, ultima.FolioDestino);
}
