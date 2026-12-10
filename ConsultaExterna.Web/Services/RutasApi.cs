namespace ConsultaExterna.Web.Services;

public static class RutasApi
{
    public const string Token = "api/auth/token";
    public const string Horarios = "api/interna/horarios";
    public const string Medicos = "api/interna/medicos";
    public const string Consultorios = "api/interna/consultorios";
    public const string Especialidades = "api/interna/especialidades";
    public const string Espacios = "api/interna/espacios";
    public const string Pacientes = "api/interna/pacientes";
    public const string Citas = "api/interna/citas";
    public const string Agenda = "api/interna/agenda";
    public const string Medicamentos = "api/interna/medicamentos";
    public const string Consultas = "api/interna/consultas";

    public static string Reprogramacion(Guid claveCita) => $"{Citas}/{claveCita}/reprogramacion";

    public static string Llegada(Guid claveCita) => $"{Citas}/{claveCita}/llegada";

    /// <summary>Hub de la API; la Web lo expone en la misma ruta por su proxy.</summary>
    public const string HubDisponibilidad = "/hubs/disponibilidad";
}
