namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>
/// Repositorio genérico. Sus métodos se agregan cuando algún caso de uso los usa; las consultas que
/// no caben aquí van en un repositorio específico que lo extiende.
/// </summary>
public interface IRepository<T>
    where T : class
{
}
