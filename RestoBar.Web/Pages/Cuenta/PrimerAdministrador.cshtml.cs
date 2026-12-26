using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Cuenta;

/// <summary>Solo funciona mientras no exista ningún usuario, y solo desde la PC servidor.</summary>
[AllowAnonymous]
public class PrimerAdministradorModel(UsuarioRepositorio usuarios, ServicioClaves claves) : PageModel
{
    [BindProperty] public FormularioUsuario Datos { get; set; } = new();
    [BindProperty] public string? Clave { get; set; }
    [BindProperty] public string? Repetida { get; set; }

    public bool EsLaPcServidor =>
        HttpContext.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip);

    public async Task<IActionResult> OnGetAsync() =>
        await usuarios.HayUsuariosAsync() ? Redirect("/") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!EsLaPcServidor) return Page();
        if (!ModelState.IsValid) return Page();

        var u = new Usuario { Rol = Roles.Administrador, Activo = true };
        Datos.CopiarA(u);

        string? error = Clave != Repetida
            ? "Las contraseñas no coinciden."
            : claves.Validar(Clave ?? "", u.Login, u.NumeroDocumento);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            return Page();
        }

        u.ClaveHash = claves.Hash(Clave!);
        try
        {
            await usuarios.CrearAsync(u, soloSiEsElPrimero: true);
        }
        catch (UsuarioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }

        await Sesion.IniciarAsync(HttpContext, (await usuarios.BuscarPorCodigoAsync(u.Codigo))!);
        return Redirect("/");
    }
}
