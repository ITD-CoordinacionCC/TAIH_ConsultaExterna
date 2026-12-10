using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IGeneradorToken
{
    TokenResponse Generar(Usuario usuario);

    /// <summary>Token de la cuenta de servicio de Consulta Externa para llamar a otros módulos.</summary>
    string GenerarServicio();
}
