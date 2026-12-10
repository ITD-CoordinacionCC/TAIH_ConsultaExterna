using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages;

public sealed class IndexModel : PageModel
{
    public string Nombre { get; private set; } = string.Empty;

    public string Rol { get; private set; } = string.Empty;

    public void OnGet()
    {
        Nombre = User.Identity!.Name!;
        Rol = User.FindFirstValue(ClaimTypes.Role)!;
    }
}
