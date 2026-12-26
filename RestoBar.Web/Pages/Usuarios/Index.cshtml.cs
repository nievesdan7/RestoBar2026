using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Usuarios;

namespace RestoBar.Web.Pages.Usuarios;

public class IndexModel(UsuarioRepositorio usuarios) : PageModel
{
    [BindProperty(SupportsGet = true)] public ConsultaTabla Consulta { get; set; } = new();
    public Tabla<Usuario> Tabla { get; private set; } = null!;

    public async Task OnGetAsync() => Tabla = await usuarios.ListarAsync(Consulta);
}
