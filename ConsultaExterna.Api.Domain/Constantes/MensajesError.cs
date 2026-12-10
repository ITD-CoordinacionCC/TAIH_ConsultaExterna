namespace ConsultaExterna.Api.Domain.Constantes;

public static class MensajesError
{
    public const string Requerido = "El campo {0} es obligatorio.";
    public const string LongitudMaxima = "El campo {0} admite como máximo {1} caracteres.";
    public const string CredencialesInvalidas = "Usuario o contraseña incorrectos.";
    public const string TokenRequerido = "Se requiere un token válido.";
    public const string SinPermiso = "No tienes permiso para esta operación.";
    public const string LimiteExcedido = "Se superó el límite de solicitudes. Intenta más tarde.";
    public const string ErrorInesperado = "Ocurrió un error inesperado.";
}
