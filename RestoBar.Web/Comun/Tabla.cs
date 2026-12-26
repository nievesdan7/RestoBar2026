using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace RestoBar.Web.Comun;

/// <summary>Lo que la persona pidió en una tabla. Llega en la dirección: ?buscar=cola&amp;orden=precio&amp;desc=true&amp;pagina=2</summary>
public class ConsultaTabla
{
    public string? Buscar { get; set; }
    public string? Orden { get; set; }
    public bool Desc { get; set; }
    public int Pagina { get; set; } = 1;
}

/// <summary>Cómo se consulta una tabla. Todo este texto lo escribe el programador, nunca la persona.</summary>
/// <param name="Consulta">select ... from ..., sin where ni order by.</param>
/// <param name="Clave">Clave primaria: desempata el orden para que ninguna fila se repita entre páginas.</param>
/// <param name="Busqueda">Columnas donde se busca el texto.</param>
/// <param name="Orden">Nombre que viaja en la dirección y sus columnas. El primero es el orden inicial.</param>
/// <param name="Filtro">Condición fija, opcional.</param>
public record DefinicionTabla(
    string Consulta, string Clave, string[] Busqueda, Dictionary<string, string[]> Orden, string Filtro = "true");

/// <summary>Estado de una tabla ya consultada. Lo usan los encabezados, el buscador y las páginas.</summary>
public abstract class Tabla
{
    public const int FilasPorPagina = 15;

    public string Buscar { get; init; } = "";
    public string Orden { get; init; } = "";
    public bool Desc { get; init; }
    public int Pagina { get; init; }
    public int Total { get; init; }

    public int Paginas => Math.Max(1, (Total + FilasPorPagina - 1) / FilasPorPagina);

    public string EnlacePagina(int pagina) => Enlace(Orden, Desc, pagina);

    /// <summary>Al pulsar la columna que ya ordena, se invierte el sentido.</summary>
    public string EnlaceOrden(string columna) => Enlace(columna, columna == Orden && !Desc, 1);

    string Enlace(string orden, bool desc, int pagina) => QueryHelpers.AddQueryString("", new Dictionary<string, string?>
    {
        ["buscar"] = Buscar == "" ? null : Buscar,
        ["orden"] = orden,
        ["desc"] = desc ? "true" : null,
        ["pagina"] = pagina > 1 ? pagina.ToString() : null
    });
}

public class Tabla<T> : Tabla
{
    public List<T> Filas { get; } = [];
}

public static class ConsultasDeTabla
{
    /// <summary>Busca, ordena y trae solo las filas de una página.</summary>
    public static async Task<Tabla<T>> ListarAsync<T>(
        this NpgsqlDataSource bd, ConsultaTabla pedido, DefinicionTabla def, Func<NpgsqlDataReader, T> leer)
    {
        string buscar = (pedido.Buscar ?? "").Trim();

        // El orden pedido solo sirve para elegir una de las opciones ya escritas en el código.
        // Si no existe, se usa la primera: así nadie puede meter SQL por la dirección.
        string orden = pedido.Orden != null && def.Orden.ContainsKey(pedido.Orden) ? pedido.Orden : def.Orden.Keys.First();
        string sentido = pedido.Desc ? "desc" : "asc";
        string columnas = string.Join(", ", def.Orden[orden].Select(c => $"{c} {sentido}"));

        string filas = $"""
            {def.Consulta}
            where ({def.Filtro})
              and strpos({SinTildes($"concat_ws(' ', {string.Join(", ", def.Busqueda)})")}, {SinTildes("@buscar")}) > 0
            """;

        await using var cn = await bd.OpenConnectionAsync();

        int total;
        await using (var cmd = new NpgsqlCommand($"select count(*)::int from ({filas}) t", cn))
        {
            cmd.Parameters.AddWithValue("buscar", buscar);
            total = (int)(await cmd.ExecuteScalarAsync())!;
        }

        int ultima = Math.Max(1, (total + Tabla.FilasPorPagina - 1) / Tabla.FilasPorPagina);
        var tabla = new Tabla<T>
        {
            Buscar = buscar,
            Orden = orden,
            Desc = pedido.Desc,
            Pagina = Math.Clamp(pedido.Pagina, 1, ultima),
            Total = total
        };

        await using (var cmd = new NpgsqlCommand($"{filas} order by {columnas}, {def.Clave} limit @cuantas offset @desde", cn))
        {
            cmd.Parameters.AddWithValue("buscar", buscar);
            cmd.Parameters.AddWithValue("cuantas", Tabla.FilasPorPagina);
            cmd.Parameters.AddWithValue("desde", (tabla.Pagina - 1) * Tabla.FilasPorPagina);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) tabla.Filas.Add(leer(r));
        }
        return tabla;
    }

    /// <summary>"Limón" se encuentra también escribiendo "limon".</summary>
    static string SinTildes(string sql) => $"translate(lower({sql}), 'áéíóúüñÁÉÍÓÚÜÑ', 'aeiouunaeiouun')";
}
