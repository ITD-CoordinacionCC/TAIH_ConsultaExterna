using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarDisponibilidad;

/// <summary>CU-02: espacios libres de una especialidad en una fecha; el médico es opcional.</summary>
public sealed record ConsultarDisponibilidadQuery(Guid ClaveEspecialidad, DateOnly Fecha, Guid? ClaveMedico)
    : IRequest<Resultado<List<EspacioDisponibleResponse>>>;
