using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>
/// Entidad con tabla propia, llave interna <c>id</c> y clave pública <c>clave</c>. El repositorio
/// genérico arma su SQL con la tabla y las columnas que declara.
/// </summary>
public interface IEntidad
{
    static abstract string Tabla { get; }

    /// <summary>Columnas de datos, sin <c>id</c> ni <c>clave</c>. Cada una corresponde a la propiedad de su nombre en PascalCase.</summary>
    static abstract List<Columna> ColumnasDatos { get; }
}
