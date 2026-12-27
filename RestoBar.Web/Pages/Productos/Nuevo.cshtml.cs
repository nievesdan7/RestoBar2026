using Microsoft.AspNetCore.Mvc;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Categorias;
using RestoBar.Web.Modulos.Productos;

namespace RestoBar.Web.Pages.Productos;

public class NuevoModel(ProductoRepositorio productos, CategoriaRepositorio categorias) : FormularioProducto(categorias)
{
    public override bool EsNuevo => true;

    public Task<IActionResult> OnGetAsync() => MostrarAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await EsValidoAsync()) return await MostrarAsync();
        string codigo;
        try
        {
            Datos.Codigo = "";
            codigo = await productos.CrearAsync(Datos, await LeerFotoAsync());
        }
        catch (ReglaException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await MostrarAsync();
        }

        if (Datos.PorUnidad)
        {
            TempData["Mensaje"] = $"{Datos.Nombre} fue creado con stock 0. Para aumentarlo, registra una compra.";
            return RedirectToPage("/Productos/Index");
        }
        TempData["Mensaje"] = $"{Datos.Nombre} fue creado. Ahora agrega los ingredientes de su receta.";
        return RedirectToPage("/Recetas/Editar", new { producto = codigo });
    }
}
