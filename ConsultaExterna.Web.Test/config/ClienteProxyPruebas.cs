using Yarp.ReverseProxy.Forwarder;

namespace ConsultaExterna.Web.Test.config;

/// <summary>El proxy del socket de la Web reenvía al servidor de pruebas de la API, no a una API real.</summary>
public sealed class ClienteProxyPruebas(Func<HttpMessageHandler> crearHandler) : IForwarderHttpClientFactory
{
    public HttpMessageInvoker CreateClient(ForwarderHttpClientContext context) => new(crearHandler());
}
