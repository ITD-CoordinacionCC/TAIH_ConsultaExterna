namespace ConsultaExterna.Web.Models;

public sealed record TokenModel(string Token, DateTime ExpiraEn, string Rol, string Nombre);
