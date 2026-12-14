using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// CU-04 · Agendar cita (recepción). Se busca al paciente por su CURP y los espacios libres por
/// especialidad y fecha; luego se elige el espacio y se captura el motivo.
/// </summary>
public sealed class AgendarModel(
    IEspecialidadesService especialidades,
    IPacientesService pacientes,
    IEspaciosService espacios,
    ICitasService citas) : BusquedaCitaModel(especialidades, pacientes, espacios)
{
    [BindProperty]
    public EntradaCita Entrada { get; set; } = new();

    /// <summary>Confirmación de la cita agendada; vacía mientras no se agende ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var resultado = await citas.AgendarAsync(Entrada.AModelo(), cancellationToken);
            AgregarErrores(resultado.Errores);
            Confirmacion = resultado.EsExito ? Confirmar(resultado.Datos!) : null;
        }

        // Se vuelve a buscar para mostrar los espacios que siguen libres.
        await CargarAsync(cancellationToken);
        return Page();
    }

    /// <summary>Confirmación de la cita agendada; la usa también la página de las solicitudes de otros módulos.</summary>
    public static string Confirmar(CitaModel cita) => string.Create(
        CultureInfo.InvariantCulture,
        $"Cita agendada el {cita.Fecha:dd/MM/yyyy} de {cita.HoraInicio:HH\\:mm} a {cita.HoraFin:HH\\:mm} " +
        $"con {cita.Medico.Nombre} en {cita.Consultorio.Nombre}.");
}

/// <summary>Cita por agendar: el paciente encontrado, el espacio elegido y el motivo.</summary>
public sealed class EntradaCita
{
    public const int MotivoMaximo = 200;

    [Required(ErrorMessage = "Busca al paciente.")]
    public Guid? ClavePaciente { get; set; }

    [Display(Name = "Espacio")]
    [Required(ErrorMessage = "Elige el espacio.")]
    public Guid? ClaveEspacio { get; set; }

    [Display(Name = "Motivo de la consulta")]
    [Required(ErrorMessage = "Captura el motivo.")]
    [MaxLength(MotivoMaximo, ErrorMessage = "El motivo admite como máximo {1} caracteres.")]
    public string? Motivo { get; set; }

    public AgendarCitaModel AModelo() => new()
    {
        ClavePaciente = ClavePaciente!.Value,
        ClaveEspacio = ClaveEspacio!.Value,
        Motivo = Motivo!,
    };
}
