using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Citas;

/// <summary>
/// REC-003 · Solicitudes de cita de otros módulos (recepción). Se elige una solicitud pendiente, se
/// buscan los espacios libres de su especialidad en su fecha sugerida, o en otra, y se agenda su cita
/// con el CU-04. El paciente y el motivo salen de la solicitud.
/// </summary>
public sealed class SolicitudesModel(
    ISolicitudesCitaService solicitudes,
    IEspaciosService espacios,
    ICitasService citas) : PageModel
{
    public const string NoPendiente = "La solicitud ya no está pendiente.";

    /// <summary>Clave de la solicitud elegida.</summary>
    [BindProperty(SupportsGet = true)]
    public Guid? Clave { get; set; }

    /// <summary>Fecha de los espacios; sin ella, la fecha sugerida de la solicitud.</summary>
    [BindProperty(SupportsGet = true)]
    [Display(Name = "Fecha")]
    public DateOnly? Fecha { get; set; }

    [BindProperty]
    public EntradaSolicitud Entrada { get; set; } = new();

    public List<SolicitudPendienteModel> Pendientes { get; private set; } = [];

    /// <summary>La solicitud elegida, si sigue pendiente.</summary>
    public SolicitudPendienteModel? Seleccionada { get; private set; }

    /// <summary>Espacios libres de la especialidad de la solicitud en la fecha.</summary>
    public List<EspacioDisponibleModel> Espacios { get; private set; } = [];

    /// <summary>Confirmación de la cita agendada; vacía mientras no se agende ninguna.</summary>
    public string? Confirmacion { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => CargarAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await CargarAsync(cancellationToken);
        if (Seleccionada is null)
        {
            ModelState.AddModelError(string.Empty, NoPendiente);
        }

        if (ModelState.IsValid)
        {
            var resultado = await citas.AgendarAsync(
                new AgendarCitaModel
                {
                    ClavePaciente = Seleccionada!.ClavePaciente,
                    ClaveEspacio = Entrada.ClaveEspacio!.Value,
                    Motivo = Seleccionada.Motivo,
                    ClaveSolicitud = Seleccionada.Clave,
                },
                cancellationToken);
            AgregarErrores(resultado.Errores);
            Confirmacion = resultado.EsExito ? AgendarModel.Confirmar(resultado.Datos!) : null;

            // Se vuelve a cargar para quitar la solicitud agendada y mostrar los espacios que siguen libres.
            await CargarAsync(cancellationToken);
        }

        return Page();
    }

    /// <summary>Las solicitudes pendientes y, si la elegida sigue pendiente, los espacios libres para ella.</summary>
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        var pendientes = await solicitudes.ListarPendientesAsync(cancellationToken);
        AgregarErrores(pendientes.Errores);
        Pendientes = pendientes.Datos!;
        Seleccionada = Pendientes.Find(solicitud => solicitud.Clave == Clave);
        if (Seleccionada is null)
        {
            return;
        }

        Fecha ??= Seleccionada.FechaSugerida;
        var libres = await espacios.ConsultarDisponibilidadAsync(Seleccionada.Especialidad.Clave, Fecha.Value, null, cancellationToken);
        AgregarErrores(libres.Errores);
        Espacios = libres.Datos!;
    }

    private void AgregarErrores(List<string> errores) =>
        errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
}

/// <summary>El espacio elegido para la cita de la solicitud.</summary>
public sealed class EntradaSolicitud
{
    [Display(Name = "Espacio")]
    [Required(ErrorMessage = "Elige el espacio.")]
    public Guid? ClaveEspacio { get; set; }
}
