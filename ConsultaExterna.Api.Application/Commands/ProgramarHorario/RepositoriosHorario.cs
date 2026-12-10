using ConsultaExterna.Api.Application.Interfaces;
using ConsultaExterna.Api.Domain.Entidades;

namespace ConsultaExterna.Api.Application.Commands.ProgramarHorario;

/// <summary>Repositorios que usa el CU-01. Todos trabajan sobre la misma transacción.</summary>
public sealed class RepositoriosHorario(
    IMedicosRepository medicos,
    IRepository<Consultorio> consultorios,
    IHorariosRepository horarios,
    IRepository<Espacio> espacios)
{
    public IMedicosRepository Medicos => medicos;

    public IRepository<Consultorio> Consultorios => consultorios;

    public IHorariosRepository Horarios => horarios;

    public IRepository<Espacio> Espacios => espacios;
}
