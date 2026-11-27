using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace RestoBar.Api
{
    public class PedidoItemDto { public string codProducto { get; set; } public int cantidad { get; set; } }
    public class PedidoDto
    {
        public string mesa { get; set; }
        public string observacion { get; set; }
        public List<PedidoItemDto> items { get; set; }
    }

    public class PedidoItemOut
    {
        public string producto { get; set; }
        public int cantidad { get; set; }
        public decimal precio { get; set; }
    }

    public class PedidoOut
    {
        public string codigo { get; set; }
        public string mesa { get; set; }
        public string estado { get; set; }
        public string observacion { get; set; }
        public decimal total { get; set; }
        public DateTime fecha { get; set; }
        public List<PedidoItemOut> items { get; set; } = new List<PedidoItemOut>();
    }

    public class PedidoException : Exception { public PedidoException(string m) : base(m) { } }

    public static class PedidoRepo
    {
        // Pedidos en preparación (sin límite de tiempo) y los demás de las últimas 24 horas.
        public static List<PedidoOut> Listar(string estado, string codUsuario)
        {
            var lista = new List<PedidoOut>();
            var mapa = new Dictionary<string, PedidoOut>();

            string sql =
                "select p.papecodped, p.capecodmes, p.capeestped, p.capeobsped, p.capetotped, p.capefeccre, " +
                "d.cpdecanpro, d.cpdepreuni, pr.capdnompro " +
                "from apedido p " +
                "left join apeddet d on d.fpdecodped = p.papecodped " +
                "left join aproduc pr on pr.papdcodpro = d.fpdecodpro " +
                "where (p.capeestped = 'EN PREPARACION' or p.capefeccre > now() - interval '24 hours') ";
            if (estado != null) sql += "and p.capeestped = @e ";
            
            sql += "order by p.capefeccre, d.ppdecoddet";

            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(sql, cn))
                {
                    if (estado != null) cmd.Parameters.AddWithValue("@e", estado);
                    
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string cod = r.GetString(0);
                            PedidoOut p;
                            if (!mapa.TryGetValue(cod, out p))
                            {
                                p = new PedidoOut
                                {
                                    codigo = cod,
                                    mesa = r.GetString(1),
                                    estado = r.GetString(2),
                                    observacion = r.GetString(3),
                                    total = r.GetDecimal(4),
                                    fecha = r.GetDateTime(5)
                                };
                                mapa[cod] = p;
                                lista.Add(p);
                            }
                            if (!r.IsDBNull(6))
                            {
                                p.items.Add(new PedidoItemOut
                                {
                                    cantidad = r.GetInt32(6),
                                    precio = r.GetDecimal(7),
                                    producto = r.IsDBNull(8) ? "" : r.GetString(8)
                                });
                            }
                        }
                    }
                }
            }
            return lista;
        }

        // Solo cambia si el pedido sigue en preparación. Devuelve filas afectadas.
        public static int CambiarEstado(string codigo, string nuevo)
        {
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "update apedido set capeestped = @n, capefecmod = now() " +
                    "where papecodped = @c and capeestped = 'EN PREPARACION'", cn))
                {
                    cmd.Parameters.AddWithValue("@n", nuevo);
                    cmd.Parameters.AddWithValue("@c", codigo);
                    return cmd.ExecuteNonQuery();
                }
            }
        }


        static readonly Regex MesaRx = new Regex("^[A-Z][0-9]{1,2}$");

        // Reserva n números del correlativo dentro de la transacción y devuelve el primero.
        // El UPDATE bloquea la fila, así que dos tablets a la vez no reciben el mismo número.
        static int Siguiente(NpgsqlConnection cn, NpgsqlTransaction tx, string tipo, int n)
        {
            using (var c = new NpgsqlCommand(
                "insert into xnumcor (cxncnumcor, pxnctipcor) select 0, @t " +
                "where not exists (select 1 from xnumcor where pxnctipcor = @t)", cn, tx))
            {
                c.Parameters.AddWithValue("@t", tipo);
                c.ExecuteNonQuery();
            }
            using (var c = new NpgsqlCommand(
                "update xnumcor set cxncnumcor = cxncnumcor + @n " +
                "where pxnctipcor = @t returning cxncnumcor", cn, tx))
            {
                c.Parameters.AddWithValue("@n", n);
                c.Parameters.AddWithValue("@t", tipo);
                int ultimo = Convert.ToInt32(c.ExecuteScalar());
                return ultimo - n + 1;
            }
        }

        public static string Crear(string mesa, string obs, List<PedidoItemDto> items, string codUsuario)
        {

            mesa = (mesa ?? "").Trim().ToUpperInvariant();
            if (!MesaRx.IsMatch(mesa)) throw new PedidoException("Mesa inválida");

            obs = (obs ?? "").Trim();
            if (obs.Length > 200) obs = obs.Substring(0, 200);

            var agrupados = (items ?? new List<PedidoItemDto>())
                .Where(i => i != null && !string.IsNullOrWhiteSpace(i.codProducto))
                .GroupBy(i => i.codProducto.Trim())
                .Select(g => new { cod = g.Key, cant = g.Sum(x => x.cantidad) })
                .ToList();

            if (agrupados.Count == 0) throw new PedidoException("Pedido vacío");
            if (agrupados.Count > 50) throw new PedidoException("Demasiados productos");
            if (agrupados.Any(a => a.cant <= 0 || a.cant > 50)) throw new PedidoException("Cantidad inválida");

            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())   // si algo falla, se hace rollback al salir
                {
                    // 1. Precios y disponibilidad desde la BD (nunca del celular)
                    var lineas = new List<Tuple<string, int, decimal>>();
                    decimal total = 0;
                    foreach (var a in agrupados)
                    {
                        using (var cmd = new NpgsqlCommand(
                            "select capdpreven, capdestpro from aproduc where papdcodpro = @c", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", a.cod);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) throw new PedidoException("Producto inexistente: " + a.cod);
                                if (!r.GetBoolean(1)) throw new PedidoException("Producto no disponible: " + a.cod);
                                decimal precio = r.GetDecimal(0);
                                lineas.Add(Tuple.Create(a.cod, a.cant, precio));
                                total += precio * a.cant;
                            }
                        }
                    }

                    // 2. Códigos
                    string codPed = "apedido-" + Siguiente(cn, tx, "apedido", 1).ToString("D12");
                    int numDet = Siguiente(cn, tx, "apeddet", lineas.Count);

                    // 3. Cabecera
                    using (var cmd = new NpgsqlCommand(
                        "insert into apedido (papecodped, capecodmes, capeestped, capeobsped, capetotped, capefeccre, capefecmod) " +
                        "values (@p, @m, 'EN PREPARACION', @o, @t, now(), now())", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@p", codPed);
                        cmd.Parameters.AddWithValue("@m", mesa);
                        cmd.Parameters.AddWithValue("@o", obs);
                        cmd.Parameters.AddWithValue("@t", total);
                        
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Detalle
                    foreach (var l in lineas)
                    {
                        string codDet = "apeddet-" + numDet.ToString("D12");
                        using (var cmd = new NpgsqlCommand(
                            "insert into apeddet (ppdecoddet, fpdecodped, fpdecodpro, cpdecanpro, cpdepreuni, cpdefeccre) " +
                            "values (@d, @p, @pr, @c, @pr2, now())", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@d", codDet);
                            cmd.Parameters.AddWithValue("@p", codPed);
                            cmd.Parameters.AddWithValue("@pr", l.Item1);   // codProducto
                            cmd.Parameters.AddWithValue("@c", l.Item2);   // cantidad
                            cmd.Parameters.AddWithValue("@pr2", l.Item3);  // precio
                            cmd.ExecuteNonQuery();
                        }
                        numDet++;
                    }

                    // 5. Descontar ingredientes según receta de cada producto pedido
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE aingred " +
                        "SET caigcaning = caigcaning - (rd.cardcaning * d.cpdecanpro) " +
                        "FROM apeddet d " +
                        "JOIN areceta r ON r.farecodpro = d.fpdecodpro " +
                        "JOIN arecdet rd ON rd.fardcodrec = r.parecodrec " +
                        "WHERE d.fpdecodped = @p " +
                        "  AND aingred.paigcoding = rd.fardcoding", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@p", codPed);
                        cmd.ExecuteNonQuery();
                    }

                    // 6. Descontar stock de productos sin receta (bebidas)
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE aproduc " +
                        "SET capdstopro = capdstopro - d.cpdecanpro " +
                        "FROM apeddet d " +
                        "WHERE d.fpdecodped = @p " +
                        "  AND aproduc.papdcodpro = d.fpdecodpro " +
                        "  AND NOT EXISTS (" +
                        "      SELECT 1 FROM areceta r WHERE r.farecodpro = d.fpdecodpro" +
                        "  )", cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@p", codPed);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return codPed;
                }
            }
        }
    }
}