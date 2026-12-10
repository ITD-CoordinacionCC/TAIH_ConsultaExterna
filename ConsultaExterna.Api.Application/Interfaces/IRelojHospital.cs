namespace ConsultaExterna.Api.Application.Interfaces;

/// <summary>Hora actual en el reloj local del hospital.</summary>
public interface IRelojHospital
{
    DateTime AhoraLocal();
}
