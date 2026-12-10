using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using D = ConsultaExterna.Api.Domain.Entidades.Diagnostico.Columnas;
using X = ConsultaExterna.Api.Domain.Entidades.Cie10.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class Cie10Repository : Repository<Cie10>, ICie10Repository
{
    private static readonly string Id = ColumnasComunes.Id.Nombre;

    private static readonly string ConsultaParaDiagnostico =
        $"SELECT x.{Id}, x.{X.Codigo.Nombre}, x.{X.Descripcion.Nombre}, " +
        $"EXISTS (SELECT 1 FROM {Diagnostico.Tabla} d WHERE d.{D.ConsultaId.Nombre} = @{D.ConsultaId.Nombre} " +
        $"AND d.{D.Cie10Id.Nombre} = x.{Id}) AS {nameof(Cie10ParaDiagnostico.Registrado)}, " +
        $"EXISTS (SELECT 1 FROM {Diagnostico.Tabla} d WHERE d.{D.ConsultaId.Nombre} = @{D.ConsultaId.Nombre} " +
        $"AND d.{D.Tipo.Nombre} = @{D.Tipo.Nombre}) AS {nameof(Cie10ParaDiagnostico.ConsultaTienePrincipal)} " +
        $"FROM {Cie10.Tabla} x WHERE x.{X.Codigo.Nombre} = @{X.Codigo.Nombre}";

    public async Task<Cie10ParaDiagnostico?> BuscarParaDiagnosticoAsync(
        DbTransaction transaccion,
        string codigo,
        long consultaId,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaDiagnostico,
            Parametros((X.Codigo, codigo), (D.ConsultaId, consultaId), (D.Tipo, nameof(TipoDiagnostico.Principal))),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<Cie10ParaDiagnostico>(comando);
    }
}
