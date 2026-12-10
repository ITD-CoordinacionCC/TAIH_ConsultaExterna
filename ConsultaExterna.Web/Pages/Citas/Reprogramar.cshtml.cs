using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// CU-05 · Reprogramar cita (recepción). Se busca al paciente por su CURP, con sus citas agendadas,
/// y los espacios libres por especialidad y fecha; luego se elige la cita y el nuevo espacio.
/// </summary>
public sealed class ReprogramarModel(
    IEspecialidadesService especialidades,
    IPacientesService pacientes,
    IEspaciosService espacios,
    ICitasService citas) : BusquedaCitaModel(especialidades, pacientes, espacios)
{
    [BindProperty]
    public EntradaReprogramacion Entrada { get; set; } = new();

    /// <summary>Citas agendadas del paciente encontrado.</summary>
    public List<CitaModel> Citas { get; private set; } = [];

    /// <summary>Confirmación de la cita reprogramada; vacía mientras no se reprograme ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await citas.ReprogramarAsync(Entrada.ClaveCita!.Value, Entrada.ClaveEspacio!.Value, cancellationToken);
            AgregarErrores(resultado.Errores);
            Confirmacion = resultado.EsExito ? Confirmar(resultado.Datos!) : null;
        }

        // Se vuelve a buscar para mostrar las citas en su nuevo horario y los espacios que siguen libres.
        await CargarAsync(cancellationToken);
        return Page();
    }

    protected override async Task CargarDelPacienteAsync(PacienteModel paciente, CancellationToken cancellationToken)
    {
        var agendadas = await citas.ListarDePacienteAsync(paciente.Clave, soloHoy: false, cancellationToken);
        AgregarErrores(agendadas.Errores);
        Citas = agendadas.Datos!;
    }

    private static string Confirmar(CitaModel cita) => string.Create(
        CultureInfo.InvariantCulture,
        $"Cita reprogramada al {cita.Fecha:dd/MM/yyyy} de {cita.HoraInicio:HH\\:mm} a {cita.HoraFin:HH\\:mm} " +
        $"con {cita.Medico.Nombre} en {cita.Consultorio.Nombre}.");
}

/// <summary>La cita que se mueve y el espacio libre al que se mueve.</summary>
public sealed class EntradaReprogramacion
{
    [Display(Name = "Cita")]
    [Required(ErrorMessage = "Elige la cita.")]
    public Guid? ClaveCita { get; set; }

    [Display(Name = "Nuevo espacio")]
    [Required(ErrorMessage = "Elige el espacio.")]
    public Guid? ClaveEspacio { get; set; }
}
