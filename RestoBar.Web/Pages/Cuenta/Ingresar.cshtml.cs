using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Cuenta;

[AllowAnonymous, EnableRateLimiting("ingreso")]
public class IngresarModel(UsuarioRepositorio usuarios, ServicioClaves claves) : PageModel
{
    [BindProperty] public string? Login { get; set; }
    [BindProperty] public string? Clave { get; set; }
    [BindProperty(SupportsGet = true)] public string? Volver { get; set; }
    [BindProperty(SupportsGet = true)] public bool Espera { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return Redirect("/");
        // Sistema recién instalado: primero hay que crear al administrador
        if (!await usuarios.HayUsuariosAsync()) return RedirectToPage("/Cuenta/PrimerAdministrador");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Espera = false;
        Usuario? u = await usuarios.BuscarPorLoginAsync((Login ?? "").Trim());
        bool correcta = claves.EsCorrecta(u, Clave ?? "");

        if (!correcta || !u!.Activo)
        {
            // El mismo mensaje en todos los casos, para no revelar qué usuarios existen
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return Page();
        }

        await Sesion.IniciarAsync(HttpContext, u);
        if (u.DebeCambiarClave) return RedirectToPage("/Cuenta/CambiarClave");
        return Url.IsLocalUrl(Volver) ? LocalRedirect(Volver!) : Redirect("/");
    }
}
