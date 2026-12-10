using ConsultaExterna.Api.Application.Resultados;
using ConsultaExterna.Api.Domain.dtos.responses;
using MediatR;

namespace ConsultaExterna.Api.Application.Queries.BuscarPaciente;

/// <summary>CU-03: el paciente con esa CURP y si tiene derecho al servicio.</summary>
public sealed record BuscarPacienteQuery(string Curp) : IRequest<Resultado<PacienteResponse>>;
