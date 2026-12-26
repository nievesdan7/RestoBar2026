using Npgsql;
using RestoBar.Web.Comun;

namespace RestoBar.Web.Modulos.Usuarios;

/// <summary>Único lugar con las consultas SQL de usuarios. Los datos siempre viajan como parámetros.</summary>
public class UsuarioRepositorio(NpgsqlDataSource bd)
{
    const string Seleccion =
        """
        select u.pauscodusu, u.causnomlog, u.causpasswo, u.causactpas, u.causrolusu, u.causselusu,
               u.causestusu, p.capstipdoc, p.capsnumdoc, p.capsnomper, p.capsapepat, p.capsapemat, p.capstelper
        from aususis u join aperson p on p.papscodper = u.fauscodper

        """;

    public Task<Usuario?> BuscarPorLoginAsync(string login) =>
        BuscarAsync("where lower(u.causnomlog) = lower(@valor)", login);

    public Task<Usuario?> BuscarPorCodigoAsync(string codigo) =>
        BuscarAsync("where u.pauscodusu = @valor", codigo);

    async Task<Usuario?> BuscarAsync(string filtro, string valor)
    {
        await using var cmd = bd.CreateCommand(Seleccion + filtro);
        cmd.Parameters.AddWithValue("valor", valor);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Leer(r) : null;
    }

