using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using Dapper;
using CO = ConsultaExterna.Api.Domain.Entidades.Consulta.Columnas;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class ReferenciasRepository : Repository<Referencia>, IReferenciasRepository
{
    /// <summary>Secuencia del número del folio de las referencias (script 019).</summary>
    private const string SecuenciaFolio = "referencias_folio";

    private static readonly Columna IdConsulta = new("id_consulta", DbType.Int64);
    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string SiguienteNumero = $"SELECT nextval('{SecuenciaFolio}')";

    private static readonly string ConsultaParaReferencia =
        $"SELECT ci.{Cita.Columnas.ClavePaciente.Nombre}, m.{Clave} AS {nameof(Domain.POCOS.ConsultaParaReferencia.ClaveMedico)}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(Domain.POCOS.ConsultaParaReferencia.NombreMedico)}, " +
        $"m.{Medico.Columnas.CedulaProfesional.Nombre} AS {nameof(Domain.POCOS.ConsultaParaReferencia.CedulaMedico)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE co.{Id} = @{IdConsulta.Nombre}";

    private static readonly string DiagnosticoDeLaConsulta =
        $"SELECT d.{Id}, x.{Cie10.Columnas.Codigo.Nombre} AS {nameof(DiagnosticoReferencia.CodigoCie10)}, " +
        $"x.{Cie10.Columnas.Descripcion.Nombre} " +
        $"FROM {Diagnostico.Tabla} d JOIN {Cie10.Tabla} x ON x.{Id} = d.{Diagnostico.Columnas.Cie10Id.Nombre} " +
        $"WHERE d.{Diagnostico.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} " +
        $"AND x.{Cie10.Columnas.Codigo.Nombre} = @{Cie10.Columnas.Codigo.Nombre}";

    public async Task<ConsultaParaReferencia> LeerConsultaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaReferencia, Parametros((IdConsulta, consultaId)), transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleAsync<ConsultaParaReferencia>(comando);
    }

    public async Task<DiagnosticoReferencia?> LeerDiagnosticoAsync(
        DbTransaction transaccion,
        long consultaId,
        string codigoCie10,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            DiagnosticoDeLaConsulta,
            Parametros((IdConsulta, consultaId), (Cie10.Columnas.Codigo, codigoCie10)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<DiagnosticoReferencia>(comando);
    }

    public async Task<long> SiguienteNumeroAsync(DbTransaction transaccion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(SiguienteNumero, transaction: transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.ExecuteScalarAsync<long>(comando);
    }
}
