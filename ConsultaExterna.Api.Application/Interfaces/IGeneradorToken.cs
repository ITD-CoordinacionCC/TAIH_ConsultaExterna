using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Interfaces;

public interface IGeneradorToken
{
    TokenResponse Generar(Usuario usuario);
}
