using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Usuarios;

public class NuevoModel(UsuarioRepositorio usuarios, ServicioClaves claves) : PageModel
{
    [BindProperty] public FormularioUsuario Datos { get; set; } = new();

    [BindProperty, Required(ErrorMessage = "Elige un rol.")]
    [AllowedValues(Roles.Administrador, Roles.Mesero, Roles.Cliente, ErrorMessage = "Elige un rol de la lista.")]
    public string? Rol { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        string temporal = ServicioClaves.GenerarTemporal();
        var u = new Usuario
        {
            Rol = Rol!,
            Activo = true,
            ClaveHash = claves.Hash(temporal),
            DebeCambiarClave = true
        };
        Datos.CopiarA(u);
        try
        {
            await usuarios.CrearAsync(u);
        }
        catch (UsuarioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }

        TempData["ClaveTemporal"] = temporal;
        TempData["ClaveDe"] = u.Login;
        return RedirectToPage("/Usuarios/Index");
    }
}
