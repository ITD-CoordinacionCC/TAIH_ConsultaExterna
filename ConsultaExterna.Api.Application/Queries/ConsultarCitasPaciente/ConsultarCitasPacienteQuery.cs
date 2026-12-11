using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ConsultarCitasPaciente;

/// <summary>REC-001: todas las citas de un paciente, para el seguimiento social de Trabajo Social.</summary>
public sealed record ConsultarCitasPacienteQuery(Guid ClavePaciente) : IRequest<Resultado<List<CitaPacienteResponse>>>;
