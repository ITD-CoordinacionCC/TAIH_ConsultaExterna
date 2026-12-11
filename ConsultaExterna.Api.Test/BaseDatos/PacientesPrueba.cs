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
    public const string CurpCuerpoNulo = "NULO050505HDGLLL05";
    public const string CurpConCitas = "RIVM850505MDGVRR01";
    public const string CurpLlegada = "SALR700707HDGLMB07";
    public const string CurpCancelacion = "CANR680808HDGNRC08";

    public const string ClaveVigente = "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87";
    public const string ClaveSinVigencia = "019b0a3c-6a11-7c22-9b3d-4e5f60718293";
    public const string ClaveDesconocida = "019b0a3c-7b22-7d33-8c4e-5f60718293a4";
    public const string ClaveConError = "019b0a3c-8c33-7e44-9d5f-60718293a4b5";
    public const string ClaveConCitas = "019b0a3c-9d44-7f55-8e6a-718293a4b5c6";

    public const string ClaveLlegada = "019b0a3c-bf66-7177-8a8c-93a4b5c6d7e8";

    /// <summary>
    /// Pacientes del cierre de consultas (CU-19): uno al que Expediente Clínico le recibe la nota y
    /// uno por cada respuesta fallida que simula <c>ExpedienteFalso</c>.
    /// </summary>
    public const string ClaveCierre = "019b0a3c-d100-7b11-8e26-d3e4f5a6b7c8";

    /// <summary>Paciente de las recetas (CU-17).</summary>
    public const string ClaveReceta = "019b0a3c-f100-7b11-8e26-d3e4f5a6b7ca";

    /// <summary>Paciente de las solicitudes de estudio (CU-14).</summary>
    public const string ClaveEstudio = "019b0a3c-f200-7b11-8e26-d3e4f5a6b7cb";

    /// <summary>Paciente de las referencias a otros servicios (CU-18).</summary>
    public const string ClaveReferencia = "019b0a3c-f300-7b11-8e26-d3e4f5a6b7cc";

    /// <summary>Paciente de la hoja de indicaciones (CU-20).</summary>
    public const string ClaveHoja = "019b0a3c-e100-7b11-8e26-d3e4f5a6b7c9";
    public const string ClaveSinExpediente = "019b0a3c-d211-7c22-9f37-e4f5a6b7c8d9";
    public const string ClaveFallecido = "019b0a3c-d322-7d33-8a48-f5a6b7c8d9ea";
    public const string ClaveExpedienteConError = "019b0a3c-d433-7e44-9b59-a6b7c8d9eafb";
    public const string ClaveExpedienteSinConexion = "019b0a3c-d544-7f55-8c6a-b7c8d9eafb0c";
    public const string ClaveExpedienteLento = "019b0a3c-d655-7066-9d7b-c8d9eafb0c1d";
    public const string ClaveExpedienteInvalido = "019b0a3c-d766-7177-8e8c-d9eafb0c1d2e";
    public const string ClaveExpedienteNulo = "019b0a3c-d877-7288-9f9d-eafb0c1d2e3f";

    /// <summary>Paciente de las cancelaciones (CU-06).</summary>
    public const string ClaveCancelacion = "019b0a3c-c8ff-7a00-8d15-c2d3e4f5a6b7";

    /// <summary>Paciente con citas sembradas que Trabajo Social no necesita conocer: solo se listan.</summary>
    public const string ClaveListado = "019b0a3c-ae55-7066-9f7b-8293a4b5c6d7";

    /// <summary>Pacientes de la agenda del médico (CU-08): sus citas solo se leen.</summary>
    public const string ClaveAgenda = "019b0a3c-c188-7399-8cae-b5c6d7e8f9a0";

    /// <summary>Paciente de las consultas (CU-09).</summary>
    public const string ClaveConsultas = "019b0a3c-c299-74aa-8dbf-c6d7e8f9a0b1";

    /// <summary>Paciente de los diagnósticos (CU-10).</summary>
    public const string ClaveDiagnosticos = "019b0a3c-c3aa-75bb-8ec0-d7e8f9a0b1c2";

    /// <summary>Paciente de las notas de evolución (CU-11).</summary>
    public const string ClaveNotas = "019b0a3c-c4bb-76cc-8fd1-e8f9a0b1c2d3";

    /// <summary>Paciente de las acciones preventivas (CU-12).</summary>
    public const string ClavePreventivas = "019b0a3c-c5cc-77dd-8ae2-f9a0b1c2d3e4";

    /// <summary>Paciente con historial de consultas (CU-13): once consultas de dos médicos.</summary>
    public const string ClaveHistorial = "019b0a3c-c6dd-78ee-8bf3-a0b1c2d3e4f5";

    /// <summary>Paciente sin consultas en el módulo (CU-13).</summary>
    public const string ClaveSinHistorial = "019b0a3c-c7ee-79ff-8c04-b1c2d3e4f5a6";

    /// <summary>Paciente con una cita agendada hoy y otra otro día, que solo se listan.</summary>
    public const string ClaveListadoHoy = "019b0a3c-c077-7288-9b9d-a4b5c6d7e8f9";

    /// <summary>Búsqueda por clave: cada clave responde como la CURP indicada.</summary>
    public static readonly Dictionary<string, string> PorClave = new()
    {
        [ClaveVigente] = CurpVigente,
        [ClaveSinVigencia] = CurpSinVigencia,
        [ClaveConError] = CurpConError,
    };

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
        [CurpConCitas] = new
        {
            clave = ClaveConCitas,
            curp = CurpConCitas,
            nombre = "María",
            primerApellido = "Rivas",
            segundoApellido = "Vera",
            fechaNacimiento = "1985-05-05",
            sexo = "MUJER",
            vigenciaDerechos = new { vigente = true, vigenteHasta = "2027-12-31" },
        },
        [CurpCancelacion] = new
        {
            clave = ClaveCancelacion,
            curp = CurpCancelacion,
            nombre = "Carmen",
            primerApellido = "Anaya",
            segundoApellido = "Nava",
            fechaNacimiento = "1968-08-08",
            sexo = "MUJER",
            vigenciaDerechos = new { vigente = true, vigenteHasta = "2027-12-31" },
        },
        [CurpLlegada] = new
        {
            clave = ClaveLlegada,
            curp = CurpLlegada,
            nombre = "Rubén",
            primerApellido = "Salas",
            segundoApellido = "Lima",
            fechaNacimiento = "1970-07-07",
            sexo = "HOMBRE",
            vigenciaDerechos = new { vigente = true, vigenteHasta = "2027-12-31" },
        },
    };
}
