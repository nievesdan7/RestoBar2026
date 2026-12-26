using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Usuarios;

public class IndexModel(UsuarioRepositorio usuarios) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Buscar { get; set; }
    public List<Usuario> Lista { get; private set; } = [];

    public async Task OnGetAsync() => Lista = await usuarios.ListarAsync(Buscar);
}
