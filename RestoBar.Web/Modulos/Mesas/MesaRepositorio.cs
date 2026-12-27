using System.Security.Cryptography;
using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Pedidos;

namespace RestoBar.Web.Modulos.Mesas;

/// <summary>Consultas SQL de mesas (tabla amesas).</summary>
public class MesaRepositorio(NpgsqlDataSource bd)
{
    const string Seleccion = "select m.pamscodmes, m.camsnommes, m.camscapmes, m.camsestmes, m.camstipmes from amesas m";

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "m.pamscodmes",
        Busqueda: ["m.camsnommes"],
        Orden: new()
        {
            // Por largo y después por texto: así M10 va después de M9 y no de M1
            ["mesa"] = ["length(m.pamscodmes)", "m.pamscodmes"],
            ["capacidad"] = ["m.camscapmes"],
            ["estado"] = ["m.camsestmes"]
        });

    public Task<Tabla<Mesa>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Mesa?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + " where m.pamscodmes = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    // ----- Código QR -------------------------------------------------------

    /// <summary>La mesa en uso que tiene esa clave en su QR.</summary>
    public async Task<Mesa?> BuscarPorClaveAsync(string clave)
    {
        await using var cmd = bd.CreateCommand(Seleccion + " where m.camsclaqr = @clave and m.camsestmes");
        cmd.Parameters.AddWithValue("clave", clave);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    /// <summary>Las mesas en uso con la clave de su QR. A la que no tiene se le genera.</summary>
    public async Task<List<(string Codigo, string Nombre, string Clave)>> ClavesAsync()
    {
        await CambiarClavesAsync("m.camsestmes and m.camsclaqr is null");
        await using var cmd = bd.CreateCommand(
            "select pamscodmes, camsnommes, camsclaqr from amesas where camsestmes order by length(pamscodmes), pamscodmes");
        var lista = new List<(string, string, string)>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add((r.GetString(0), r.GetString(1), r.GetString(2)));
        return lista;
    }

    /// <summary>Cambia la clave de una mesa o, si no se indica, de todas. Los QR impresos dejan de servir.</summary>
    public Task RenovarClavesAsync(string? mesa) => CambiarClavesAsync("@mesa = '' or m.pamscodmes = @mesa", mesa);

    /// <param name="cuales">Condición sobre "m", escrita en el código.</param>
    async Task CambiarClavesAsync(string cuales, string? mesa = null)
    {
        var codigos = new List<string>();
        await using (var cmd = bd.CreateCommand($"select m.pamscodmes from amesas m where {cuales}"))
        {
            cmd.Parameters.AddWithValue("mesa", mesa ?? "");
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) codigos.Add(r.GetString(0));
        }
        if (codigos.Count == 0) return;

        // La condición se repite: si dos personas abren la página a la vez, no se pisan las claves
        await using var cambio = bd.CreateCommand(
            $"""
            update amesas m set camsclaqr = n.clave from unnest(@codigos, @claves) as n(codigo, clave)
            where m.pamscodmes = n.codigo and ({cuales})
            """);
        cambio.Parameters.AddWithValue("mesa", mesa ?? "");
        cambio.Parameters.AddWithValue("codigos", codigos.ToArray());
        // 20 letras y números al azar: imposible de adivinar probando
        cambio.Parameters.AddWithValue("claves", codigos.Select(_ => RandomNumberGenerator.GetString("abcdefghijkmnpqrstuvwxyz23456789", 20)).ToArray());
        await cambio.ExecuteNonQueryAsync();
    }

    /// <summary>Nombre para la siguiente mesa: si la última es la 14, propone "Mesa 15".</summary>
    public async Task<string> SiguienteNombreAsync()
    {
        await using var cmd = bd.CreateCommand(SiguienteNumero);
        return $"Mesa {await cmd.ExecuteScalarAsync()}";
    }

    const string SiguienteNumero =
        "select coalesce(max(substr(pamscodmes, 2)::int), 0) + 1 from amesas where pamscodmes ~ '^M[0-9]{1,6}$'";

    /// <summary>Crea la mesa si no tiene código; si lo tiene, la modifica.</summary>
    public async Task GuardarAsync(Mesa m)
    {
        string nombre = m.Nombre!.Trim();
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        // Bloquea la tabla hasta terminar, así que tampoco se repite el número de mesa
        await NombreUnico.ComprobarAsync(cn, tx, "amesas", "camsnommes", "pamscodmes",
            nombre, m.Codigo, "Ya existe una mesa con ese nombre.");

        bool nueva = m.Codigo == "";
        string codigo = m.Codigo;
        bool barra = codigo == TipoMesa.Barra;
        var tipo = TipoMesa.Todos.FirstOrDefault(t => t.Valor == m.Tipo);
        if (tipo.Valor == null && !barra) throw new ReglaException("Elige el tipo de mesa.");
        if (nueva)
        {
            await using var cmd = new NpgsqlCommand(SiguienteNumero, cn, tx);
            codigo = $"M{await cmd.ExecuteScalarAsync()}";
        }
        else if (!m.Activa)
        {
            await Bloqueo.FilaAsync(cn, tx, "amesas", "pamscodmes", codigo);
            await using var cmd = new NpgsqlCommand(
                $"select exists (select 1 from apedido p where p.capecodmes = @codigo and {PedidoRepositorio.EstaAbierto})", cn, tx);
            cmd.Parameters.AddWithValue("codigo", codigo);
            if (await cmd.ExecuteScalarAsync() is true)
                throw new ReglaException("Esta mesa tiene la cuenta abierta. Ciérrala antes de inhabilitarla.");
        }

        await using (var cmd = new NpgsqlCommand(nueva
            ? "insert into amesas (pamscodmes, camsnommes, camscapmes, camsestmes, camstipmes) values (@codigo, @nombre, @capacidad, @activa, @tipo)"
            : "update amesas set camsnommes = @nombre, camscapmes = coalesce(@capacidad, camscapmes), camsestmes = @activa, camstipmes = @tipo where pamscodmes = @codigo",
            cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            cmd.Parameters.AddWithValue("nombre", nombre);
            cmd.Parameters.AddWithValue("capacidad", NpgsqlTypes.NpgsqlDbType.Integer, barra ? DBNull.Value : tipo.Personas);
            cmd.Parameters.AddWithValue("activa", m.Activa);
            cmd.Parameters.AddWithValue("tipo", barra ? TipoMesa.Barra : tipo.Valor!);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    static Mesa Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Nombre = r.GetString(1),
        Capacidad = r.GetInt32(2),
        Activa = r.GetBoolean(3),
        Tipo = r.GetString(4)
    };
}