    /// <summary>Busca por nombre, usuario o documento. Con texto vacío devuelve todos.</summary>
    public async Task<List<Usuario>> ListarAsync(string? texto)
    {
        await using var cmd = bd.CreateCommand(Seleccion +
            """
            where strpos(lower(concat_ws(' ', p.capsnomper, p.capsapepat, p.capsapemat, u.causnomlog, p.capsnumdoc)),
                         lower(@texto)) > 0
            order by u.causestusu desc, p.capsnomper, p.capsapepat
            """);
        cmd.Parameters.AddWithValue("texto", (texto ?? "").Trim());

        var lista = new List<Usuario>();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) lista.Add(Leer(r));
        return lista;
    }

    public async Task<bool> HayUsuariosAsync()
    {
        await using var cmd = bd.CreateCommand("select exists (select 1 from aususis)");
        return (bool)(await cmd.ExecuteScalarAsync())!;
    }

    /// <summary>Guarda la persona y su usuario. Si falla una de las dos, no se guarda ninguna.</summary>
    /// <param name="soloSiEsElPrimero">true al crear el primer administrador: falla si ya hay usuarios.</param>
    public async Task CrearAsync(Usuario u, bool soloSiEsElPrimero = false)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        try
        {
            if (soloSiEsElPrimero)
            {
                // El bloqueo evita que dos solicitudes simultáneas creen dos "primeros" administradores
                await using var cmd = new NpgsqlCommand(
                    "lock table aususis in exclusive mode; select exists (select 1 from aususis)", cn, tx);
                if ((bool)(await cmd.ExecuteScalarAsync())!)
                    throw new UsuarioException("El administrador inicial ya fue creado.");
            }

            string codPersona = await Correlativo.SiguienteAsync(cn, tx, "aperson");
            u.Codigo = await Correlativo.SiguienteAsync(cn, tx, "aususis");

            await using (var cmd = new NpgsqlCommand(
                """
                insert into aperson (papscodper, capstipdoc, capsnumdoc, capsnomper, capsapepat, capsapemat, capstelper)
                values (@persona, @tipdoc, @numdoc, @nombres, @paterno, @materno, @telefono)
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("persona", codPersona);
                AgregarDatosPersona(cmd, u);
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var cmd = new NpgsqlCommand(
                """
                insert into aususis (pauscodusu, fauscodper, causnomlog, causpasswo, causactpas, causrolusu, causselusu, causestusu)
                values (@codigo, @persona, @login, @clave, @cambiar, @rol, @sello, @activo)
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("codigo", u.Codigo);
                cmd.Parameters.AddWithValue("persona", codPersona);
                cmd.Parameters.AddWithValue("login", u.Login);
                cmd.Parameters.AddWithValue("clave", u.ClaveHash);
                cmd.Parameters.AddWithValue("cambiar", u.DebeCambiarClave);
                cmd.Parameters.AddWithValue("rol", u.Rol);
                cmd.Parameters.AddWithValue("sello", ServicioClaves.NuevoSello());
                cmd.Parameters.AddWithValue("activo", u.Activo);
                await cmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw Traducir(ex);
        }
    }

    /// <summary>Actualiza los datos, el rol y el estado. La contraseña se cambia aparte.</summary>
    public async Task ModificarAsync(Usuario u)
    {
        await using var cn = await bd.OpenConnectionAsync();
        await using var tx = await cn.BeginTransactionAsync();
        try
        {
            await using (var cmd = new NpgsqlCommand(
                """
                update aperson set capstipdoc = @tipdoc, capsnumdoc = @numdoc, capsnomper = @nombres,
                       capsapepat = @paterno, capsapemat = @materno, capstelper = @telefono, capsfecmod = now()
                where papscodper = (select fauscodper from aususis where pauscodusu = @codigo)
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("codigo", u.Codigo);
                AgregarDatosPersona(cmd, u);
                await cmd.ExecuteNonQueryAsync();
            }

            await using (var cmd = new NpgsqlCommand(
                """
                update aususis set causnomlog = @login, causrolusu = @rol, causestusu = @activo, causfecmod = now()
                where pauscodusu = @codigo
                """, cn, tx))
            {
                cmd.Parameters.AddWithValue("codigo", u.Codigo);
                cmd.Parameters.AddWithValue("login", u.Login);
                cmd.Parameters.AddWithValue("rol", u.Rol);
                cmd.Parameters.AddWithValue("activo", u.Activo);
                await cmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw Traducir(ex);
        }
    }

    /// <summary>Cambia la contraseña y el sello, con lo que se cierran las demás sesiones del usuario.</summary>
    public async Task CambiarClaveAsync(string codigo, string claveHash, bool debeCambiarla)
    {
        await using var cmd = bd.CreateCommand(
            """
            update aususis set causpasswo = @clave, causactpas = @cambiar, causselusu = @sello, causfecmod = now()
            where pauscodusu = @codigo
            """);
        cmd.Parameters.AddWithValue("codigo", codigo);
        cmd.Parameters.AddWithValue("clave", claveHash);
        cmd.Parameters.AddWithValue("cambiar", debeCambiarla);
        cmd.Parameters.AddWithValue("sello", ServicioClaves.NuevoSello());
        await cmd.ExecuteNonQueryAsync();
    }

    static void AgregarDatosPersona(NpgsqlCommand cmd, Usuario u)
    {
        cmd.Parameters.AddWithValue("tipdoc", u.TipoDocumento);
        cmd.Parameters.AddWithValue("numdoc", u.NumeroDocumento);
        cmd.Parameters.AddWithValue("nombres", u.Nombres);
        cmd.Parameters.AddWithValue("paterno", u.ApellidoPaterno);
        cmd.Parameters.AddWithValue("materno", u.ApellidoMaterno);
        cmd.Parameters.AddWithValue("telefono", u.Telefono);
    }

    static UsuarioException Traducir(PostgresException ex) => new(
        ex.ConstraintName == "uq_aususis_login"
            ? "Ya existe alguien con ese nombre de usuario."
            : "Ya existe una persona con ese número de documento.");

    static Usuario Leer(NpgsqlDataReader r)
    {
        string Texto(int i) => r.IsDBNull(i) ? "" : r.GetString(i);
        return new Usuario
        {
            Codigo = r.GetString(0),
            Login = r.GetString(1),
            ClaveHash = r.GetString(2),
            DebeCambiarClave = r.GetBoolean(3),
            Rol = r.GetString(4),
            Sello = r.GetString(5),
            Activo = r.GetBoolean(6),
            TipoDocumento = Texto(7),
            NumeroDocumento = Texto(8),
            Nombres = Texto(9),
            ApellidoPaterno = Texto(10),
            ApellidoMaterno = Texto(11),
            Telefono = Texto(12)
        };
    }
}
