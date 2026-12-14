namespace ConsultaExterna.Web.Test.Helpers;

public static class RutasWeb
{
    public const string Inicio = "/";
    public const string IniciarSesion = "/Acceso/IniciarSesion";
    public const string CerrarSesion = "/Acceso/IniciarSesion?handler=CerrarSesion";
    public const string Salud = "/salud";
    public const string IndicadoresOportunidad = "/Indicadores/Oportunidad";
    public const string Bootstrap = "/lib/bootstrap/dist/css/bootstrap.min.css";
    public const string ProgramarHorario = "/Horarios/Programar";
    public const string ConsultarDisponibilidad = "/Citas/Disponibilidad";
    public const string BuscarPaciente = "/Citas/BuscarPaciente";
    public const string AgendarCita = "/Citas/Agendar";
    public const string ReprogramarCita = "/Citas/Reprogramar";
    public const string RegistrarLlegada = "/Citas/Llegada";
    public const string CancelarCita = "/Citas/Cancelar";
    public const string SolicitudesCita = "/Citas/Solicitudes";
    public const string Agenda = "/Agenda";
    public const string BuscarMedicamento = "/Medicamentos/Buscar";
    public const string IniciarConsulta = "/Consultas/Iniciar";
    public const string RegistrarDiagnostico = "/Consultas/Diagnostico";
    public const string NotaEvolucion = "/Consultas/NotaEvolucion";
    public const string AccionPreventiva = "/Consultas/AccionPreventiva";
    public const string CerrarConsulta = "/Consultas/Cerrar";
    public const string EmitirReceta = "/Consultas/Recetar";
    public const string SolicitarEstudio = "/Consultas/Estudio";
    public const string Historial = "/Consultas/Historial";
    public const string HojaIndicaciones = "/Consultas/Indicaciones";
    public const string ResultadoEstudio = "/Consultas/Resultado";
    public const string ReferirPaciente = "/Consultas/Referir";
    public const string HubDisponibilidad = "/hubs/disponibilidad";
    public const string NegociarHub = HubDisponibilidad + "/negotiate?negotiateVersion=1";
}
