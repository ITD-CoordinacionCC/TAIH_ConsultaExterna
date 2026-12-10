namespace ConsultaExterna.Api.Domain.Constantes;

public static class Limites
{
    public const int DuracionMinimaMinutos = 1;

    /// <summary>Consultas por página del historial del paciente (CU-13).</summary>
    public const int TamanoPaginaHistorial = 10;

    public const int PaginaMinima = 1;

    /// <summary>Un horario cabe en un solo día, así que ningún espacio dura más que eso.</summary>
    public const int DuracionMaximaMinutos = 24 * 60;

    // Límites de captura de los signos vitales (CU-09), para rechazar errores de dedo, no valores
    // normales. Los decimales van como texto porque así los recibe Range con typeof(decimal).
    public const int TensionSistolicaMinima = 50;
    public const int TensionSistolicaMaxima = 260;
    public const int TensionDiastolicaMinima = 30;
    public const int TensionDiastolicaMaxima = 160;
    public const int FrecuenciaCardiacaMinima = 20;
    public const int FrecuenciaCardiacaMaxima = 250;
    public const int FrecuenciaRespiratoriaMinima = 5;
    public const int FrecuenciaRespiratoriaMaxima = 60;
    public const string TemperaturaMinima = "30.0";
    public const string TemperaturaMaxima = "45.0";
    public const int SaturacionOxigenoMinima = 50;
    public const int SaturacionOxigenoMaxima = 100;
    public const string PesoMinimoKg = "0.5";
    public const string PesoMaximoKg = "350";
    public const int TallaMinimaCm = 30;
    public const int TallaMaximaCm = 250;

    /// <summary>Partidas de una receta (CU-17).</summary>
    public const int PartidasMinimas = 1;
    public const int PartidasMaximas = 5;

    /// <summary>Cada cuántas horas se toma un medicamento.</summary>
    public const int FrecuenciaHorasMinima = 1;
    public const int FrecuenciaHorasMaxima = 24;
    public const int DuracionDiasMinima = 1;
    public const int DuracionDiasMaxima = 365;
    public const int CantidadMinima = 1;
    public const int CantidadMaxima = 99;

    /// <summary>Días que puede abarcar el rango de los indicadores de oportunidad (CU-21), contando el inicio y el fin.</summary>
    public const int DiasIndicadores = 31;
}
