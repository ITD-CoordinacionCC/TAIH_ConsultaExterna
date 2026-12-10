using System.Globalization;

namespace ConsultaExterna.Api.Test.Helpers;

/// <summary>
/// Cuerpos de <c>POST api/interna/consultas</c> para las pruebas del CU-09. La valoración válida tiene
/// TA 120/80, FC 78, FR 16, 36.6 °C, 97 %, 82.5 kg y 170 cm; cada variante cambia un dato.
/// </summary>
public static class SolicitudConsulta
{
    public const string Valida = "válida";
    public const string FrecuenciaFueraDeRango = "FC 300";
    public const string DiastolicaMayor = "TA 80/90";
    public const string TemperaturaFueraDeRango = "temperatura 50";
    public const string SinSignos = "sin signos";
    public const string TipoInvalido = "tipo OTRO";

    /// <summary>Hora vacía: la prueba envía una cita que no existe.</summary>
    public const string CitaInexistente = "";

    public static object Cuerpo(Guid? claveCita, string variante) => new
    {
        claveCita,
        tipoConsulta = variante == TipoInvalido ? "OTRO" : "PRIMERA_VEZ",
        motivoConsulta = "Dolor de cabeza",
        padecimientoActual = "Cefalea de tres días",
        signosVitales = variante == SinSignos ? null : new
        {
            tensionArterialSistolica = variante == DiastolicaMayor ? 80 : 120,
            tensionArterialDiastolica = variante == DiastolicaMayor ? 90 : 80,
            frecuenciaCardiaca = variante == FrecuenciaFueraDeRango ? 300 : 78,
            frecuenciaRespiratoria = 16,
            temperatura = decimal.Parse(variante == TemperaturaFueraDeRango ? "50" : "36.6", CultureInfo.InvariantCulture),
            saturacionOxigeno = 97,
            pesoKg = 82.5m,
            tallaCm = 170,
        },
        exploracionFisica = "Sin datos de alarma",
    };
}
