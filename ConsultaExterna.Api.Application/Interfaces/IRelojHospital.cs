namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>Hora actual: en el reloj local del hospital o en UTC.</summary>
public interface IRelojHospital
{
    DateTime AhoraLocal();

    DateTimeOffset AhoraUtc();

    /// <summary>Un instante en el reloj local del hospital.</summary>
    DateTime ALocal(DateTimeOffset momento);
}
