using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;
using MediatR;

namespace ConsultaExterna.Api.Application.Commands.RegistrarNotaEvolucion;

/// <summary>CU-11: el médico (el usuario del token) registra la nota de evolución de su consulta subsecuente abierta.</summary>
public sealed record RegistrarNotaEvolucionCommand(Guid ClaveConsulta, Guid ClaveUsuarioMedico, NuevaNotaEvolucion Nota)
    : IRequest<Resultado<NotaEvolucionResponse>>;
