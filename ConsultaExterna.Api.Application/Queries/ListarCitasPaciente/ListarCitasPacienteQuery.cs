using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarCitasPaciente;

/// <summary>Citas agendadas de un paciente, para que recepción elija la que reprograma (CU-05).</summary>
public sealed record ListarCitasPacienteQuery(Guid ClavePaciente) : IRequest<Resultado<List<CitaResponse>>>;
