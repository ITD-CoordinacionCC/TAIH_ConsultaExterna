using ConsultaExterna.Api.Domain.dtos.responses;
using ConsultaExterna.Api.Domain.POCOS;

namespace ConsultaExterna.Api.Application.Commands.AgendarCita;

/// <summary>Respuestas de las citas a partir del espacio que ocupan.</summary>
public static class MapeoCitas
{
    /// <summary>La cita con la fecha, el horario, el médico y el consultorio de su espacio.</summary>
    public static CitaResponse Cita(Guid claveCita, EspacioDetalle espacio) => new()
    {
        Clave = claveCita,
        Fecha = espacio.Fecha,
        HoraInicio = espacio.HoraInicio,
        HoraFin = espacio.HoraFin,
        Medico = new MedicoResponse(espacio.ClaveMedico, espacio.NombreMedico, espacio.Especialidad),
        Consultorio = new ConsultorioResponse(espacio.ClaveConsultorio, espacio.NombreConsultorio),
    };

    /// <summary>El espacio como lo anuncia el socket.</summary>
    public static DisponibilidadEspacioResponse Disponibilidad(EspacioDetalle espacio, bool libre) => new()
    {
        ClaveEspacio = espacio.Clave,
        ClaveMedico = espacio.ClaveMedico,
        ClaveConsultorio = espacio.ClaveConsultorio,
        Especialidad = espacio.Especialidad,
        Fecha = espacio.Fecha,
        Hora = espacio.HoraInicio,
        Libre = libre,
    };
}
