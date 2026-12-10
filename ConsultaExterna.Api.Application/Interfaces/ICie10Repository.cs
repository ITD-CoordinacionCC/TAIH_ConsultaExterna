using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface ICie10Repository : IRepository<Cie10>
{
    /// <summary>
    /// El código, si ya está registrado en la consulta y si ella ya tiene diagnóstico principal; si
    /// el código no existe, <c>null</c>. Se lee después de bloquear la consulta, para ver lo último
    /// que se guardó en ella.
    /// </summary>
    Task<Cie10ParaDiagnostico?> BuscarParaDiagnosticoAsync(
        DbTransaction transaccion,
        string codigo,
        long consultaId,
        CancellationToken cancellationToken);
}
