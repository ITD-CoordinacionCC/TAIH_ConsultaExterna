namespace ConsultaExterna.Web.Pages;

public static class Paginas
{
    public const string Inicio = "/";
    public const string IniciarSesion = "/Acceso/IniciarSesion";
    public const string Error = "/Error";
    public const string CarpetaHorarios = "/Horarios";
    public const string ProgramarHorario = "/Horarios/Programar";
}

/// <summary>Políticas de autorización de las páginas.</summary>
public static class PoliticasWeb
{
    public const string JefeServicio = "JefeServicio";
}
