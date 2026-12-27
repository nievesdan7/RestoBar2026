using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Categorias;
using RestoBar.Web.Modulos.Mermas;
using RestoBar.Web.Modulos.Productos;

namespace RestoBar.Web.Pages.Productos;

public class EditarModel(ProductoRepositorio productos, CategoriaRepositorio categorias) : FormularioProducto(categorias)
{
    [BindProperty(SupportsGet = true)] public string Codigo { get; set; } = "";
    public ArticuloConStock Stock { get; private set; } = null!;
    public bool GuardadoPorUnidad { get; private set; }
    public override bool EsNuevo => false;

    public async Task<IActionResult> OnGetAsync()
    {
        if (await CargarAsync() is not { } p) return RedirectToPage("/Productos/Index");
        Datos = p;
        return await MostrarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await CargarAsync() is null) return RedirectToPage("/Productos/Index");
        if (!await EsValidoAsync()) return await MostrarAsync();
        Datos.Codigo = Codigo;
        try
        {
            await productos.ModificarAsync(Datos, await LeerFotoAsync());
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await MostrarAsync();
        }
        TempData["Mensaje"] = $"Los cambios de {Datos.Nombre} fueron guardados.";
        return RedirectToPage("/Productos/Index");
    }

    /// <summary>Lee de la base lo que se muestra fuera del formulario: stock, foto y tipo de venta.</summary>
    async Task<Producto?> CargarAsync()
    {
        Producto? p = await productos.BuscarAsync(Codigo);
        if (p == null) return null;
        Stock = new($"P:{p.Codigo}", p.Nombre!, "UN", p.Stock);
        GuardadoPorUnidad = p.PorUnidad;
        RutaFoto = p.TieneFoto ? p.RutaFoto : null;
        return p;
    }
}
