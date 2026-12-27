using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Productos;

/// <summary>Consultas SQL de productos (tabla aproduc).</summary>
public class ProductoRepositorio(NpgsqlDataSource bd)
{
    // De la foto solo se pregunta si existe: traerla en cada fila haría lenta la lista
    const string Seleccion =
        """
        select p.papdcodpro, p.capdnompro, p.capddespro, p.fapdcodcat, c.cacpnomcat, p.capdconinv,
               p.capdpreven, p.capdpremin, p.capdmarpro, p.capdvolpro, p.capdunimed, p.capdcodbar,
               p.capdstopro, p.capdestpro, coalesce(length(trim(p.capdfotpro)) > 0, false),
               exists (select 1 from areceta r where r.farecodpro = p.papdcodpro), p.capdfecmod, p.capdstomin
        from aproduc p join acatpro c on c.pacpcodcat = p.fapdcodcat

        """;

    static readonly DefinicionTabla tabla = new(
        Consulta: Seleccion,
        Clave: "p.papdcodpro",
        Busqueda: ["p.capdnompro", "p.capdmarpro", "p.capdcodbar", "c.cacpnomcat"],
        Orden: new()
        {
            ["nombre"] = ["lower(p.capdnompro)"],
            ["categoria"] = ["lower(c.cacpnomcat)", "lower(p.capdnompro)"],
            ["precio"] = ["p.capdpreven"],
            ["stock"] = ["p.capdconinv", "p.capdstopro"],
            ["estado"] = ["p.capdestpro"]
        });

    public Task<Tabla<Producto>> ListarAsync(ConsultaTabla consulta) => bd.ListarAsync(consulta, tabla, Leer);

    public async Task<Producto?> BuscarAsync(string codigo)
    {
        await using var cmd = bd.CreateCommand(Seleccion + "where p.papdcodpro = @codigo");
        cmd.Parameters.AddWithValue("codigo", codigo);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    /// <param name="soloEnCarta">true: solo si el producto y su categoría están habilitados.</param>
    public async Task<string?> FotoAsync(string codigo, bool soloEnCarta)
    {
        await using var cmd = bd.CreateCommand(
            """
            select p.capdfotpro from aproduc p join acatpro c on c.pacpcodcat = p.fapdcodcat
            where p.papdcodpro = @codigo and (not @soloencarta or (p.capdestpro and c.cacpestcat))
            """);
        cmd.Parameters.AddWithValue("soloencarta", soloEnCarta);
        cmd.Parameters.AddWithValue("codigo", codigo);
        return await cmd.ExecuteScalarAsync() as string;
    }

    /// <summary>Crea el producto y devuelve su código.</summary>
    public async Task<string> CrearAsync(Producto p, string? foto)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await ComprobarAsync(cn, tx, p);

        string codigo = await Correlativo.SiguienteAsync(cn, tx, "aproduc");
        await using var cmd = new NpgsqlCommand(
            """
            insert into aproduc (papdcodpro, capdnompro, capddespro, fapdcodcat, capdconinv, capdpreven, capdpremin,
                                 capdmarpro, capdvolpro, capdunimed, capdcodbar, capdestpro, capdstopro, capdstomin, capdfotpro)
            values (@codigo, @nombre, @descripcion, @categoria, @porunidad, @precio, @minimo,
                    @marca, @volumen, @unidad, @barras, @activo, @stock, @stockminimo, @foto)
            """, cn, tx);
        AgregarDatos(cmd, p);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("stock", p.PorUnidad ? p.Stock ?? 0 : 0);
        cmd.Parameters.AddWithValue("foto", foto ?? "");
        await cmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
        return codigo;
    }

    /// <summary>Cambia los datos. El stock no se toca aquí.</summary>
    /// <param name="foto">null deja la foto que tenía; "" la quita.</param>
    public async Task ModificarAsync(Producto p, string? foto)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        await ComprobarAsync(cn, tx, p);

        // Un producto con receta descuenta ingredientes; uno por unidad descuenta su stock. No puede ser ambos.
        await Bloqueo.FilaAsync(cn, tx, "aproduc", "papdcodpro", p.Codigo);
        await using (var cmd = new NpgsqlCommand(
            "select exists (select 1 from areceta where farecodpro = @codigo)", cn, tx))
        {
            cmd.Parameters.AddWithValue("codigo", p.Codigo);
            if (await cmd.ExecuteScalarAsync() is true && p.PorUnidad)
                throw new ReglaException("Este producto tiene receta. Quita sus ingredientes antes de venderlo por unidad.");
        }

