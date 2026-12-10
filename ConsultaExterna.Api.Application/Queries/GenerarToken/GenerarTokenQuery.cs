using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.GenerarToken;

public sealed record GenerarTokenQuery(string Usuario, string Contrasena) : IRequest<Resultado<TokenResponse>>;
