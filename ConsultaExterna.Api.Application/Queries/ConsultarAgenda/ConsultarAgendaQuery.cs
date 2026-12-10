using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarAgenda;

/// <summary>CU-08: citas del médico que es el usuario indicado, en la fecha indicada.</summary>
public sealed record ConsultarAgendaQuery(Guid ClaveUsuario, DateOnly Fecha) : IRequest<Resultado<List<CitaAgendaResponse>>>;
