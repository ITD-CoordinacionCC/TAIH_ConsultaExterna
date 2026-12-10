using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Domain.Constantes;
using Dapper;
using CO = ConsultaExterna.Api.Domain.Entidades.Consulta.Columnas;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

public sealed class ConsultasRepository : Repository<Consulta>, IConsultasRepository
{
    private static readonly Columna Limite = new("limite", DbType.Int32);
    /// <summary>De 64 bits, para que una página muy grande no se desborde y solo llegue vacía.</summary>
    private static readonly Columna Desplazamiento = new("desplazamiento", DbType.Int64);

    /// <summary>Secuencia del número del folio de la nota (script 015).</summary>
    private const string SecuenciaFolioNota = "consultas_folio_nota";

    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string SiguienteNumeroNota = $"SELECT nextval('{SecuenciaFolioNota}')";

    private static readonly string ConsultaParaRegistro =
        $"SELECT co.{Id}, co.{Clave}, co.{CO.Estado.Nombre}, co.{CO.Tipo.Nombre}, " +
        $"u.{Clave} AS {nameof(Domain.POCOS.ConsultaParaRegistro.ClaveUsuarioMedico)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE co.{Clave} = @{Clave} FOR UPDATE OF co";

    /// <summary>La página se corta antes de unir los diagnósticos, para que cuente consultas y no filas.</summary>
    private static readonly string ConsultaHistorial =
        $"SELECT co.{Clave}, co.{CO.InicioEn.Nombre}, u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(FilaHistorial.NombreMedico)}, " +
        $"co.{CO.Estado.Nombre}, x.{Cie10.Columnas.Codigo.Nombre} AS {nameof(FilaHistorial.CodigoCie10)}, " +
        $"x.{Cie10.Columnas.Descripcion.Nombre} AS {nameof(FilaHistorial.DescripcionCie10)}, " +
        $"d.{Diagnostico.Columnas.Tipo.Nombre} AS {nameof(FilaHistorial.TipoDiagnostico)} " +
        $"FROM (SELECT co.{Id}, co.{Clave}, co.{CO.InicioEn.Nombre}, co.{CO.Estado.Nombre}, ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"WHERE ci.{Cita.Columnas.ClavePaciente.Nombre} = @{Cita.Columnas.ClavePaciente.Nombre} " +
        $"ORDER BY co.{CO.InicioEn.Nombre} DESC, co.{Id} DESC LIMIT @{Limite.Nombre} OFFSET @{Desplazamiento.Nombre}) co " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = co.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"LEFT JOIN {Diagnostico.Tabla} d ON d.{Diagnostico.Columnas.ConsultaId.Nombre} = co.{Id} " +
        $"LEFT JOIN {Cie10.Tabla} x ON x.{Id} = d.{Diagnostico.Columnas.Cie10Id.Nombre} " +
        $"ORDER BY co.{CO.InicioEn.Nombre} DESC, co.{Id} DESC, d.{Diagnostico.Columnas.Tipo.Nombre}, x.{Cie10.Columnas.Codigo.Nombre}";

    public async Task<List<FilaHistorial>> ListarHistorialAsync(
        DbConnection conexion,
        Guid clavePaciente,
        int pagina,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaHistorial,
            Parametros(
                (Cita.Columnas.ClavePaciente, clavePaciente),
                (Limite, Limites.TamanoPaginaHistorial),
                (Desplazamiento, (long)(pagina - Limites.PaginaMinima) * Limites.TamanoPaginaHistorial)),
            cancellationToken: cancellationToken);
        return [.. await conexion.QueryAsync<FilaHistorial>(comando)];
    }

    public async Task<ConsultaParaRegistro?> BloquearParaRegistroAsync(
        DbTransaction transaccion,
        Guid clave,
        CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaParaRegistro,
            Parametros((ColumnasComunes.Clave, clave)),
            transaccion,
            cancellationToken: cancellationToken);
        return await transaccion.Connection!.QuerySingleOrDefaultAsync<ConsultaParaRegistro>(comando);
    }

    public async Task<long> SiguienteNumeroNotaAsync(DbTransaction transaccion, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(SiguienteNumeroNota, transaction: transaccion, cancellationToken: cancellationToken);
        return await transaccion.Connection!.ExecuteScalarAsync<long>(comando);
    }
}
