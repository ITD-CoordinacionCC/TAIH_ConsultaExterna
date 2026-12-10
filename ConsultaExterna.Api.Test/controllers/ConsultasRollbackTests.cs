using System.Net;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Test.BaseDatos;
using ConsultaExterna.Api.Test.config;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Api.Test.controllers;

public sealed class ConsultasRollbackTests(FabricaApiConFalla fabrica) : IClassFixture<FabricaApiConFalla>
{
    /// <summary>La consulta se guarda y el repositorio falla al pasar la cita a EnConsulta: no queda la consulta y la cita sigue en espera.</summary>
    [Theory]
    [InlineData(UsuariosPrueba.MedicoConsultas, "10:00")]
    public async Task IniciarConsulta_SiFallaAMitadDelGuardado_LaCitaSigueEnEspera(string usuario, string hora)
    {
        var claveCita = await ConsultasControllerTests.ClaveCitaAsync(fabrica.CadenaConexion, hora);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Consultas, SolicitudConsulta.Cuerpo(claveCita, SolicitudConsulta.Valida));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("EnEspera · 2026-12-10T14:45:00Z", await ConsultasPrueba.EstadoCitaAsync(fabrica.CadenaConexion, claveCita));
        Assert.Equal("sin consulta", await ConsultasPrueba.ConsultaDeCitaAsync(fabrica.CadenaConexion, claveCita));
    }

    /// <summary>
    /// Expediente recibe la nota y el repositorio falla al pasar la cita a Atendida: la consulta sigue
    /// abierta y la cita en consulta. El reintento mandará el mismo folio, que Expediente ya tiene.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.MedicoCierre, CierrePrueba.Rollback)]
    public async Task CerrarConsulta_SiFallaAMitadDelGuardado_LaConsultaSigueAbierta(string usuario, string hora)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDelCierre, hora);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(Rutas.Cierre(claveConsulta), new { planManejo = "Reposo" });

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("Abierta · EnConsulta", await ConsultasPrueba.CierreAsync(fabrica.CadenaConexion, claveConsulta));
        Assert.NotNull(ExpedienteFalso.Nota((await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta))!));
    }

    /// <summary>
    /// Farmacia recibe la receta y el repositorio falla al guardar la segunda partida: no queda ni la
    /// receta ni sus partidas. El reintento mandará el mismo folio, que Farmacia ya tiene.
    /// </summary>
    [Theory]
    [InlineData(UsuariosPrueba.MedicoReceta, RecetaPrueba.Rollback)]
    public async Task EmitirReceta_SiFallaAMitadDelGuardado_NoQuedaLaReceta(string usuario, string hora)
    {
        var claveConsulta = await ClavesConsulta.ClaveAsync(fabrica.CadenaConexion, UsuariosPrueba.MedicoDeLaReceta, hora);
        var cliente = new ApiCliente(fabrica.CreateClient());
        await cliente.AutenticarAsync(usuario);

        using var respuesta = await cliente.PostJsonAsync(
            Rutas.Receta(claveConsulta),
            RecetaControllerTests.Cuerpo(FarmaciaFalso.ClaveMetformina + "|850 mg|ORAL|12|30|2;" + FarmaciaFalso.ClaveParacetamol + "|500 mg|ORAL|8|5|1"));

        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        Assert.Equal([MensajesError.ErrorInesperado], await ApiCliente.LeerErroresAsync(respuesta));
        Assert.Equal("sin receta", await ConsultasPrueba.RecetaAsync(fabrica.CadenaConexion, claveConsulta));
        Assert.NotNull(FarmaciaFalso.Receta(
            RecetaControllerTests.FolioReceta(await ConsultasPrueba.FolioNotaAsync(fabrica.CadenaConexion, claveConsulta))));
    }
}
