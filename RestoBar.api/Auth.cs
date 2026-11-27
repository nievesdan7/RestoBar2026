

using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using Npgsql;

namespace RestoBar.Api
{
    public class Sesion
    {        
        public string Token { get; set; }
        public string Proposito { get; set; }   // "ACCESO" o "NUEVA_CLAVE"
        public string CodUsuario { get; set; }
        public string Login { get; set; }
        public string Nombre { get; set; }
        public bool EsMesera { get; set; }
        public DateTime Expira { get; set; }
        public DateTime Verificada { get; set; }
    }

    public static class Auth
    {
        // Valor de aperson.capstipper que identifica a una mesera. Ajustar según tu BD.
        // Devuelve "MESERO", "CLIENTE", o null si ese tipo de persona no usa la app.
        public static string RolDe(string tipoPersona)
        {
            string t = (tipoPersona ?? "").Trim().ToUpperInvariant();
            if (t == "MESERO") return "MESERO";
            if (t == "CLIENTE") return "CLIENTE";
            return null;
        }

        static readonly TimeSpan DuracionAcceso = TimeSpan.FromHours(8);
        static readonly TimeSpan DuracionTicket = TimeSpan.FromMinutes(10);
        static readonly ConcurrentDictionary<string, Sesion> sesiones =
            new ConcurrentDictionary<string, Sesion>();

        // Mismo algoritmo que CLConexionPGSQL.Encriptar del escritorio (Base64),
        // para que usuarios y contraseñas sirvan en ambas aplicaciones.
        // Devuelve null si hay caracteres fuera del rango 0-255.
        public static string Encriptar(string clave)
        {
            try
            {
                byte[] bytes = new byte[clave.Length];
                for (int i = 0; i < clave.Length; i++)
                    bytes[i] = Convert.ToByte(clave[i]);
                return Convert.ToBase64String(bytes);
            }
            catch (OverflowException)
            {
                return null;
            }
        }

        public static string ValidarClave(string clave, string numDoc)
        {
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 6)
                return "La contraseña debe tener al menos 6 caracteres";
            if (clave.Length > 50)
                return "La contraseña es demasiado larga";
            if (Encriptar(clave) == null)
                return "La contraseña contiene caracteres no permitidos";
            if (clave.Trim() == (numDoc ?? "").Trim())
                return "La contraseña no puede ser igual a su número de documento";
            return null;
        }

        public static Sesion Nueva(string proposito, string codUsuario, string login,
                                   string nombre, bool esMesera)
        {
            Limpiar();
            byte[] b = new byte[32];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(b);

            var s = new Sesion
            {
                Token = Convert.ToBase64String(b).Replace('+', '-').Replace('/', '_').TrimEnd('='),
                Proposito = proposito,
                CodUsuario = codUsuario,
                Login = login,
                Nombre = nombre,
                EsMesera = esMesera,
                Expira = DateTime.UtcNow + (proposito == "ACCESO" ? DuracionAcceso : DuracionTicket),
                Verificada = DateTime.UtcNow
            };
            sesiones[s.Token] = s;
            return s;
        }

        static void Limpiar()
        {
            DateTime ahora = DateTime.UtcNow;
            foreach (string k in sesiones.Where(x => x.Value.Expira < ahora).Select(x => x.Key).ToList())
            {
                Sesion o;
                sesiones.TryRemove(k, out o);
            }
        }

        public static Sesion Obtener(string token, string proposito)
        {
            if (string.IsNullOrEmpty(token)) return null;
            Sesion s;
            if (!sesiones.TryGetValue(token, out s)) return null;
            if (s.Proposito != proposito || s.Expira < DateTime.UtcNow)
            {
                Sesion o;
                sesiones.TryRemove(token, out o);
                return null;
            }
            if (proposito == "ACCESO") s.Expira = DateTime.UtcNow + DuracionAcceso;
            return s;
        }

        // Sesión de la petición actual (encabezado Authorization: Bearer ...)
        public static Sesion Actual(HttpRequestMessage req)
        {
            var h = req.Headers.Authorization;
            if (h == null || !string.Equals(h.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase))
                return null;

            Sesion s = Obtener(h.Parameter, "ACCESO");
            if (s == null) return null;

            if (DateTime.UtcNow - s.Verificada > TimeSpan.FromMinutes(2))
            {
                if (!SigueActivo(s.CodUsuario))
                {
                    Quitar(s.Token);
                    return null;
                }
                s.Verificada = DateTime.UtcNow;
            }
            return s;
        }

        static bool SigueActivo(string codUsuario)
        {
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "select (u.causestusu and p.capsestper) from aususis u " +
                    "join aperson p on p.papscodper = u.fauscodper where u.pauscodusu = @c", cn))
                {
                    cmd.Parameters.AddWithValue("@c", codUsuario);
                    object r = cmd.ExecuteScalar();
                    return r != null && r != DBNull.Value && (bool)r;
                }
            }
        }

        public static void Quitar(string token)
        {
            if (string.IsNullOrEmpty(token)) return;
            Sesion o;
            sesiones.TryRemove(token, out o);
        }

        public static void QuitarUsuario(string codUsuario)
        {
            foreach (string k in sesiones.Where(x => x.Value.CodUsuario == codUsuario)
                                         .Select(x => x.Key).ToList())
                Quitar(k);
        }
    }
}