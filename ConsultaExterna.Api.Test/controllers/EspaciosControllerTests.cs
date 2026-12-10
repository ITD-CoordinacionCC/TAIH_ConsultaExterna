using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class EspaciosControllerTests(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private const string Recepcion = UsuariosPrueba.RecepcionDisponibilidad;
    private const string Trauma = "Traumatología y Ortopedia";

    /// <summary>
    /// CU-02 · Consultar disponibilidad de citas. El reloj marca el 2026-12-10 a las 09:00 en Durango:
    /// los espacios de 08:00 a 09:00 ya pasaron y el de 09:30 está ocupado. Es una consulta: nunca guarda.
    /// </summary>
    [Theory]
    [InlineData(Recepcion, Trauma + "|2026-12-10|", HttpStatusCode.OK,
        "10:00:00 Pablo Ríos Luna Consultorio 6; 10:30:00 Pablo Ríos Luna Consultorio 6; 11:00:00 Nora Gil Ochoa Consultorio 7")]
    [InlineData(Recepcion, Trauma + "|2026-12-10|Nora Gil Ochoa", HttpStatusCode.OK, "11:00:00 Nora Gil Ochoa Consultorio 7")]
    [InlineData(Recepcion, Trauma + "|2026-12-09|", HttpStatusCode.OK, "")]
    [InlineData(Recepcion, "Pediatría|2026-12-10|", HttpStatusCode.OK, "")]
    [InlineData(Recepcion, "Especialidad inexistente|2026-12-10|", HttpStatusCode.OK, "")]
    [InlineData(Recepcion, "|2026-12-10|", HttpStatusCode.BadRequest, "El campo claveEspecialidad es obligatorio.")]
    [InlineData(Recepcion, Trauma + "||", HttpStatusCode.BadRequest, "El campo fecha es obligatorio.")]
    [InlineData(UsuariosPrueba.MedicoDisponibilidad, Trauma + "|2026-12-10|", HttpStatusCode.Forbidden, MensajesError.SinPermiso)]
    public async Task ConsultarDisponibilidad(string usuario, string consulta, HttpStatusCode codigo, string resultado)
    {
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);
        var especialidades = await cliente.CatalogoAsync(Rutas.Especialidades);
        var medicos = await cliente.CatalogoAsync(Rutas.Medicos);
        var antes = await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, HorariosPrueba.FechaDisponibilidad);

        using var respuesta = await cliente.GetAsync(ConsultaDisponibilidad.Desde(consulta).Ruta(Rutas.Espacios, especialidades, medicos));

        Assert.Equal(codigo, respuesta.StatusCode);
        using var json = await ApiCliente.LeerJsonAsync(respuesta);
        Assert.Equal(resultado, ConsultaDisponibilidad.Resumir(json));
        Assert.Equal(antes, await ConsultasPrueba.ContarEspaciosAsync(fabrica.CadenaConexion, HorariosPrueba.FechaDisponibilidad));
    }

    [Theory]
    [InlineData(Rutas.Espacios)]
    public async Task ConsultarDisponibilidad_SinToken_Regresa401(string ruta)
    {
        using var respuesta = await new ApiCliente(fabrica.CreateClient()).GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal([MensajesError.TokenRequerido], await ApiCliente.LeerErroresAsync(respuesta));
    }
}
