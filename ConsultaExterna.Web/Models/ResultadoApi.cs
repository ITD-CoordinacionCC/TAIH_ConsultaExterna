namespace ConsultaExterna.Web.Models;

/// <summary>Atributos que regresó la API, o sus errores.</summary>
public sealed class ResultadoApi<T>
{
    public T? Datos { get; init; }

    public List<string> Errores { get; init; } = [];

    public bool EsExito => Errores.Count == 0;
}
