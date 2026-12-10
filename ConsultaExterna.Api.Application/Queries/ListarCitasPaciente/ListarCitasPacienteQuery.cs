using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.ListarCitasPaciente;

/// <summary>
/// Citas agendadas de un paciente, para que recepción elija la que reprograma (CU-05) o, solo las de
/// hoy, la cita a la que llegó (CU-07).
/// </summary>
public sealed record ListarCitasPacienteQuery(Guid ClavePaciente, bool SoloHoy) : IRequest<Resultado<List<CitaResponse>>>;
