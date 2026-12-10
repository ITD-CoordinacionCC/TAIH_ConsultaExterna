using System.Globalization;
using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.Helpers;
using ConsultaExterna.Web.Pages.Consultas;
using ConsultaExterna.Web.Test.config;
using ConsultaExterna.Web.Test.Helpers;
using F = ConsultaExterna.Api.Test.Helpers.FarmaciaFalso;
using R = ConsultaExterna.Api.Test.BaseDatos.RecetaPrueba;

namespace ConsultaExterna.Web.Test.pages;

public sealed class EmitirRecetaTests(FabricaWeb fabrica) : IClassFixture<FabricaWeb>
{
    private const string Medico = UsuariosPrueba.MedicoReceta;
    private const string Metformina = F.ClaveMetformina + "|850 mg|ORAL|12|30|2";
    private const string Sin = "sin receta";

    /// <summary>En los resultados esperados, el folio de la receta de la consulta.</summary>
    private const string Folio = "{folio}";

    /// <summary>
    /// CU-17 desde la página. Hoy es 2026-12-10 a las 09:00 en Durango (15:00 UTC). La consulta se
    /// indica por la hora de su cita con el médico de la receta (<see cref="RecetaPrueba"/>), o es la de
    /// otro médico. Los renglones llegan como "renglón:clave|dosis|vía|frecuencia|duración|cantidad"
    /// separados por ";"; los demás quedan vacíos. La página muestra al paciente si la consulta está en
    /// la agenda de hoy. Al emitirla regresa a la agenda con los folios y el estado; al final se revisa
    /// la receta guardada: los rechazos no la guardan.
    /// </summary>
    [Theory]
    [InlineData(Medico, R.Completa, "0:" + Metformina + ";3:" + F.ClaveParacetamol + "|500 mg|ORAL|8|5|1", "Paciente de la receta · 10:00 a 10:30 · Consultorio 10",
        RutasWeb.Agenda, "Receta " + Folio + " enviada a Farmacia con el folio FAR-" + Folio + ": lista para recoger.",
        Folio + " · FAR-" + Folio + " · ListaParaRecoger · 2026-12-10T15:00:00Z · 010.000.1042.00 850 mg Oral c/12h 30d x2; " + F.ClaveParacetamol + " 500 mg Oral c/8h 5d x1")]
    [InlineData(Medico, R.ConVale, "1:" + F.ClaveConVale + "|1 g|INTRAMUSCULAR|24|3|1", "Paciente de la receta · 10:30 a 11:00 · Consultorio 10",
        RutasWeb.Agenda, "Receta " + Folio + " enviada a Farmacia con el folio FAR-" + Folio + ": surtida en parte, con vale.",
        Folio + " · FAR-" + Folio + " · ParcialConVale · 2026-12-10T15:00:00Z · " + F.ClaveConVale + " 1 g Intramuscular c/24h 3d x1")]
    [InlineData(Medico, R.Validacion, "", "Paciente de la receta · 11:30 a 12:00 · Consultorio 10", RutasWeb.EmitirReceta, RecetarModel.SinPartidas, Sin)]
    [InlineData(Medico, R.Validacion, "2:" + F.ClaveMetformina + "||||30|", "Paciente de la receta · 11:30 a 12:00 · Consultorio 10", RutasWeb.EmitirReceta,
        "Captura la dosis. Elige la vía. Captura cada cuántas horas. Captura la cantidad.", Sin)]
    [InlineData(Medico, R.Validacion, "0:" + F.ClaveMetformina + "|850 mg|ORAL|25|400|100", "Paciente de la receta · 11:30 a 12:00 · Consultorio 10", RutasWeb.EmitirReceta,
        "La frecuencia va de 1 a 24 horas. La duración va de 1 a 365 días. La cantidad va de 1 a 99.", Sin)]
    [InlineData(Medico, R.ConReceta, "0:" + Metformina, "Paciente de la receta · 11:00 a 11:30 · Consultorio 10", RutasWeb.EmitirReceta,
        MensajesError.RecetaDuplicada, R.FolioConReceta + " · " + R.FolioFarmaciaSembrado + " · ListaParaRecoger · 2026-12-10T14:57:00Z · " + R.PartidasSembradas)]
    [InlineData(Medico, R.Rechazada, "0:" + F.ClaveRechazada + "|850 mg|ORAL|12|30|2", "Paciente de la receta · 12:00 a 12:30 · Consultorio 10", RutasWeb.EmitirReceta,
        "Farmacia rechazó la receta: " + F.MotivoDosis + "; " + F.MotivoCantidad, Sin)]
    [InlineData(Medico, ClavesConsulta.DeOtroMedico, "0:" + Metformina, "", RutasWeb.EmitirReceta, MensajesError.ConsultaDeOtroMedico, Sin)]
    public async Task EmitirReceta(
        string usuario,
        string consulta,
        string renglones,
        string paciente,
        string pagina,
        string mensajes,
        string guardada)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReceta, consulta);
        var folio = FoliosNota.Receta(await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta) ?? string.Empty);
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        var (formulario, respuesta) = await cliente.EmitirRecetaAsync(claveConsulta, Campos(renglones));
        using var _ = formulario;
        using var __ = respuesta;

        Assert.Equal(paciente, ClienteWeb.Datos(await formulario.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(pagina, respuesta.RequestMessage!.RequestUri!.AbsolutePath);
        Assert.Equal(mensajes.Replace(Folio, folio), ClienteWeb.Mensajes(await respuesta.Content.ReadAsStringAsync()));
        Assert.Equal(guardada.Replace(Folio, folio), await ConsultasPrueba.RecetaAsync(fabrica.CadenaConexion, claveConsulta));
    }

    /// <summary>Emitir recetas es solo de los médicos.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.RecepcionWebReceta, RutasWeb.EmitirReceta)]
    public async Task EmitirReceta_SinRolDeMedico_Regresa403(string usuario, string ruta)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Medico, "0:" + Metformina)]
    public async Task EmitirReceta_SinTokenAntifalsificacion_Regresa400(string usuario, string renglones)
    {
        var cliente = new ClienteWeb(fabrica.CrearCliente());
        using var sesion = await cliente.IniciarSesionAsync(usuario, UsuariosPrueba.Contrasena);
        var campos = Campos(renglones);
        campos["ClaveConsulta"] = Guid.NewGuid().ToString();

        using var respuesta = await cliente.PostFormularioAsync(RutasWeb.EmitirReceta, campos);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(Sin, await ConsultasPrueba.RecetaAsync(fabrica.CadenaConexion, await ClavesConsulta.ClaveAsync(
            fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReceta, R.Validacion)));
    }

    /// <summary>
    /// Los campos de los cinco renglones del formulario, como los manda el navegador: los de cada
    /// renglón "n:clave|dosis|vía|frecuencia|duración|cantidad" con sus valores y los demás en blanco.
    /// </summary>
    private static Dictionary<string, string> Campos(string renglones)
    {
        var nombres = new List<string> { "ClaveMedicamento", "Dosis", "ViaAdministracion", "FrecuenciaHoras", "DuracionDias", "Cantidad" };
        var campos = Enumerable.Range(0, RecetarModel.Renglones)
            .SelectMany(renglon => nombres.Select(nombre => Nombre(renglon.ToString(CultureInfo.InvariantCulture), nombre)))
            .ToDictionary(nombre => nombre, _ => string.Empty);
        foreach (var renglon in renglones.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(renglon => renglon.Split(':')))
        {
            renglon[1].Split('|').Select((valor, campo) => (Nombre: Nombre(renglon[0], nombres[campo]), Valor: valor)).ToList()
                .ForEach(campo => campos[campo.Nombre] = campo.Valor);
        }

        return campos;
    }

    private static string Nombre(string renglon, string campo) =>
        string.Format(CultureInfo.InvariantCulture, "Partidas[{0}].{1}", renglon, campo);
}
