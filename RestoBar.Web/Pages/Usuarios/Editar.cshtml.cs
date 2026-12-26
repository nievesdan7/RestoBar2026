using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Usuarios;

public class EditarModel(UsuarioRepositorio usuarios, ServicioClaves claves) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    [BindProperty] public FormularioUsuario Datos { get; set; } = new();

    [BindProperty]
    [AllowedValues(null, Roles.Administrador, Roles.Mesero, Roles.Cliente, ErrorMessage = "Elige un rol de la lista.")]
    public string? Rol { get; set; }

    [BindProperty] public bool Activo { get; set; }

    public bool EsMiCuenta => Codigo == User.Codigo();

    public async Task<IActionResult> OnGetAsync()
    {
        Usuario? u = await usuarios.BuscarPorCodigoAsync(Codigo);
        if (u == null) return RedirectToPage("/Usuarios/Index");
        Datos = FormularioUsuario.Desde(u);
        Rol = u.Rol;
        Activo = u.Activo;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Usuario? u = await usuarios.BuscarPorCodigoAsync(Codigo);
        if (u == null) return RedirectToPage("/Usuarios/Index");

        Datos.CopiarA(u);
        if (!EsMiCuenta)
        {
            u.Rol = Rol ?? u.Rol;
            u.Activo = Activo;
        }
        try
        {
            await usuarios.ModificarAsync(u);
        }
        catch (UsuarioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        TempData["Mensaje"] = $"Los cambios de {u.NombreCompleto} fueron guardados.";
        return RedirectToPage("/Usuarios/Index");
    }

    public async Task<IActionResult> OnPostRestablecerAsync()
    {
        Usuario? u = await usuarios.BuscarPorCodigoAsync(Codigo);
        if (u == null || EsMiCuenta) return RedirectToPage("/Usuarios/Index");

        string temporal = ServicioClaves.GenerarTemporal();
        await usuarios.CambiarClaveAsync(u.Codigo, claves.Hash(temporal), debeCambiarla: true);
        TempData["ClaveTemporal"] = temporal;
        TempData["ClaveDe"] = u.Login;
        return RedirectToPage("/Usuarios/Index");
    }
}
