using ConsultaExterna.Web.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace ConsultaExterna.Web.Services;

/// <summary>Cliente tipado de <c>GET api/interna/pacientes</c>.</summary>
public sealed class PacientesService(HttpClient http) : IPacientesService
{
    public async Task<ResultadoApi<PacienteModel>> BuscarPorCurpAsync(string curp, CancellationToken cancellationToken)
    {
        using var respuesta = await http.GetAsync(QueryHelpers.AddQueryString(RutasApi.Pacientes, "curp", curp), cancellationToken);
        return await LectorRespuestas.LeerAsync<PacienteModel>(respuesta, cancellationToken);
    }
}
