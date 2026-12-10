using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IRecetasRepository : IRepository<Receta>
{
    /// <summary>El paciente, el médico, su cédula, el folio de la nota y si ya tiene receta de la consulta, dentro de la transacción (CU-17).</summary>
    Task<ConsultaParaReceta> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken);
}
