using System.Data;
using System.Reflection;
using Npgsql;

namespace RestoBar.Web.Comun;

/// <summary>No se pudo dejar la base al día. Su mensaje se muestra tal cual en la página de error.</summary>
public class ActualizacionException(string mensaje, Exception? causa = null) : Exception(mensaje, causa);

/// <summary>
/// Ejecuta sola los scripts de la carpeta BaseDatos que falten, en orden, y anota en xactbas cuáles
/// ya se usaron. Se revisa en la primera visita después de iniciar el servidor.
/// </summary>
/// <remarks>
/// Desde el 02, los scripts deben poder repetirse: si alguno se ejecutó a mano en pgAdmin no está
/// anotado, y aquí se ejecuta otra vez.
/// </remarks>
public class ActualizadorBaseDatos(NpgsqlDataSource bd, ILogger<ActualizadorBaseDatos> registro)
{
    const string Estructura = "01_estructura.sql";

    // Los .sql viajan dentro del programa (ver RestoBar.Web.csproj)
    static readonly Assembly programa = typeof(ActualizadorBaseDatos).Assembly;

    readonly SemaphoreSlim turno = new(1);
    volatile bool alDia;

    /// <summary>
    /// No hace nada si ya se revisó. Si falla, se intenta de nuevo en la próxima visita:
    /// por ejemplo, cuando PostgreSQL todavía no estaba encendido.
    /// </summary>
    public async Task ComprobarAsync()
    {
        if (alDia) return;
        await turno.WaitAsync();
        try
        {
            if (alDia) return;
            await ActualizarAsync();
            alDia = true;
        }
        finally
        {
            turno.Release();
        }
    }

    async Task ActualizarAsync()
    {
        await using var cn = await bd.OpenConnectionAsync();
        try
        {
            // Si hubiera dos servidores iniciando a la vez, el segundo espera a que termine el primero
            await EjecutarAsync(cn, "select pg_advisory_lock(20260104)");
            await EjecutarPendientesAsync(cn);
        }
        finally
        {
            // Hay que soltar el bloqueo a mano: Npgsql guarda la conexión abierta para reutilizarla.
            // El rollback cierra la transacción que deja a medias un script que falló.
            if (cn.State == ConnectionState.Open)
            {
                await EjecutarAsync(cn, "rollback");
                await EjecutarAsync(cn, "select pg_advisory_unlock_all()");
            }
        }
    }

    async Task EjecutarPendientesAsync(NpgsqlConnection cn)
    {
        bool vacia = !await ExisteAsync(cn, "select 1 from pg_tables where schemaname = current_schema()");
        // Esta columna solo existe en la base de la web: evita modificar por error la del programa de escritorio
        if (!vacia && !await ExisteAsync(cn,
            "select 1 from information_schema.columns where table_schema = current_schema() and table_name = 'aususis' and column_name = 'causselusu'"))
            throw new ActualizacionException(
                $"La base de datos {cn.Database} tiene tablas que no son de RestoBar Web, así que no se modificó. Revisa BaseDatos:Nombre en appsettings.json.");

        // Una base que ya tiene tablas ya pasó por el primer script, el único que no se puede repetir
        if (vacia) await EjecutarScriptAsync(cn, Estructura);

        await EjecutarAsync(cn,
            """
            create table if not exists xactbas
            (
                pxabnomarc character varying(100) not null,
                cxabfeceje timestamp without time zone not null default current_timestamp,
                constraint PK_xactbas primary key (pxabnomarc)
            );
            comment on table xactbas is 'Scripts de la carpeta BaseDatos que la página ya ejecutó';
            comment on column xactbas.pxabnomarc is 'Nombre del script';
            comment on column xactbas.cxabfeceje is 'Fecha y hora en que se ejecutó';
            """);
        await AnotarAsync(cn, Estructura);

        foreach (string script in programa.GetManifestResourceNames().Where(n => n.EndsWith(".sql")).Order(StringComparer.Ordinal))
        {
            if (await ExisteAsync(cn, "select 1 from xactbas where pxabnomarc = @valor", script)) continue;
            await EjecutarScriptAsync(cn, script);
            await AnotarAsync(cn, script);
        }
    }

    /// <summary>Cada script abre y cierra su propia transacción: se aplica completo o no cambia nada.</summary>
    async Task EjecutarScriptAsync(NpgsqlConnection cn, string script)
    {
        using var lector = new StreamReader(programa.GetManifestResourceStream(script)!);
        try
        {
            await EjecutarAsync(cn, await lector.ReadToEndAsync());
        }
        catch (PostgresException ex)
        {
            throw new ActualizacionException(
                $"Falló el script {script} y no se aplicó ninguno de sus cambios. PostgreSQL respondió: {ex.MessageText}", ex);
        }
        registro.LogInformation("Base de datos actualizada con {Script}", script);
    }

    static async Task AnotarAsync(NpgsqlConnection cn, string script)
    {
        await using var cmd = new NpgsqlCommand("insert into xactbas (pxabnomarc) values (@script) on conflict do nothing", cn);
        cmd.Parameters.AddWithValue("script", script);
        await cmd.ExecuteNonQueryAsync();
    }

    static async Task EjecutarAsync(NpgsqlConnection cn, string sql)
    {
        await using var cmd = new NpgsqlCommand(sql, cn) { CommandTimeout = 120 };
        await cmd.ExecuteNonQueryAsync();
    }

    static async Task<bool> ExisteAsync(NpgsqlConnection cn, string consulta, string? valor = null)
    {
        await using var cmd = new NpgsqlCommand($"select exists ({consulta})", cn);
        if (valor != null) cmd.Parameters.AddWithValue("valor", valor);
        return (bool)(await cmd.ExecuteScalarAsync())!;
    }
}
