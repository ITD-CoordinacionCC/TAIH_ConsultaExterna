using System.Data;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Domain.Entidades;

/// <summary>
/// Médico del catálogo propio: un usuario con rol Médico, su cédula y su especialidad. Se lee siempre
/// con su nombre y su especialidad, como <see cref="MedicoDetalle"/>.
/// </summary>
public sealed class Medico : IEntidad
{
    public static class Columnas
    {
        public static readonly Columna UsuarioId = new("usuario_id", DbType.Int64);
        public static readonly Columna EspecialidadId = new("especialidad_id", DbType.Int64);

        /// <summary>Se carga con el catálogo; la receta la lee para Farmacia (CU-17).</summary>
        public static readonly Columna CedulaProfesional = new("cedula_profesional", DbType.String, Longitudes.CedulaProfesional);
    }

    public static string Tabla => "medicos";

    public static List<Columna> ColumnasDatos => [Columnas.UsuarioId, Columnas.EspecialidadId];
}
