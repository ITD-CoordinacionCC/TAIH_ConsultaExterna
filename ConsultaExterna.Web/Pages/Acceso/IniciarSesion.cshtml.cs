using System.ComponentModel.DataAnnotations;
using ConsultaExterna.Web.Models;
using ConsultaExterna.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConsultaExterna.Web.Pages.Acceso;

public sealed class IniciarSesionModel(IAuthService auth) : PageModel
{
    [BindProperty]
    public EntradaInicioSesion Entrada { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await auth.IniciarSesionAsync(
            new CredencialesModel(Entrada.Usuario, Entrada.Contrasena), cancellationToken);
        if (!resultado.EsExito)
        {
            resultado.Errores.ForEach(error => ModelState.AddModelError(string.Empty, error));
            return Page();
        }

        var (usuario, propiedades) = SesionUsuario.Crear(resultado.Datos!);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, usuario, propiedades);
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : Paginas.Inicio);
    }

    public async Task<IActionResult> OnPostCerrarSesionAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage(Paginas.IniciarSesion);
    }
}

public sealed class EntradaInicioSesion
{
    public const int MaximoUsuario = 50;
    public const int MaximoContrasena = 72;

    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Escribe tu usuario.")]
    [MaxLength(MaximoUsuario, ErrorMessage = "El usuario admite como máximo {1} caracteres.")]
    public string Usuario { get; set; } = string.Empty;

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "Escribe tu contraseña.")]
    [MaxLength(MaximoContrasena, ErrorMessage = "La contraseña admite como máximo {1} caracteres.")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = string.Empty;
}
