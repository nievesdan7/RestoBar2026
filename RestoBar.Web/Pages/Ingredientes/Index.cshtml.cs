using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;

namespace RestoBar.Web.Pages.Ingredientes;

public class IndexModel(IngredienteRepositorio ingredientes) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Ingrediente> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await ingredientes.ListarAsync(Consulta);
}
