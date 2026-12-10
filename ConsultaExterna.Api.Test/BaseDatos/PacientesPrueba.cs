namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>
/// Las personas que conoce el Trabajo Social falso, y las CURP con las que simula cada falla. Todas
/// tienen un formato válido, para que la solicitud llegue hasta Trabajo Social.
/// </summary>
public static class PacientesPrueba
{
    public const string CurpVigente = "PEGJ800101HDGRRN09";
    public const string CurpSinVigencia = "LOXA750315MDGPXN04";
    public const string CurpDesconocida = "MARR900202HDGRMS05";
    public const string CurpConError = "FALL010101HDGLLL01";
    public const string CurpSinConexion = "COXX020202HDGNXX02";
    public const string CurpSinRespuesta = "TIEM030303HDGMMP03";
    public const string CurpRespuestaInvalida = "MALF040404MDGLLF04";

    public const string ClaveVigente = "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87";
    public const string ClaveSinVigencia = "019b0a3c-6a11-7c22-9b3d-4e5f60718293";

    /// <summary>Atributos de cada persona tal como los envía Trabajo Social (ENV-001).</summary>
    public static readonly Dictionary<string, object> Registrados = new()
    {
        [CurpVigente] = new
        {
            clave = ClaveVigente,
            curp = CurpVigente,
            nombre = "Juan",
            primerApellido = "Pérez",
            segundoApellido = "García",
            fechaNacimiento = "1980-01-01",
            sexo = "HOMBRE",
            vigenciaDerechos = new { vigente = true, vigenteHasta = "2027-06-30" },
        },
        [CurpSinVigencia] = new
        {
            clave = ClaveSinVigencia,
            curp = CurpSinVigencia,
            nombre = "Ana",
            primerApellido = "López",
            segundoApellido = (string?)null,
            fechaNacimiento = "1975-03-15",
            sexo = "MUJER",
            vigenciaDerechos = new { vigente = false, vigenteHasta = (string?)null },
        },
    };
}
