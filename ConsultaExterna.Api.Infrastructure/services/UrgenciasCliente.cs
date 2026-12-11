using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.Constantes;
using ConsultaExterna.Api.Domain.Enums;
using ConsultaExterna.Api.Domain.POCOS;
using Microsoft.Extensions.Logging;

namespace ConsultaExterna.Api.Infrastructure.services;

/// <summary>
/// Cliente de la API de Urgencias, según el contrato acordado de ENV-010: la referencia viaja con el
/// folio de Consulta Externa (con el mismo folio, Urgencias responde 200 con el mismo folio suyo), el
/// paciente, el motivo, el diagnóstico como texto, la prioridad (<c>NORMAL</c> o <c>URGENTE</c>) y el
/// médico. Como lo implementó Urgencias, la respuesta trae <c>folioSolicitud</c>, <c>estado</c> y
/// <c>fecha</c> en la raíz, sin <c>data</c> ni <c>attributes</c>. Mientras sus pendientes no se
/// resuelvan, el diagnóstico va como "código descripción" y el médico con su clave pública.
/// </summary>
public sealed class UrgenciasCliente(HttpClient http, ILogger<UrgenciasCliente> logger) : IUrgenciasCliente
{
    public const string Ruta = "api/externa/v1/referencias";

    private static readonly DestinoHttp Destino = new("Urgencias", MensajesError.UrgenciasNoDisponible);

    public ServicioDestino Servicio => ServicioDestino.Urgencias;

    public Task<Resultado<string>> ReferirAsync(ReferenciaEnviada referencia, CancellationToken cancellationToken) =>
        new EnvioReferencia(http, logger, Destino)
            .EnviarAsync<CuerpoUrgencias, RespuestaUrgencias>(Ruta, Cuerpo(referencia), referencia.Folio, cancellationToken);

    /// <summary>Urgencias solo distingue lo urgente: las prioridades ordinaria y preferente son normales.</summary>
    private static CuerpoUrgencias Cuerpo(ReferenciaEnviada referencia) => new(
        ModuloHospital.Codigo,
        referencia.Folio,
        referencia.Consulta.ClavePaciente,
        referencia.Referencia.Motivo,
        $"{referencia.Diagnostico.CodigoCie10} {referencia.Diagnostico.Descripcion}",
        referencia.Referencia.Prioridad == PrioridadReferencia.Urgente ? PrioridadUrgencias.Urgente : PrioridadUrgencias.Normal,
        referencia.Consulta.ClaveMedico);

    private enum PrioridadUrgencias
    {
        Normal,
        Urgente,
    }

    /// <summary>Respuesta 201 o 200; el estado y la fecha no se usan.</summary>
    private sealed record RespuestaUrgencias(string FolioSolicitud) : IFolioDestino;

    private sealed record CuerpoUrgencias(
        string ModuloOrigen,
        string FolioReferencia,
        Guid PacienteUuid,
        string Motivo,
        string Diagnostico,
        PrioridadUrgencias Prioridad,
        Guid PersonalUuid);
}
