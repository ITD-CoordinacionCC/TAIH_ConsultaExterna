using ConsultaExterna.Api.Domain.Enums;

namespace ConsultaExterna.Api.Domain.dtos.responses;

public sealed record TokenResponse(string Token, DateTime ExpiraEn, Rol Rol, string Nombre);
