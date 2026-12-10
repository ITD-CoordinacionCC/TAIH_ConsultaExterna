using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IEspaciosRepository : IRepository<Espacio>
{
    /// <summary>Espacios no ocupados que empiezan después de <c>Ahora</c>, ordenados por hora y médico.</summary>
    Task<List<EspacioDisponible>> ListarLibresAsync(
        DbConnection conexion,
        FiltroDisponibilidad filtro,
        CancellationToken cancellationToken);
}
