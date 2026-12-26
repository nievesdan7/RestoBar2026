using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Categorias;
using RestoBar.Web.Modulos.Productos;

namespace RestoBar.Web.Pages.Productos;

/// <summary>Lo que comparten las páginas Nuevo y Editar.</summary>
public abstract class FormularioProducto(CategoriaRepositorio categorias) : PageModel
{
    [BindProperty] public Producto Datos { get; set; } = new();
    [BindProperty] public IFormFile? ArchivoFoto { get; set; }
    [BindProperty] public bool QuitarFoto { get; set; }

    public List<Categoria> Categorias { get; private set; } = [];

    /// <summary>Foto que ya tiene el producto, si tiene.</summary>
    public string? RutaFoto { get; protected set; }
    public abstract bool EsNuevo { get; }

    protected async Task<IActionResult> MostrarAsync()
    {
        Categorias = await categorias.ElegiblesAsync(Datos.Categoria);
        return Page();
    }

    /// <summary>Valida que la categoría exista. Las demás reglas están en la clase Producto.</summary>
    protected async Task<bool> EsValidoAsync()
    {
        if (Datos.Categoria != null && await categorias.BuscarAsync(Datos.Categoria) == null)
            ModelState.AddModelError("Datos.Categoria", "Elige una categoría de la lista.");
        return ModelState.IsValid;
    }

    /// <summary>null: no cambiar la foto. "": quitarla.</summary>
    protected async Task<string?> LeerFotoAsync() =>
        ArchivoFoto is { Length: > 0 } ? await Foto.LeerAsync(ArchivoFoto) : QuitarFoto ? "" : null;
}
