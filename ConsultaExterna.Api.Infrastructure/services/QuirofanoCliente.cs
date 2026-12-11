using System.Net.Http.Json;
using System.Text.Json;
using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Quirófano según su contrato (ENV-008, su REC-001): la solicitud de cirugía va en
/// <c>data.attributes</c> con la clave de la referencia como <c>claveOrigen</c>, para que un reenvío no
/// la duplique, y el procedimiento sale de su catálogo.
/// </summary>
public sealed class QuirofanoCliente(HttpClient http, ILogger<QuirofanoCliente> logger) : IQuirofanoCliente
{
    public const string Ruta = "api/externa/v1/solicitudes-cirugia";
    public const string RutaProcedimientos = "api/externa/v1/procedimientos";
    public const string TipoSolicitud = "solicitudCirugia";

    private static readonly DestinoHttp Destino = new("Quirófano", MensajesError.QuirofanoNoDisponible);

    public ServicioDestino Servicio => ServicioDestino.Quirofano;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino).EnviarAsync(Ruta, Cuerpo(referencia), referencia.Folio, cancellationToken);

    public async Task<Resultado<List<ProcedimientoQuirurgicoResponse>>> ListarProcedimientosAsync(CancellationToken cancellationToken)
    {
        try
        {
            var catalogo = await http.GetFromJsonAsync<RespuestaProcedimientos>(RutaProcedimientos, EnvioReferencia.Opciones, cancellationToken)
                ?? throw new JsonException("Quirófano respondió el catálogo con un cuerpo nulo.");
            return Resultado<List<ProcedimientoQuirurgicoResponse>>.Exito(catalogo.Data.Attributes.ConvertAll(
                procedimiento => new ProcedimientoQuirurgicoResponse(procedimiento.ClaveProcedimiento, procedimiento.Nombre)));
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(error, "Quirófano no respondió su catálogo de procedimientos.");
            return Resultado<List<ProcedimientoQuirurgicoResponse>>.Fallo(TipoFalla.ServicioExterno, [MensajesError.QuirofanoNoDisponible]);
        }
    }

    /// <summary>
    /// El cuerpo de la solicitud: el folio y la clave de la referencia, el paciente, el procedimiento, el
    /// diagnóstico, el tipo de cirugía y la sangre. Consulta Externa no tiene el <c>personalUuid</c> del
    /// médico ni la edad o el embarazo del paciente, así que viajan nulos; no hay sangre de estabilización.
    /// </summary>
    private static SolicitudCirugia Cuerpo(ReferenciaEnviada referencia)
    {
        var cirugia = referencia.Referencia.Cirugia!;
        return new SolicitudCirugia(new RecursoSolicitud(TipoSolicitud, new AtributosSolicitud(
            ModuloHospital.Codigo,
            referencia.Folio,
            referencia.Clave,
            referencia.Consulta.ClavePaciente,
            null,
            cirugia.ClaveProcedimiento,
            referencia.Diagnostico.Descripcion,
            referencia.Diagnostico.CodigoCie10,
            cirugia.TipoCirugia,
            null,
            null,
            cirugia.RequiereSangre,
            cirugia.ComponenteSangre,
            cirugia.UnidadesSangre,
            [])));
    }

    internal sealed record SolicitudCirugia(RecursoSolicitud Data);

    internal sealed record RecursoSolicitud(string Type, AtributosSolicitud Attributes);

    internal sealed record AtributosSolicitud(
        string ModuloOrigen,
        string FolioReferencia,
        Guid ClaveOrigen,
        Guid PacienteUuid,
        Guid? MedicoSolicitanteUuid,
        string ClaveProcedimiento,
        string Diagnostico,
        string Cie10,
        TipoCirugia TipoCirugia,
        int? EdadPaciente,
        bool? PacienteEmbarazada,
        bool RequiereSangre,
        ComponenteSangre? ComponenteSangre,
        int? UnidadesSangre,
        List<object> SangreEstabilizacion);

    /// <summary>El catálogo: <c>attributes</c> es la lista; la especialidad y la duración no se usan.</summary>
    private sealed record RespuestaProcedimientos(CatalogoProcedimientos Data);

    private sealed record CatalogoProcedimientos(string Type, List<ProcedimientoCatalogo> Attributes);

    private sealed record ProcedimientoCatalogo(string ClaveProcedimiento, string Nombre);
}
