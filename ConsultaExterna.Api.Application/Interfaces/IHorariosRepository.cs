using System.Data.Common;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IHorariosRepository : IRepository<HorarioAtencion>
{
    /// <summary>Indica si el médico o el consultorio ya tienen, en esa fecha, un horario que se cruza.</summary>
    Task<Traslapes> BuscarTraslapesAsync(DbTransaction transaccion, HorarioAtencion horario, CancellationToken cancellationToken);
}
