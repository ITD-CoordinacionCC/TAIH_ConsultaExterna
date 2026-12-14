namespace ConsultaExterna.Web.Services;

public static class RutasApi
{
    public const string Token = "api/auth/token";
    public const string Horarios = "api/interna/horarios";
    public const string Medicos = "api/interna/medicos";
    public const string Consultorios = "api/interna/consultorios";
    public const string Especialidades = "api/interna/especialidades";
    public const string Espacios = "api/interna/espacios";
    public const string Indicadores = "api/interna/indicadores-oportunidad";
    public const string Pacientes = "api/interna/pacientes";
    public const string Citas = "api/interna/citas";
    public const string Agenda = "api/interna/agenda";
    public const string Medicamentos = "api/interna/medicamentos";
    public const string Consultas = "api/interna/consultas";
    public const string Cie10 = "api/interna/cie10";
    public const string SolicitudesCita = "api/interna/solicitudes-cita";

    public static string Reprogramacion(Guid claveCita) => $"{Citas}/{claveCita}/reprogramacion";

    public static string Llegada(Guid claveCita) => $"{Citas}/{claveCita}/llegada";

    public static string Cancelacion(Guid claveCita) => $"{Citas}/{claveCita}/cancelacion";

    public static string Diagnosticos(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/diagnosticos";

    public static string NotaEvolucion(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/nota-evolucion";

    public static string Cierre(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/cierre";

    public static string Receta(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/receta";

    public static string Estudios(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/estudios";

    public static string Referencias(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/referencias";

    public const string ProcedimientosQuirurgicos = "api/interna/procedimientos-quirurgicos";

    public static string ResultadoEstudio(Guid claveEstudio) => $"api/interna/estudios/{claveEstudio}";

    public static string HojaIndicaciones(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/hoja-indicaciones";

    public static string AccionesPreventivas(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/acciones-preventivas";

    public static string HistorialPaciente(Guid clavePaciente) => $"{Pacientes}/{clavePaciente}/consultas";

    /// <summary>Hub de la API; la Web lo expone en la misma ruta por su proxy.</summary>
    public const string HubDisponibilidad = "/hubs/disponibilidad";
}
