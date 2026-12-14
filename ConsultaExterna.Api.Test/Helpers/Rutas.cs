namespace ConsultaExterna.Api.Test.Helpers;

public static class Rutas
{
    public const string Token = "/api/auth/token";
    public const string Salud = "/salud";
    public const string Horarios = "/api/interna/horarios";
    public const string Medicos = "/api/interna/medicos";
    public const string Consultorios = "/api/interna/consultorios";
    public const string Especialidades = "/api/interna/especialidades";
    public const string Espacios = "/api/interna/espacios";
    public const string Indicadores = "/api/interna/indicadores-oportunidad";
    public const string Pacientes = "/api/interna/pacientes";
    public const string Citas = "/api/interna/citas";
    public const string Agenda = "/api/interna/agenda";
    public const string Medicamentos = "/api/interna/medicamentos";
    public const string Consultas = "/api/interna/consultas";
    public const string Cie10 = "/api/interna/cie10";

    public static string Diagnosticos(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/diagnosticos";

    public static string NotaEvolucion(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/nota-evolucion";

    public static string AccionesPreventivas(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/acciones-preventivas";

    public static string Cierre(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/cierre";

    public static string Receta(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/receta";

    public static string Estudios(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/estudios";

    public static string ResultadoEstudio(Guid claveEstudio) => $"/api/interna/estudios/{claveEstudio}";

    public static string Referencias(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/referencias";

    public static string HojaIndicaciones(Guid claveConsulta) => $"{Consultas}/{claveConsulta}/hoja-indicaciones";

    /// <summary>Historial del paciente en la página indicada, tal cual llega; sin página, la ruta no la lleva.</summary>
    public static string Historial(Guid clavePaciente, string? pagina) =>
        $"{Pacientes}/{clavePaciente}/consultas" + (pagina is null ? string.Empty : $"?pagina={Uri.EscapeDataString(pagina)}");

    public const string ProcedimientosQuirurgicos = "/api/interna/procedimientos-quirurgicos";

    /// <summary>REC-001: citas del paciente en la API externa, con la clave tal cual llega.</summary>
    public static string CitasPacienteExterna(string clavePaciente) => $"/api/externa/v1/pacientes/{clavePaciente}/citas";

    /// <summary>REC-003: solicitudes de cita de otros módulos, y las pendientes para recepción.</summary>
    public const string SolicitudesCitaExterna = "/api/externa/v1/solicitudes-cita";

    public const string SolicitudesCita = "/api/interna/solicitudes-cita";

    public static string SolicitudCitaExterna(string folio) => $"{SolicitudesCitaExterna}/{folio}";

    public static string Reprogramacion(Guid claveCita) => $"{Citas}/{claveCita}/reprogramacion";
    public static string Llegada(Guid claveCita) => $"{Citas}/{claveCita}/llegada";

    public static string Cancelacion(Guid claveCita) => $"{Citas}/{claveCita}/cancelacion";
    public const string HubDisponibilidad = "/hubs/disponibilidad";
    public const string NegociarHub = HubDisponibilidad + "/negotiate?negotiateVersion=1";
    public const string TokenHub = "access_token";
}
