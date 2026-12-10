namespace ConsultaExterna.Api.Domain.Constantes;

/// <summary>Expresiones regulares de validación.</summary>
public static class Patrones
{
    /// <summary>
    /// CURP de RENAPO: cuatro letras, fecha de nacimiento, sexo (H, M o X), entidad de nacimiento,
    /// tres consonantes internas, homoclave y dígito verificador.
    /// </summary>
    public const string Curp =
        "^[A-Z][AEIOUX][A-Z]{2}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[HMX]" +
        "(AS|BC|BS|CC|CL|CM|CS|CH|DF|DG|GR|GT|HG|JC|MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)" +
        "[B-DF-HJ-NP-TV-Z]{3}[A-Z0-9][0-9]$";
}
