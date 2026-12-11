using System.Globalization;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Consultas;

/// <summary>
/// CU-13 · Consultar historial de consultas del paciente. Se abre desde cualquier cita de la agenda;
/// muestra las consultas del paciente de la más reciente a la más antigua, en páginas de diez, con la
/// fecha en hora local. La API revisa que la página sea válida.
/// </summary>
public sealed class HistorialModel(IConsultasService consultas, RelojHospital reloj) : PageModel
{
    public const string Abierta = "ABIERTA";
    public const string Cerrada = "CERRADA";
    public const int TamanoPagina = 10;
    public const string SinConsultas = "El paciente no tiene consultas en esta página.";
    public const string SinDiagnosticos = "—";
    public const string SinReceta = "—";
    public const string SinEstudios = "—";
    private const string FormatoFecha = "dd/MM/yyyy HH:mm";

    /// <summary>Texto de cada estado y tipo de diagnóstico que manda la API.</summary>
    private static readonly Dictionary<string, string> Textos = new()
    {
        [Abierta] = "Abierta",
        [Cerrada] = "Cerrada",
        [EntradaDiagnostico.Principal] = "principal",
        [EntradaDiagnostico.Secundario] = "secundario",
    };

    [BindProperty(SupportsGet = true)]
    public Guid ClavePaciente { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Pagina { get; set; } = 1;

    public List<FilaHistorial> Consultas { get; private set; } = [];

    public bool HayAnterior => Pagina > 1;

    /// <summary>Una página llena puede tener otra después.</summary>
    public bool HaySiguiente => Consultas.Count == TamanoPagina;

    public int PaginaAnterior => Pagina - 1;

    public int PaginaSiguiente => Pagina + 1;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var resultado = await consultas.ConsultarHistorialAsync(ClavePaciente, Pagina, cancellationToken);
        resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
        Consultas = resultado.Datos!.ConvertAll(AFila);
    }

    private FilaHistorial AFila(ConsultaHistorialModel consulta) => new(
        reloj.ALocal(consulta.InicioEn.UtcDateTime).ToString(FormatoFecha, CultureInfo.InvariantCulture),
        consulta.NombreMedico,
        Diagnosticos(consulta.Diagnosticos),
        Texto(consulta.Estado),
        consulta.Receta is { } receta ? TextoReceta.De(receta) : SinReceta,
        consulta.Estado == Cerrada ? consulta.Clave : null)
    {
        Estudios = consulta.EstudiosSolicitados,
    };

    /// <summary>Los diagnósticos como "código descripción (tipo)", separados por comas, o una raya si no hay.</summary>
    public static string Diagnosticos(List<DiagnosticoHistorialModel> diagnosticos) =>
        diagnosticos.Count == 0
            ? SinDiagnosticos
            : string.Join(", ", diagnosticos.Select(diagnostico =>
                $"{diagnostico.CodigoCie10} {diagnostico.Descripcion} ({Texto(diagnostico.Tipo)})"));

    private static string Texto(string valor) => Textos.GetValueOrDefault(valor, valor);
}

/// <summary>
/// Una consulta del historial lista para mostrarse; solo la cerrada tiene hoja de indicaciones (CU-20).
/// Cada estudio enlaza a su resultado (CU-15).
/// </summary>
public sealed record FilaHistorial(string Fecha, string Medico, string Diagnosticos, string Estado, string Receta, Guid? ClaveHoja)
{
    public List<EstudioSolicitadoModel> Estudios { get; init; } = [];
}
