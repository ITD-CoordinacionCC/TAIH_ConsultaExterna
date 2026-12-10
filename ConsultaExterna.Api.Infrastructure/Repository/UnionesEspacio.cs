using ConsultaExterna.Api.Domain.Entidades;
using ConsultaExterna.Api.Domain.POCOS;
using E = ConsultaExterna.Api.Domain.Entidades.Espacio.Columnas;
using H = ConsultaExterna.Api.Domain.Entidades.HorarioAtencion.Columnas;
using M = ConsultaExterna.Api.Domain.Entidades.Medico.Columnas;

namespace ConsultaExterna.Api.Infrastructure.Repository;

/// <summary>
/// SQL común para leer un espacio (<c>e</c>) con su horario (<c>h</c>), su médico (<c>m</c>, <c>u</c>),
/// su especialidad (<c>s</c>) y su consultorio (<c>c</c>).
/// </summary>
internal static class UnionesEspacio
{
    private static readonly string Id = ColumnasComunes.Id.Nombre;
    private static readonly string Clave = ColumnasComunes.Clave.Nombre;

    /// <summary>Fecha, horario, médico y consultorio, con los nombres de las propiedades de los POCOS de detalle.</summary>
    public static readonly string Datos =
        $"h.{H.Fecha.Nombre}, e.{E.HoraInicio.Nombre}, e.{E.HoraFin.Nombre}, " +
        $"m.{Clave} AS {nameof(EspacioDetalle.ClaveMedico)}, " +
        $"u.{Usuario.Columnas.Nombre.Nombre} AS {nameof(EspacioDetalle.NombreMedico)}, " +
        $"s.{Especialidad.Columnas.Nombre.Nombre} AS {nameof(EspacioDetalle.Especialidad)}, " +
        $"c.{Clave} AS {nameof(EspacioDetalle.ClaveConsultorio)}, " +
        $"c.{Consultorio.Columnas.Nombre.Nombre} AS {nameof(EspacioDetalle.NombreConsultorio)}";

    public static readonly string Tablas =
        $"{Espacio.Tabla} e " +
        $"JOIN {HorarioAtencion.Tabla} h ON h.{Id} = e.{E.HorarioId.Nombre} " +
        $"JOIN {Medico.Tabla} m ON m.{Id} = h.{H.MedicoId.Nombre} " +
        $"JOIN {Usuario.Tabla} u ON u.{Id} = m.{M.UsuarioId.Nombre} " +
        $"JOIN {Especialidad.Tabla} s ON s.{Id} = m.{M.EspecialidadId.Nombre} " +
        $"JOIN {Consultorio.Tabla} c ON c.{Id} = h.{H.ConsultorioId.Nombre}";
}
