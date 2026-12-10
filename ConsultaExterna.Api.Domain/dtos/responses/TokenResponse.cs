namespace ConsultaExterna.Api.Domain.dtos.responses;

public sealed record TokenResponse(string Token, DateTime ExpiraEn, string Rol, string Nombre);
