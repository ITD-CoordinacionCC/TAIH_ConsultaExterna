using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

/// <summary>
/// Tokens que no emitió Consulta Externa, sino otro módulo con la configuración común del
/// hospital. La API los valida con la llave, el emisor y la audiencia comunes, y autoriza por el
/// claim <c>rol</c>.
/// </summary>
public sealed class TokenHospitalTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Emisor = FabricaApi.Emisor;
    private const string Audiencia = FabricaApi.Audiencia;

    [Theory]
    [InlineData(Emisor, Audiencia, Roles.Recepcion, ModuloHospital.Codigo, HttpStatusCode.OK, "")]
    [InlineData(Emisor, Audiencia, Roles.Servicio, "TS", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    [InlineData("otro-emisor", Audiencia, Roles.Recepcion, ModuloHospital.Codigo, HttpStatusCode.Unauthorized, MensajesError.TokenRequerido)]
    [InlineData(Emisor, "otra-audiencia", Roles.Recepcion, ModuloHospital.Codigo, HttpStatusCode.Unauthorized, MensajesError.TokenRequerido)]
    public async Task ListarEspecialidades_ConTokenDeOtroModulo_LoValidaConLaConfiguracionComun(
        string emisor, string audiencia, string rol, string modulo, HttpStatusCode estado, string error)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        cliente.UsarToken(TokenHospital.Crear(emisor, audiencia, rol, modulo));

        using var respuesta = await cliente.GetAsync(Rutas.Especialidades);

        Assert.Equal(estado, respuesta.StatusCode);
        var errores = estado == HttpStatusCode.OK ? [] : await ApiCliente.LeerErroresAsync(respuesta);
        Assert.Equal(error.Length == 0 ? [] : [error], errores);
    }
}
