namespace ConsultaExterna.Api.Configuracion;

public static class RutasApi
{
    public const string Auth = "api/auth";
    public const string Interna = "api/interna";
    public const string ExternaV1 = "api/externa/v1";
    public const string Salud = "/salud";

    public const string Horarios = Interna + "/horarios";
    public const string Medicos = Interna + "/medicos";
    public const string Consultorios = Interna + "/consultorios";
    public const string Especialidades = Interna + "/especialidades";
    public const string Espacios = Interna + "/espacios";
    public const string Indicadores = Interna + "/indicadores-oportunidad";
    public const string Pacientes = Interna + "/pacientes";
    public const string Citas = Interna + "/citas";
    public const string Reprogramacion = "reprogramacion";
    public const string Llegada = "llegada";
    public const string Cancelacion = "cancelacion";
    public const string Agenda = Interna + "/agenda";
    public const string Medicamentos = Interna + "/medicamentos";
    public const string Consultas = Interna + "/consultas";
    public const string Estudios = Interna + "/estudios";
    public const string ProcedimientosQuirurgicos = Interna + "/procedimientos-quirurgicos";
    public const string Cie10 = Interna + "/cie10";
    public const string HistorialPaciente = Pacientes + "/{clavePaciente:guid}/consultas";

    /// <summary>REC-001: citas de un paciente para Trabajo Social.</summary>
    public const string CitasPacienteExterna = ExternaV1 + "/pacientes/{clavePaciente:guid}/citas";

    /// <summary>REC-003: solicitudes de cita de otros módulos, y las pendientes para recepción.</summary>
    public const string SolicitudesCitaExterna = ExternaV1 + "/solicitudes-cita";

    public const string SolicitudesCita = Interna + "/solicitudes-cita";

    public const string Hubs = "/hubs";
    public const string HubDisponibilidad = Hubs + "/disponibilidad";

    /// <summary>Parámetro del query string con el token de las conexiones al hub.</summary>
    public const string TokenHub = "access_token";
}
