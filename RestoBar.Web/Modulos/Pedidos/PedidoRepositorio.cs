using Npgsql;
using RestoBar.Web.Comun;
using RestoBar.Web.Modulos.Ingredientes;
using RestoBar.Web.Modulos.Recetas;

namespace RestoBar.Web.Modulos.Pedidos;

/// <summary>Consultas SQL de pedidos (tablas apedido, apeddet y aconsum).</summary>
public class PedidoRepositorio(NpgsqlDataSource bd)
{
    /// <summary>Suma de los pagos válidos de un pedido "p".</summary>
    internal const string Pagado =
        "coalesce((select sum(g.capgmonpag) from apagos g where g.fapgcodped = p.papecodped and g.capgestpag), 0)";

    /// <summary>Un pedido "p" ocupa la mesa mientras no se entregue o no se pague por completo.</summary>
    internal const string EstaAbierto =
        $"(p.capeestped <> 'CANCELADO' and (p.capeestped = 'EN PREPARACION' or p.capetotped > {Pagado}))";

    const string Seleccion =
        $"""
        select p.papecodped, p.capecodmes, m.camsnommes, p.capeestped, p.capeobsped, p.capetotped, {Pagado}, p.capefeccre,
               coalesce(e.capsnomper || ' ' || coalesce(e.capsapepat, ''), '')
        from apedido p
        join amesas m on m.pamscodmes = p.capecodmes
        left join aususis u on u.pauscodusu = p.fapecodusu
        left join aperson e on e.papscodper = u.fauscodper

        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "p.papecodped",
        Busqueda: ["ltrim(substr(p.papecodped, 9), '0')", "m.camsnommes", "e.capsnomper", "e.capsapepat", "p.capeestped"],
        Orden: new()
        {
            ["fecha"] = ["p.capefeccre"],
            ["mesa"] = ["length(p.capecodmes)", "p.capecodmes"],
            ["total"] = ["p.capetotped"],
            ["debe"] = [$"case when p.capeestped = 'CANCELADO' then 0 else p.capetotped - {Pagado} end"],
            ["estado"] = ["p.capeestped"]
        });

    public Task<Tabla<Pedido>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    // ----- Lo que se ve en pantalla ----------------------------------------

    /// <summary>Todas las mesas en uso, con lo que tienen abierto.</summary>
    public async Task<List<MesaEnSala>> SalaAsync()
    {
        await using var cmd = bd.CreateCommand(
            $"""
            select m.pamscodmes, m.camsnommes, count(p.papecodped)::int,
                   (count(*) filter (where p.capeestped = 'EN PREPARACION'))::int,
                   coalesce(sum(p.capetotped - {Pagado}), 0)
            from amesas m left join apedido p on p.capecodmes = m.pamscodmes and {EstaAbierto}
            where m.camsestmes
            group by m.pamscodmes order by length(m.pamscodmes), m.pamscodmes
            """);
        var lista = new List<MesaEnSala>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new(r.GetString(0), r.GetString(1), r.GetInt32(2), r.GetInt32(3), r.GetDecimal(4)));
        return lista;
    }

    public Task<List<Pedido>> AbiertosDeMesaAsync(string mesa) =>
        TraerAsync($"where p.capecodmes = @valor and {EstaAbierto}", mesa);

    public Task<List<Pedido>> EnPreparacionAsync() =>
        TraerAsync("where p.capeestped = @valor", EstadoPedido.EnPreparacion);

    public async Task<Pedido?> BuscarAsync(string codigo) =>
        (await TraerAsync("where p.papecodped = @valor", codigo)).FirstOrDefault();

    public Task<List<Pedido>> VariosAsync(string[] codigos) =>
        TraerAsync("where p.papecodped = any(@valor)", codigos);

    async Task<List<Pedido>> TraerAsync(string filtro, object valor)
    {
        var pedidos = new List<Pedido>();
        await using var cn = await bd.OpenConnectionAsync();
        await using (var cmd = new NpgsqlCommand(Seleccion + filtro + " order by p.capefeccre, p.papecodped", cn))
        {
            cmd.Parameters.AddWithValue("valor", valor);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) pedidos.Add(Leer(r));
        }

        await using (var cmd = new NpgsqlCommand(
            """
            select d.fpdecodped, pr.capdnompro, d.cpdecanpro, d.cpdepreuni
            from apeddet d join aproduc pr on pr.papdcodpro = d.fpdecodpro
            where d.fpdecodped = any(@codigos) order by d.ppdecoddet
            """, cn))
        {
            cmd.Parameters.AddWithValue("codigos", pedidos.Select(p => p.Codigo).ToArray());
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                pedidos.First(p => p.Codigo == r.GetString(0)).Lineas.Add(new(r.GetString(1), r.GetInt32(2), r.GetDecimal(3)));
        }
        return pedidos;
    }

    /// <summary>Productos habilitados, de categorías habilitadas, y cuántos quedan de cada uno.</summary>
    public async Task<List<ProductoEnCarta>> CartaAsync()
    {
        await using var cmd = bd.CreateCommand(
            $"""
            select p.papdcodpro, p.capdnompro, coalesce(p.capddespro, ''), c.cacpnomcat, p.capdpreven,
                   coalesce(length(trim(p.capdfotpro)) > 0, false), p.capdfecmod,
                   case when p.capdconinv then greatest(p.capdstopro, 0) else {RecetaRepositorio.Alcanza} end
            from aproduc p
            join acatpro c on c.pacpcodcat = p.fapdcodcat
            left join areceta r on r.farecodpro = p.papdcodpro
            where p.capdestpro and c.cacpestcat
            order by lower(c.cacpnomcat), lower(p.capdnompro)
            """);
        var lista = new List<ProductoEnCarta>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            lista.Add(new(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetDecimal(4),
                r.GetBoolean(5) ? $"/fotos/{r.GetString(0)}?v={r.GetDateTime(6).Ticks}" : null,
                r.IsDBNull(7) ? null : r.GetInt32(7)));
        return lista;
    }

    // ----- Crear -----------------------------------------------------------

    record Consumo(string? Ingrediente, string? Producto, decimal Cantidad);

    /// <summary>
    /// Registra el pedido y descuenta el stock en una sola transacción: o se guarda todo, o nada.
    /// </summary>
    /// <param name="envio">Clave que identifica este envío. Repetirla devuelve el pedido ya creado.</param>
    /// <param name="cantidades">Código de producto y cuántos. El precio sale de la base, nunca del celular.</param>
    /// <returns>El código del pedido, o null si este envío ya estaba registrado.</returns>
    public async Task<string?> CrearAsync(string mesa, string usuario, Guid envio, string? observacion, Dictionary<string, int> cantidades)
    {
        if (cantidades.Count == 0) throw new ReglaException("Elige al menos un producto.");
        if (cantidades.Values.Any(c => c is < 1 or > 99)) throw new ReglaException("Cada cantidad debe ser de 1 a 99.");

        observacion = (observacion ?? "").Trim();
        if (observacion.Length > 200) throw new ReglaException("La observación admite hasta 200 caracteres.");

        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();

        await using (var cmd = new NpgsqlCommand("select exists (select 1 from apedido where capeclaenv = @envio)", cn, tx))
        {
            cmd.Parameters.AddWithValue("envio", envio.ToString());
            if ((bool)(await cmd.ExecuteScalarAsync())!) return null;
        }

        await BloquearStockAsync(cn, tx);

        await using (var cmd = new NpgsqlCommand("select camsestmes from amesas where pamscodmes = @mesa for share", cn, tx))
        {
            cmd.Parameters.AddWithValue("mesa", mesa);
            if (await cmd.ExecuteScalarAsync() is not true) throw new ReglaException("Esta mesa no está en uso.");
        }

        // 1. Productos: precio y disponibilidad
        string[] codigos = [.. cantidades.Keys.Order(StringComparer.Ordinal)];
        var productos = new List<(string Codigo, string Nombre, decimal Precio, bool PorUnidad, int Stock)>();
        await using (var cmd = new NpgsqlCommand(
            """
            select p.papdcodpro, p.capdnompro, p.capdpreven, p.capdconinv, p.capdstopro
            from aproduc p join acatpro c on c.pacpcodcat = p.fapdcodcat
            where p.papdcodpro = any(@codigos) and p.capdestpro and c.cacpestcat
            order by p.papdcodpro for update of p
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigos", codigos);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                productos.Add((r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetBoolean(3), r.GetInt32(4)));
        }
        if (productos.Count != codigos.Length)
            throw new ReglaException("Uno de los productos ya no está en la carta. Revisa el pedido.");

        // 2. Qué descuenta cada producto
        var consumos = productos.ToDictionary(p => p.Codigo, _ => new List<Consumo>());
        foreach (var p in productos.Where(p => p.PorUnidad))
            consumos[p.Codigo].Add(new(null, p.Codigo, cantidades[p.Codigo]));

        await using (var cmd = new NpgsqlCommand(
            """
            select r.farecodpro, d.fardcoding, d.cardcaning
            from areceta r join arecdet d on d.fardcodrec = r.parecodrec
            join aproduc p on p.papdcodpro = r.farecodpro
            where r.farecodpro = any(@codigos) and not p.capdconinv
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigos", codigos);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                consumos[r.GetString(0)].Add(new(r.GetString(1), null, r.GetDecimal(2) * cantidades[r.GetString(0)]));
        }

        // 3. ¿Alcanza? Un ingrediente puede estar en varios productos del pedido, así que se suma
        var faltantes = productos.Where(p => p.PorUnidad && p.Stock < cantidades[p.Codigo])
            .Select(p => $"{p.Nombre} (quedan {Math.Max(0, p.Stock)})").ToList();

        var porIngrediente = consumos.Values.SelectMany(c => c).Where(c => c.Ingrediente != null)
            .GroupBy(c => c.Ingrediente!).ToDictionary(g => g.Key, g => g.Sum(c => c.Cantidad));
        await using (var cmd = new NpgsqlCommand(
            """
            select paigcoding, caignoming, caigcaning, caigunimed from aingred
            where paigcoding = any(@codigos) order by paigcoding for update
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigos", porIngrediente.Keys.ToArray());
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                decimal hay = r.GetDecimal(2), necesita = porIngrediente[r.GetString(0)];
                string unidad = Ingrediente.Abreviatura(r.GetString(3));
                if (hay < necesita)
                    faltantes.Add($"{r.GetString(1)} (hay {Formato.Cantidad(hay)} {unidad} y se necesitan {Formato.Cantidad(necesita)} {unidad})");
            }
        }
        if (faltantes.Count > 0) throw new ReglaException($"No alcanza el stock: {string.Join(", ", faltantes)}.");

        // 4. Guardar el pedido
        string codigo = await Correlativo.SiguienteAsync(cn, tx, "apedido");
        try
        {
            await using var cmd = new NpgsqlCommand(
                """
                insert into apedido (papecodped, capecodmes, fapecodusu, capeobsped, capetotped, capeclaenv)
                values (@codigo, @mesa, @usuario, @observacion, @total, @envio)
                """, cn, tx);
            cmd.Parameters.AddWithValue("codigo", codigo);
            cmd.Parameters.AddWithValue("mesa", mesa);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("observacion", observacion);
            cmd.Parameters.AddWithValue("total", productos.Sum(p => p.Precio * cantidades[p.Codigo]));
            cmd.Parameters.AddWithValue("envio", envio.ToString());
            await cmd.ExecuteNonQueryAsync();
        }
        catch (PostgresException ex) when (ex.ConstraintName == "uq_apedido_envio")
        {
            return null; // el mismo envío llegó dos veces a la vez y el otro ya lo guardó
        }

        foreach (var p in productos)
        {
            string linea = await Correlativo.SiguienteAsync(cn, tx, "apeddet");
            await using (var cmd = new NpgsqlCommand(
                """
                insert into apeddet (ppdecoddet, fpdecodped, fpdecodpro, cpdecanpro, cpdepreuni)
                values (@linea, @pedido, @producto, @cantidad, @precio)
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("linea", linea);
                cmd.Parameters.AddWithValue("pedido", codigo);
                cmd.Parameters.AddWithValue("producto", p.Codigo);
                cmd.Parameters.AddWithValue("cantidad", cantidades[p.Codigo]);
                cmd.Parameters.AddWithValue("precio", p.Precio);
                await cmd.ExecuteNonQueryAsync();
            }
            foreach (var c in consumos[p.Codigo])
            {
                await using var cmd = new NpgsqlCommand(
                    """
                    insert into aconsum (pacscodcon, facscoddet, facscoding, facscodpro, cacscancon)
                    values (@codigo, @linea, @ingrediente, @producto, @cantidad)
                    """, cn, tx);
                cmd.Parameters.AddWithValue("codigo", await Correlativo.SiguienteAsync(cn, tx, "aconsum"));
                cmd.Parameters.AddWithValue("linea", linea);
                cmd.Parameters.AddWithValue("ingrediente", (object?)c.Ingrediente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("producto", (object?)c.Producto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("cantidad", c.Cantidad);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 5. Descontar
        await MoverStockAsync(cn, tx, codigo, "-");
        await tx.CommitAsync();
        return codigo;
    }

    // ----- Entregar y cancelar ---------------------------------------------

    public async Task EntregarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(
            """
            update apedido set capeestped = 'ENTREGADO', capefecmod = now()
            where papecodped = @codigo and capeestped = 'EN PREPARACION'
            """);
        cmd.Parameters.AddWithValue("codigo", codigo);
        if (await cmd.ExecuteNonQueryAsync() == 0) throw new ReglaException(YaNoSePrepara);
    }

    /// <summary>Cancela y devuelve al stock exactamente lo que el pedido había descontado.</summary>
    public async Task CancelarAsync(string codigo)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await BloquearStockAsync(cn, tx);

        // El bloqueo de la fila impide que dos personas lo cancelen a la vez y se devuelva doble
        await Bloqueo.FilaAsync(cn, tx, "apedido", "papecodped", codigo);
        await using (var cmd = new NpgsqlCommand(
            $"select capeestped, {Pagado} from apedido p where papecodped = @codigo", cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync() || r.GetString(0) != EstadoPedido.EnPreparacion) throw new ReglaException(YaNoSePrepara);
            if (r.GetDecimal(1) > 0)
                throw new ReglaException("Este pedido ya tiene pagos. Un administrador debe anularlos antes de cancelarlo.");
        }

        // Mismo orden de bloqueo que al crear, para que dos operaciones nunca se esperen entre sí
        await using (var cmd = new NpgsqlCommand(
            """
            select 1 from aproduc where papdcodpro in (select c.facscodpro from aconsum c
                join apeddet d on d.ppdecoddet = c.facscoddet where d.fpdecodped = @codigo) order by papdcodpro for update;
            select 1 from aingred where paigcoding in (select c.facscoding from aconsum c
                join apeddet d on d.ppdecoddet = c.facscoddet where d.fpdecodped = @codigo) order by paigcoding for update;
            """, cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await cmd.ExecuteNonQueryAsync();
        }

        await MoverStockAsync(cn, tx, codigo, "+");
        await using (var cmd = new NpgsqlCommand(
            "update apedido set capeestped = 'CANCELADO', capefecmod = now() where papecodped = @codigo", cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", codigo);
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    const string YaNoSePrepara = "Ese pedido ya no está en preparación.";

    /// <summary>
    /// Avisa que se va a modificar el stock. Sin esto, vender y modificar un producto al mismo
    /// tiempo podría dejar a las dos operaciones esperándose una a la otra.
    /// </summary>
    static async Task BloquearStockAsync(NpgsqlConnection cn, NpgsqlTransaction tx)
    {
        await using var cmd = new NpgsqlCommand("lock table aproduc, aingred in row exclusive mode", cn, tx);
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>Resta ("-") o devuelve ("+") lo anotado en aconsum para ese pedido.</summary>
    static async Task MoverStockAsync(NpgsqlConnection cn, NpgsqlTransaction tx, string pedido, string signo)
    {
        await using var cmd = new NpgsqlCommand(
            $"""
            update aproduc set capdstopro = capdstopro {signo} t.cantidad
            from (select c.facscodpro, sum(c.cacscancon)::int cantidad from aconsum c
                  join apeddet d on d.ppdecoddet = c.facscoddet
                  where d.fpdecodped = @pedido and c.facscodpro is not null group by 1) t
            where papdcodpro = t.facscodpro;
            update aingred set caigcaning = caigcaning {signo} t.cantidad
            from (select c.facscoding, sum(c.cacscancon) cantidad from aconsum c
                  join apeddet d on d.ppdecoddet = c.facscoddet
                  where d.fpdecodped = @pedido and c.facscoding is not null group by 1) t
            where paigcoding = t.facscoding;
            """, cn, tx);
        cmd.Parameters.AddWithValue("pedido", pedido);
        await cmd.ExecuteNonQueryAsync();
    }

    static Pedido Leer(NpgsqlDataReader r) => new()
    {
        Codigo = r.GetString(0),
        Mesa = r.GetString(1),
        NombreMesa = r.GetString(2),
        Estado = r.GetString(3),
        Observacion = r.GetString(4),
        Total = r.GetDecimal(5),
        Pagado = r.GetDecimal(6),
        Fecha = r.GetDateTime(7),
        Usuario = r.GetString(8).Trim()
    };
}
