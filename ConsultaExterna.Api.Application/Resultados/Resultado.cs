namespace ConsultaExterna.Api.Application.Resultados;

/// <summary>Valor de un caso de uso, o la lista de errores con su tipo de falla.</summary>
public sealed class Resultado<T>
{
    private Resultado(T? valor, TipoFalla? falla, List<string> errores)
    {
        Valor = valor;
        Falla = falla;
        Errores = errores;
    }

    public T? Valor { get; }

    public TipoFalla? Falla { get; }

    public List<string> Errores { get; }

    public bool EsExito => Falla is null;

    public static Resultado<T> Exito(T valor) => new(valor, null, []);

    public static Resultado<T> Fallo(TipoFalla falla, List<string> errores) => new(default, falla, errores);
}
