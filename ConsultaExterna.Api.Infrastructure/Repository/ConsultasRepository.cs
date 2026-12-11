using System.Data;
using System.Data.Common;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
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

    private static readonly Columna IdConsulta = new("id_consulta", DbType.Int64);

    /// <summary>Secuencia del número del folio de la nota (script 015).</summary>
    private const string SecuenciaFolioNota = "consultas_folio_nota";

    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    private static readonly string SiguienteNumeroNota = $"SELECT nextval('{SecuenciaFolioNota}')";

    /// <summary>
    /// Seis lecturas en un solo viaje: la consulta con su paciente, médico y especialidad; sus
    /// diagnósticos, el principal primero; su nota de evolución, si tiene; sus acciones preventivas
    /// en orden de registro; y el folio de su receta, si tiene, con sus partidas.
    /// </summary>
    private static readonly string ConsultaNota =
        $"SELECT ci.{Id} AS {nameof(FilaNota.CitaId)}, co.{CO.FolioNota.Nombre}, " +
        $"ci.{Cita.Columnas.ClavePaciente.Nombre}, m.{Clave} AS {nameof(FilaNota.ClaveMedico)}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(FilaNota.Especialidad)}, co.{CO.InicioEn.Nombre}, " +
        $"co.{CO.Tipo.Nombre}, co.{CO.MotivoConsulta.Nombre}, co.{CO.PadecimientoActual.Nombre}, " +
        $"co.{CO.TensionArterialSistolica.Nombre}, co.{CO.TensionArterialDiastolica.Nombre}, co.{CO.FrecuenciaCardiaca.Nombre}, " +
        $"co.{CO.FrecuenciaRespiratoria.Nombre}, co.{CO.Temperatura.Nombre}, co.{CO.SaturacionOxigeno.Nombre}, " +
        $"co.{CO.PesoKg.Nombre}, co.{CO.TallaCm.Nombre}, co.{CO.ExploracionFisica.Nombre} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Especialidad.Tabla} s ON s.{Id} = m.{Medico.Columnas.EspecialidadId.Nombre} " +
        $"WHERE co.{Id} = @{IdConsulta.Nombre}; " +
        $"SELECT x.{Cie10.Columnas.Codigo.Nombre} AS {nameof(FilaDiagnostico.CodigoCie10)}, " +
        $"x.{Cie10.Columnas.Descripcion.Nombre} AS {nameof(FilaDiagnostico.Descripcion)}, " +
        $"d.{Diagnostico.Columnas.Tipo.Nombre} AS {nameof(FilaDiagnostico.Tipo)}, " +
        $"d.{Diagnostico.Columnas.Certeza.Nombre} AS {nameof(FilaDiagnostico.Certeza)} " +
        $"FROM {Diagnostico.Tabla} d JOIN {Cie10.Tabla} x ON x.{Id} = d.{Diagnostico.Columnas.Cie10Id.Nombre} " +
        $"WHERE d.{Diagnostico.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} " +
        $"ORDER BY d.{Diagnostico.Columnas.Tipo.Nombre}, x.{Cie10.Columnas.Codigo.Nombre}; " +
        $"SELECT {NotaEvolucion.Columnas.Evolucion.Nombre} AS {nameof(FilaEvolucion.Evolucion)}, " +
        $"{NotaEvolucion.Columnas.RespuestaTratamiento.Nombre} AS {nameof(FilaEvolucion.RespuestaTratamiento)}, " +
        $"{NotaEvolucion.Columnas.AjusteTratamiento.Nombre} AS {nameof(FilaEvolucion.AjusteTratamiento)} " +
        $"FROM {NotaEvolucion.Tabla} WHERE {NotaEvolucion.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre}; " +
        $"SELECT {AccionPreventiva.Columnas.Tipo.Nombre} AS {nameof(FilaAccion.Tipo)}, " +
        $"{AccionPreventiva.Columnas.Descripcion.Nombre} AS {nameof(FilaAccion.Descripcion)}, " +
        $"{AccionPreventiva.Columnas.Resultado.Nombre} AS {nameof(FilaAccion.Resultado)} " +
        $"FROM {AccionPreventiva.Tabla} WHERE {AccionPreventiva.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} " +
        $"ORDER BY {AccionPreventiva.Columnas.RegistradaEn.Nombre}, {Id}; " +
        $"SELECT {Receta.Columnas.Folio.Nombre} FROM {Receta.Tabla} WHERE {Receta.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre}; " +
        $"SELECT p.{PartidaReceta.Columnas.ClaveMedicamento.Nombre}, p.{PartidaReceta.Columnas.Dosis.Nombre}, " +
        $"p.{PartidaReceta.Columnas.ViaAdministracion.Nombre}, p.{PartidaReceta.Columnas.FrecuenciaHoras.Nombre}, " +
        $"p.{PartidaReceta.Columnas.DuracionDias.Nombre}, p.{PartidaReceta.Columnas.Cantidad.Nombre} " +
        $"FROM {PartidaReceta.Tabla} p JOIN {Receta.Tabla} r ON r.{Id} = p.{PartidaReceta.Columnas.RecetaId.Nombre} " +
        $"WHERE r.{Receta.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} ORDER BY p.{Id}; " +
        $"SELECT {SolicitudEstudio.Columnas.FolioImagenologia.Nombre} AS {nameof(FilaEstudio.FolioSolicitud)}, {SolicitudEstudio.Columnas.TipoEstudio.Nombre}, {SolicitudEstudio.Columnas.RegionAnatomica.Nombre} " +
        $"FROM {SolicitudEstudio.Tabla} WHERE {SolicitudEstudio.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} ORDER BY {Id}; " +
        $"SELECT {Referencia.Columnas.FolioDestino.Nombre} AS {nameof(ReferenciaNota.FolioSolicitud)}, {Referencia.Columnas.ServicioDestino.Nombre}, " +
        $"{Referencia.Columnas.Motivo.Nombre} FROM {Referencia.Tabla} " +
        $"WHERE {Referencia.Columnas.ConsultaId.Nombre} = @{IdConsulta.Nombre} ORDER BY {Id}";

    private static readonly string ActualizacionCierre =
        $"UPDATE {Consulta.Tabla} SET {CO.Estado.Nombre} = @{CO.Estado.Nombre}, {CO.PlanManejo.Nombre} = @{CO.PlanManejo.Nombre}, " +
        $"{CO.FechaSeguimiento.Nombre} = @{CO.FechaSeguimiento.Nombre}, {CO.FolioExpediente.Nombre} = @{CO.FolioExpediente.Nombre}, " +
        $"{CO.CerradaEn.Nombre} = @{CO.CerradaEn.Nombre} WHERE {Id} = @{IdConsulta.Nombre}";

    private static readonly string ConsultaParaRegistro =
        $"SELECT co.{Id}, co.{Clave}, co.{CO.Estado.Nombre}, co.{CO.Tipo.Nombre}, " +
        $"u.{Clave} AS {nameof(Domain.POCOS.ConsultaParaRegistro.ClaveUsuarioMedico)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"WHERE co.{Clave} = @{Clave} FOR UPDATE OF co";

    /// <summary>Las consultas de una página del historial, alias <c>co</c>.</summary>
    private static readonly string PaginaHistorial =
        $"(SELECT co.{Id}, co.{Clave}, co.{CO.InicioEn.Nombre}, co.{CO.Estado.Nombre}, ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"WHERE ci.{Cita.Columnas.ClavePaciente.Nombre} = @{Cita.Columnas.ClavePaciente.Nombre} " +
        $"ORDER BY co.{CO.InicioEn.Nombre} DESC, co.{Id} DESC LIMIT @{Limite.Nombre} OFFSET @{Desplazamiento.Nombre}) co";

    /// <summary>
    /// Dos lecturas en un solo viaje: las consultas de la página con sus diagnósticos, y sus estudios.
    /// La página se corta antes de unir los diagnósticos, para que cuente consultas y no filas.
    /// </summary>
    private static readonly string ConsultaHistorial =
        $"SELECT co.{Clave}, co.{CO.InicioEn.Nombre}, u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(FilaHistorial.NombreMedico)}, " +
        $"co.{CO.Estado.Nombre}, x.{Cie10.Columnas.Codigo.Nombre} AS {nameof(FilaHistorial.CodigoCie10)}, " +
        $"x.{Cie10.Columnas.Descripcion.Nombre} AS {nameof(FilaHistorial.DescripcionCie10)}, " +
        $"d.{Diagnostico.Columnas.Tipo.Nombre} AS {nameof(FilaHistorial.TipoDiagnostico)}, " +
        $"r.{Receta.Columnas.Folio.Nombre} AS {nameof(ConRecetaLeida.RecetaFolio)}, " +
        $"r.{Receta.Columnas.FolioFarmacia.Nombre} AS {nameof(ConRecetaLeida.RecetaFolioFarmacia)}, " +
        $"r.{Receta.Columnas.Estado.Nombre} AS {nameof(ConRecetaLeida.RecetaEstado)} " +
        $"FROM {PaginaHistorial} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = co.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"LEFT JOIN {Diagnostico.Tabla} d ON d.{Diagnostico.Columnas.ConsultaId.Nombre} = co.{Id} " +
        $"LEFT JOIN {Cie10.Tabla} x ON x.{Id} = d.{Diagnostico.Columnas.Cie10Id.Nombre} " +
        $"LEFT JOIN {Receta.Tabla} r ON r.{Receta.Columnas.ConsultaId.Nombre} = co.{Id} " +
        $"ORDER BY co.{CO.InicioEn.Nombre} DESC, co.{Id} DESC, d.{Diagnostico.Columnas.Tipo.Nombre}, x.{Cie10.Columnas.Codigo.Nombre}; " +
        $"SELECT co.{Clave} AS {nameof(EstudioDeConsulta.ClaveConsulta)}, s.{Clave}, s.{SolicitudEstudio.Columnas.TipoEstudio.Nombre}, " +
        $"s.{SolicitudEstudio.Columnas.RegionAnatomica.Nombre}, s.{SolicitudEstudio.Columnas.Prioridad.Nombre}, s.{SolicitudEstudio.Columnas.FolioImagenologia.Nombre} " +
        $"FROM {PaginaHistorial} JOIN {SolicitudEstudio.Tabla} s ON s.{SolicitudEstudio.Columnas.ConsultaId.Nombre} = co.{Id} ORDER BY s.{Id}";

    public async Task<HistorialLeido> ListarHistorialAsync(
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
        await using var lector = await conexion.QueryMultipleAsync(comando);
        var filas = await lector.ReadAsync<FilaHistorial>();
        return new HistorialLeido([.. filas], [.. await lector.ReadAsync<EstudioDeConsulta>()]);
    }

    /// <summary>Dos lecturas en un solo viaje: la consulta con su paciente, médico y especialidad, y sus diagnósticos, el principal primero.</summary>
    private static readonly string ConsultaHojaIndicaciones =
        $"SELECT co.{CO.Estado.Nombre}, ci.{Cita.Columnas.NombrePaciente.Nombre}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(HojaIndicaciones.NombreMedico)}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(HojaIndicaciones.Especialidad)}, co.{CO.InicioEn.Nombre}, " +
        $"co.{CO.PlanManejo.Nombre}, co.{CO.FechaSeguimiento.Nombre}, " +
        $"r.{Receta.Columnas.Folio.Nombre} AS {nameof(ConRecetaLeida.RecetaFolio)}, " +
        $"r.{Receta.Columnas.FolioFarmacia.Nombre} AS {nameof(ConRecetaLeida.RecetaFolioFarmacia)}, " +
        $"r.{Receta.Columnas.Estado.Nombre} AS {nameof(ConRecetaLeida.RecetaEstado)} " +
        $"FROM {Consulta.Tabla} co JOIN {Cita.Tabla} ci ON ci.{Id} = co.{CO.CitaId.Nombre} " +
        $"JOIN {Espacio.Tabla} e ON e.{Id} = ci.{Cita.Columnas.EspacioId.Nombre} " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{Medico.Columnas.UsuarioId.Nombre} " +
        $"JOIN {Especialidad.Tabla} s ON s.{Id} = m.{Medico.Columnas.EspecialidadId.Nombre} " +
        $"LEFT JOIN {Receta.Tabla} r ON r.{Receta.Columnas.ConsultaId.Nombre} = co.{Id} " +
        $"WHERE co.{Clave} = @{Clave}; " +
        $"SELECT x.{Cie10.Columnas.Codigo.Nombre} AS {nameof(DiagnosticoHoja.CodigoCie10)}, " +
        $"x.{Cie10.Columnas.Descripcion.Nombre} AS {nameof(DiagnosticoHoja.Descripcion)}, " +
        $"d.{Diagnostico.Columnas.Tipo.Nombre} AS {nameof(DiagnosticoHoja.Tipo)} " +
        $"FROM {Diagnostico.Tabla} d JOIN {Cie10.Tabla} x ON x.{Id} = d.{Diagnostico.Columnas.Cie10Id.Nombre} " +
        $"JOIN {Consulta.Tabla} co ON co.{Id} = d.{Diagnostico.Columnas.ConsultaId.Nombre} " +
        $"WHERE co.{Clave} = @{Clave} " +
        $"ORDER BY d.{Diagnostico.Columnas.Tipo.Nombre}, x.{Cie10.Columnas.Codigo.Nombre}; " +
        $"SELECT s.{Clave}, s.{SolicitudEstudio.Columnas.TipoEstudio.Nombre}, s.{SolicitudEstudio.Columnas.RegionAnatomica.Nombre}, s.{SolicitudEstudio.Columnas.Prioridad.Nombre}, " +
        $"s.{SolicitudEstudio.Columnas.FolioImagenologia.Nombre} FROM {SolicitudEstudio.Tabla} s " +
        $"JOIN {Consulta.Tabla} co ON co.{Id} = s.{SolicitudEstudio.Columnas.ConsultaId.Nombre} WHERE co.{Clave} = @{Clave} ORDER BY s.{Id}; " +
        $"SELECT r.{Referencia.Columnas.ServicioDestino.Nombre}, r.{Referencia.Columnas.Motivo.Nombre}, r.{Referencia.Columnas.Prioridad.Nombre}, " +
        $"r.{Referencia.Columnas.FolioDestino.Nombre} FROM {Referencia.Tabla} r " +
        $"JOIN {Consulta.Tabla} co ON co.{Id} = r.{Referencia.Columnas.ConsultaId.Nombre} WHERE co.{Clave} = @{Clave} ORDER BY r.{Id}";

    public async Task<HojaIndicaciones?> LeerHojaIndicacionesAsync(DbConnection conexion, Guid clave, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaHojaIndicaciones, Parametros((ColumnasComunes.Clave, clave)), cancellationToken: cancellationToken);
        await using var lector = await conexion.QueryMultipleAsync(comando);
        var hoja = await lector.ReadSingleOrDefaultAsync<HojaIndicaciones>();
        if (hoja is not null)
        {
            hoja.Diagnosticos = [.. await lector.ReadAsync<DiagnosticoHoja>()];
            hoja.Estudios = [.. await lector.ReadAsync<EstudioLeido>()];
            hoja.Referencias = [.. await lector.ReadAsync<ReferenciaLeida>()];
        }

        return hoja;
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

    public async Task<NotaConsulta> LeerNotaAsync(DbTransaction transaccion, long consultaId, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ConsultaNota, Parametros((IdConsulta, consultaId)), transaccion, cancellationToken: cancellationToken);
        await using var lector = await transaccion.Connection!.QueryMultipleAsync(comando);
        var fila = await lector.ReadSingleAsync<FilaNota>();
        var diagnosticos = await lector.ReadAsync<FilaDiagnostico>();
        var evolucion = await lector.ReadSingleOrDefaultAsync<FilaEvolucion>();
        var acciones = await lector.ReadAsync<FilaAccion>();
        var folioReceta = await lector.ReadSingleOrDefaultAsync<string>();
        var partidas = await lector.ReadAsync<FilaPartida>();
        var estudios = await lector.ReadAsync<FilaEstudio>();
        var referencias = await lector.ReadAsync<FilaReferencia>();
        return new NotaConsulta
        {
            CitaId = fila.CitaId,
            FolioNota = fila.FolioNota,
            ClavePaciente = fila.ClavePaciente,
            ClaveMedico = fila.ClaveMedico,
            Especialidad = fila.Especialidad,
            InicioEn = fila.InicioEn,
            Valoracion = fila.AValoracion(),
            Diagnosticos = [.. diagnosticos.Select(diagnostico => diagnostico.ADiagnostico())],
            NotaEvolucion = evolucion?.AEvolucion(),
            AccionesPreventivas = [.. acciones.Select(accion => accion.AAccion())],
            Receta = folioReceta is null ? null : new RecetaNota(folioReceta, [.. partidas.Select(partida => partida.APartida())]),
            Estudios = [.. estudios.Select(estudio => new EstudioNota(estudio.FolioSolicitud, estudio.TipoEstudio, estudio.RegionAnatomica))],
            Referencias = [.. referencias.Select(referencia => new ReferenciaNota(referencia.FolioSolicitud, referencia.ServicioDestino, referencia.Motivo))],
        };
    }

    public async Task CerrarAsync(DbTransaction transaccion, long consultaId, CierreConsulta cierre, CancellationToken cancellationToken)
    {
        var comando = new CommandDefinition(
            ActualizacionCierre,
            Parametros(
                (CO.Estado, nameof(EstadoConsulta.Cerrada)),
                (CO.PlanManejo, cierre.Captura.PlanManejo),
                (CO.FechaSeguimiento, cierre.Captura.FechaSeguimiento),
                (CO.FolioExpediente, cierre.FolioExpediente),
                (CO.CerradaEn, cierre.CerradaEn),
                (IdConsulta, consultaId)),
            transaccion,
            cancellationToken: cancellationToken);
        await transaccion.Connection!.ExecuteAsync(comando);
    }

    /// <summary>Fila de la consulta para su nota; los catálogos llegan como el nombre de su enum.</summary>
    private sealed class FilaNota
    {
        public long CitaId { get; init; }

        public string FolioNota { get; init; } = string.Empty;

        public Guid ClavePaciente { get; init; }

        public Guid ClaveMedico { get; init; }

        public string Especialidad { get; init; } = string.Empty;

        public DateTimeOffset InicioEn { get; init; }

        public string Tipo { get; init; } = string.Empty;

        public string MotivoConsulta { get; init; } = string.Empty;

        public string PadecimientoActual { get; init; } = string.Empty;

        public short TensionArterialSistolica { get; init; }

        public short TensionArterialDiastolica { get; init; }

        public short FrecuenciaCardiaca { get; init; }

        public short FrecuenciaRespiratoria { get; init; }

        public decimal Temperatura { get; init; }

        public short SaturacionOxigeno { get; init; }

        public decimal PesoKg { get; init; }

        public short TallaCm { get; init; }

        public string ExploracionFisica { get; init; } = string.Empty;

        public Valoracion AValoracion() => new(
            Enum.Parse<TipoConsulta>(Tipo),
            MotivoConsulta,
            PadecimientoActual,
            new SignosVitales(
                TensionArterialSistolica, TensionArterialDiastolica, FrecuenciaCardiaca, FrecuenciaRespiratoria,
                Temperatura, SaturacionOxigeno, PesoKg, TallaCm),
            ExploracionFisica);
    }

    private sealed class FilaDiagnostico
    {
        public string CodigoCie10 { get; init; } = string.Empty;

        public string Descripcion { get; init; } = string.Empty;

        public string Tipo { get; init; } = string.Empty;

        public string Certeza { get; init; } = string.Empty;

        public DiagnosticoNota ADiagnostico() =>
            new(CodigoCie10, Descripcion, Enum.Parse<TipoDiagnostico>(Tipo), Enum.Parse<CertezaDiagnostico>(Certeza));
    }

    private sealed class FilaEvolucion
    {
        public string Evolucion { get; init; } = string.Empty;

        public string RespuestaTratamiento { get; init; } = string.Empty;

        public string AjusteTratamiento { get; init; } = string.Empty;

        public EvolucionNota AEvolucion() =>
            new(Evolucion, Enum.Parse<Domain.Enums.RespuestaTratamiento>(RespuestaTratamiento), AjusteTratamiento);
    }

    private sealed class FilaAccion
    {
        public string Tipo { get; init; } = string.Empty;

        public string Descripcion { get; init; } = string.Empty;

        public string? Resultado { get; init; }

        public AccionPreventivaNota AAccion() => new(Enum.Parse<TipoAccionPreventiva>(Tipo), Descripcion, Resultado);
    }

    private sealed class FilaPartida
    {
        public string ClaveMedicamento { get; init; } = string.Empty;

        public string Dosis { get; init; } = string.Empty;

        public string ViaAdministracion { get; init; } = string.Empty;

        public short FrecuenciaHoras { get; init; }

        public short DuracionDias { get; init; }

        public short Cantidad { get; init; }

        public NuevaPartida APartida() => new(
            ClaveMedicamento, Dosis, Enum.Parse<Domain.Enums.ViaAdministracion>(ViaAdministracion), FrecuenciaHoras, DuracionDias, Cantidad);
    }

    /// <summary>Estudio de la consulta para su nota; el tipo llega como el nombre de su enum.</summary>
    private sealed class FilaReferencia
    {
        public string FolioSolicitud { get; init; } = string.Empty;

        public ServicioDestino ServicioDestino { get; init; }

        public string Motivo { get; init; } = string.Empty;
    }

    private sealed class FilaEstudio
    {
        public string FolioSolicitud { get; init; } = string.Empty;

        public Domain.Enums.TipoEstudio TipoEstudio { get; init; }

        public string RegionAnatomica { get; init; } = string.Empty;
    }
}
