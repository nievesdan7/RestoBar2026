using Microsoft.AspNetCore.Razor.TagHelpers;

namespace RestoBar.Web.Comun;

/// <summary>
/// Convierte &lt;th ordenar="precio" tabla="Model.Tabla"&gt;Precio&lt;/th&gt; en un encabezado
/// que ordena al pulsarlo e indica con una flecha el orden actual.
/// </summary>
[HtmlTargetElement("th", Attributes = "ordenar,tabla")]
public class OrdenarTagHelper : TagHelper
{
    public string Ordenar { get; set; } = "";
    public Tabla Tabla { get; set; } = null!;

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var texto = await output.GetChildContentAsync();
        if (Ordenar == Tabla.Orden)
            output.Attributes.SetAttribute("aria-sort", Tabla.Desc ? "descending" : "ascending");
        output.Attributes.SetAttribute("scope", "col");

        var enlace = new Microsoft.AspNetCore.Mvc.Rendering.TagBuilder("a");
        enlace.Attributes["href"] = Tabla.EnlaceOrden(Ordenar);
        enlace.InnerHtml.AppendHtml(texto);
        output.Content.SetHtmlContent(enlace);
    }
}
