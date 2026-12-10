namespace ConsultaExterna.Web.Pages;

public static class Paginas
{
    public const string Inicio = "/";
    public const string IniciarSesion = "/Acceso/IniciarSesion";
    public const string Error = "/Error";
    public const string CarpetaHorarios = "/Horarios";
    public const string ProgramarHorario = "/Horarios/Programar";
    public const string CarpetaCitas = "/Citas";
    public const string CarpetaAgenda = "/Agenda";
    public const string CarpetaMedicamentos = "/Medicamentos";
    public const string CarpetaConsultas = "/Consultas";
    public const string CarpetaIndicadores = "/Indicadores";
    public const string Agenda = "/Agenda/Index";
}

/// <summary>Políticas de autorización de las páginas.</summary>
public static class PoliticasWeb
{
    public const string JefeServicio = "JefeServicio";
    public const string Recepcion = "Recepcion";
    public const string Medico = "Medico";
}
