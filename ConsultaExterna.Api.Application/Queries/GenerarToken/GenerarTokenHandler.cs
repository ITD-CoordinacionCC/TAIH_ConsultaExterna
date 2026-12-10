using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.GenerarToken;

public sealed class GenerarTokenHandler(
    IConexionesBaseDatos conexiones,
    IUsuariosRepository usuarios,
    IGeneradorToken generadorToken) : IRequestHandler<GenerarTokenQuery, Resultado<TokenResponse>>
{
    public async Task<Resultado<TokenResponse>> Handle(GenerarTokenQuery query, CancellationToken cancellationToken)
    {
        await using var conexion = await conexiones.AbrirLecturaAsync(cancellationToken);
        var usuario = await usuarios.ObtenerPorCredencialesAsync(
            conexion, query.Usuario, query.Contrasena, cancellationToken);

        return usuario is null
            ? Resultado<TokenResponse>.Fallo(TipoFalla.NoAutenticado, [MensajesError.CredencialesInvalidas])
            : Resultado<TokenResponse>.Exito(generadorToken.Generar(usuario));
    }
}
