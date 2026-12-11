using System.Security.Claims;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages;

public sealed class IndexModel : PageModel
{
    private static readonly Dictionary<string, string> NombresRol = new()
    {
        [RolesApi.JefeServicio] = "Jefe de servicio",
        [RolesApi.Recepcion] = "Recepción",
        [RolesApi.Medico] = "Médico",
    };

    public string Nombre { get; private set; } = string.Empty;

    public string Rol { get; private set; } = string.Empty;

    public void OnGet()
    {
        Nombre = User.Identity!.Name!;
        var rol = User.FindFirstValue(ClaimTypes.Role)!;
        Rol = NombresRol.GetValueOrDefault(rol, rol);
    }
}
