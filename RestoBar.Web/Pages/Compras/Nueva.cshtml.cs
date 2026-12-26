using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Compras;
using RestoBar.Web.Modulos.Proveedores;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Compras;

public class NuevaModel(CompraRepositorio compras, ProveedorRepositorio proveedores) : PageModel
{
    [BindProperty] public FormularioCompra Datos { get; set; } = new();
    public List<Proveedor> Proveedores { get; private set; } = [];
    public List<Articulo> Articulos { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        Datos.Envio = Guid.NewGuid();
        Datos.Fecha = DateOnly.FromDateTime(DateTime.Now);
        return await MostrarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return await MostrarAsync();
        try
        {
            string? codigo = await compras.CrearAsync(Datos, User.Codigo());
            TempData["Mensaje"] = "La compra fue registrada y el stock aumentó.";
            return codigo == null ? RedirectToPage("/Compras/Index") : RedirectToPage("/Compras/Ver", new { codigo });
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await MostrarAsync();
        }
    }

    async Task<IActionResult> MostrarAsync()
    {
        if (Datos.Lineas.Count == 0) Datos.Lineas.Add(new());
        Proveedores = await proveedores.HabilitadosAsync();
        Articulos = await compras.ArticulosAsync();
        return Page();
    }
}
