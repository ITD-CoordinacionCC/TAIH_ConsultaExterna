namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>Tamaños de las columnas; los usan las entidades, la validación y los parámetros.</summary>
public static class Longitudes
{
    public const int NombreUsuario = 50;

    /// <summary>bcrypt solo considera los primeros 72 bytes de la contraseña.</summary>
    public const int Contrasena = 72;

    public const int ContrasenaHash = 60;
    public const int NombreCompleto = 150;
    public const int Rol = 20;
    public const int NombreEspecialidad = 100;
    public const int NombreConsultorio = 50;
    public const int MotivoCita = 200;
    public const int EstadoCita = 20;
    public const int TipoConsulta = 20;
    public const int MotivoConsulta = 500;
    public const int TextoClinico = 2000;
    public const int EstadoConsulta = 20;
    public const int CodigoCie10 = 10;
    public const int DescripcionCie10 = 200;
    public const int TipoDiagnostico = 20;
    public const int CertezaDiagnostico = 20;
    public const int ObservacionesDiagnostico = 500;
    public const int RespuestaTratamiento = 20;
    public const int TipoAccionPreventiva = 20;
    public const int DescripcionAccionPreventiva = 500;
    public const int ResultadoAccionPreventiva = 200;
    public const int MotivoCancelacion = 200;
    public const int Folio = 30;

    /// <summary>Código del módulo que manda una solicitud de cita (REC-003), como "HOS".</summary>
    public const int ModuloOrigen = 10;
    public const int ClaveMedicamento = 20;
    public const int CedulaProfesional = 20;
    public const int Dosis = 50;
    public const int ViaAdministracion = 15;
    public const int EstadoReceta = 20;
    public const int TipoEstudio = 15;
    public const int PrioridadEstudio = 15;
    public const int RegionAnatomica = 100;
    public const int JustificacionClinica = 500;
    public const int ServicioDestino = 20;
    public const int MotivoReferencia = 500;

    /// <summary>Clave de un procedimiento del catálogo de Quirófano (ENV-008).</summary>
    public const int ClaveProcedimiento = 15;
    public const int PrioridadReferencia = 15;
}
