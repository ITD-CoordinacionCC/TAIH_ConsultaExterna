namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Datos que se guardan al cerrar la consulta: lo que capturó el médico, el folio de Expediente y el momento del cierre.</summary>
public sealed record CierreConsulta(NuevoCierre Captura, string FolioExpediente, DateTimeOffset CerradaEn);
