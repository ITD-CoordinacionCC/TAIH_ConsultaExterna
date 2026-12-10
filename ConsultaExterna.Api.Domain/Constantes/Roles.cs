namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>Valores del claim <c>rol</c>, con los códigos del contrato del hospital.</summary>
public static class Roles
{
    public const string Recepcion = "CE_RECEPCION";
    public const string Medico = "CE_MEDICO";
    public const string JefeServicio = "CE_JEFE_SERVICIO";

    /// <summary>Cuenta de servicio de un módulo en las llamadas entre módulos.</summary>
    public const string Servicio = "SERVICIO";
}
