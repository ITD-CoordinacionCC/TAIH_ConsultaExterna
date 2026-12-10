namespace ConsultaExterna.Api.Domain.POCOS;

/// <summary>Receta que se envía a Farmacia (FAR-3): su folio, su consulta, la emisión en hora local y sus partidas.</summary>
public sealed record RecetaFarmacia(string Folio, ConsultaParaReceta Consulta, DateTime EmitidaLocal, List<NuevaPartida> Partidas);

/// <summary>Lo que Farmacia regresa de la receta: su folio y su estado.</summary>
public sealed record RecetaRegistrada(string FolioFarmacia, Enums.EstadoReceta Estado);
