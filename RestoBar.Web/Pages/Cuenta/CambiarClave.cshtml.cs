using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Cuenta;

public class CambiarClaveModel(UsuarioRepositorio usuarios, ServicioClaves claves) : PageModel
{
    [BindProperty] public string? Actual { get; set; }
    [BindProperty] public string? Nueva { get; set; }
    [BindProperty] public string? Repetida { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        Usuario u = (await usuarios.BuscarPorCodigoAsync(User.Codigo()))!;
        string nueva = Nueva ?? "";

        string? error =
            !claves.EsCorrecta(u, Actual ?? "") ? "La contraseña actual no es correcta." :
            nueva != Repetida ? "Las contraseñas nuevas no coinciden." :
            nueva == Actual ? "La contraseña nueva debe ser distinta de la actual." :
            claves.Validar(nueva, u.Login, u.NumeroDocumento);

        if (error != null)
        {
            ModelState.AddModelError("", error);
            return Page();
        }

        await usuarios.CambiarClaveAsync(u.Codigo, claves.Hash(nueva), debeCambiarla: false);

        // El sello cambió: se renueva esta sesión y las de otros dispositivos se cierran
        await Sesion.IniciarAsync(HttpContext, (await usuarios.BuscarPorCodigoAsync(u.Codigo))!);
        TempData["Mensaje"] = "Tu contraseña fue cambiada.";
        return Redirect("/");
    }
}