        await using (var cmd = new NpgsqlCommand(
            """
            update aproduc set capdnompro = @nombre, capddespro = @descripcion, fapdcodcat = @categoria,
                   capdconinv = @porunidad, capdpreven = @precio, capdpremin = @minimo, capdmarpro = @marca,
                   capdvolpro = @volumen, capdunimed = @unidad, capdcodbar = @barras, capdestpro = @activo,
                   capdstomin = @stockminimo,
                   capdfotpro = coalesce(@foto, capdfotpro), capdfecmod = now()
            where papdcodpro = @codigo
            """, cn, tx))
        {
            AgregarDatos(cmd, p);
            cmd.Parameters.AddWithValue("codigo", p.Codigo);
            cmd.Parameters.Add(new("foto", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = (object?)foto ?? DBNull.Value });
            await cmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
    }

    /// <summary>Devuelve false si el stock ya no era el que se veía en pantalla.</summary>
    public async Task<bool> AjustarStockAsync(string codigo, AjusteStock ajuste)
    {
        await using var cmd = bd.CreateCommand(
            """
            update aproduc set capdstopro = @contado
            where papdcodpro = @codigo and capdstopro = @mostrado and capdconinv
            """);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("contado", (int)ajuste.Contado!.Value);
        cmd.Parameters.AddWithValue("mostrado", (int)ajuste.Mostrado);
        return await cmd.ExecuteNonQueryAsync() == 1;
    }

    static async Task ComprobarAsync(NpgsqlConnection cn, NpgsqlTransaction tx, Producto p)
    {
        await NombreUnico.ComprobarAsync(cn, tx, "aproduc", "capdnompro", "papdcodpro",
            p.Nombre!.Trim(), p.Codigo, "Ya existe un producto con ese nombre.");

        if (p.PorUnidad && !string.IsNullOrWhiteSpace(p.CodigoBarras))
            await NombreUnico.ComprobarAsync(cn, tx, "aproduc", "capdcodbar", "papdcodpro",
                p.CodigoBarras.Trim(), p.Codigo, "Ese código de barras ya es de otro producto.");
    }

    static void AgregarDatos(NpgsqlCommand cmd, Producto p)
    {
        cmd.Parameters.AddWithValue("nombre", p.Nombre!.Trim());
        cmd.Parameters.AddWithValue("descripcion", (p.Descripcion ?? "").Trim());
        cmd.Parameters.AddWithValue("categoria", p.Categoria!);
        cmd.Parameters.AddWithValue("porunidad", p.PorUnidad);
        cmd.Parameters.AddWithValue("precio", p.Precio!.Value);
        cmd.Parameters.AddWithValue("minimo", p.PrecioMinimo ?? 0);
        // Un producto preparado no tiene marca, volumen ni código de barras
        cmd.Parameters.AddWithValue("marca", p.PorUnidad ? (p.Marca ?? "").Trim() : "");
        cmd.Parameters.AddWithValue("volumen", p.PorUnidad ? p.Volumen ?? 0 : 0);
        cmd.Parameters.AddWithValue("unidad", p.PorUnidad ? p.UnidadVolumen ?? "" : "");
        cmd.Parameters.AddWithValue("barras", p.PorUnidad ? (p.CodigoBarras ?? "").Trim() : "");
        cmd.Parameters.AddWithValue("stockminimo", p.PorUnidad ? p.Minimo ?? 0 : 0);
        cmd.Parameters.AddWithValue("activo", p.Activo);
    }

    static Producto Leer(NpgsqlDataReader r)
    {
        string Texto(int i) => r.IsDBNull(i) ? "" : r.GetString(i);
        return new Producto
        {
            Codigo = r.GetString(0),
            Nombre = Texto(1),
            Descripcion = Texto(2),
            Categoria = r.GetString(3),
            NombreCategoria = r.GetString(4),
            PorUnidad = r.GetBoolean(5),
            Precio = r.GetDecimal(6),
            PrecioMinimo = r.GetDecimal(7),
            Marca = Texto(8),
            Volumen = r.GetDecimal(9),
            UnidadVolumen = Texto(10),
            CodigoBarras = Texto(11),
            Stock = r.GetInt32(12),
            Activo = r.GetBoolean(13),
            TieneFoto = r.GetBoolean(14),
            TieneReceta = r.GetBoolean(15),
            Modificado = r.GetDateTime(16),
            Minimo = r.GetInt32(17)
        };
    }
}
