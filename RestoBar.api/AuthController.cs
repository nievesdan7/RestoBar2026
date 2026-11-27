using Npgsql;
using System;
using System.Net;
using System.Web.Http;

namespace RestoBar.Api
{
    public class LoginDto { public string usuario { get; set; } public string clave { get; set; } }
    public class ClaveDto
    {
        public string ticket { get; set; }
        public string clave { get; set; }
        public string clave2 { get; set; }
    }

    class UsuarioDb
    {
        public string Cod, Login, ClaveCifrada, Nombre, TipoPersona, NumDoc;
        public bool Activo, DebeCrearClave;
        public string Rol { get { return Auth.RolDe(TipoPersona); } }
        public bool EsMesera { get { return Rol == "MESERO"; } }
    }

    public class AuthController : ApiController
    {
        // 'campo' es siempre un literal fijo del código, nunca texto del usuario
        static UsuarioDb Buscar(string campo, string valor)
        {
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "select u.pauscodusu, u.causnomlog, u.causpasswo, u.causestusu, u.causactpas, " +
                    "p.capsnomper, p.capsapepat, p.capstipper, p.capsestper, p.capsnumdoc " +
                    "from aususis u join aperson p on p.papscodper = u.fauscodper " +
                    "where " + campo + " = @v", cn))
                {
                    cmd.Parameters.AddWithValue("@v", valor);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return new UsuarioDb
                        {
                            Cod = r.GetString(0),
                            Login = r.GetString(1),
                            ClaveCifrada = r.GetString(2),
                            Activo = r.GetBoolean(3) && r.GetBoolean(8),
                            DebeCrearClave = r.GetBoolean(4),   // causactpas = true -> debe crear contraseña
                            Nombre = (r.GetString(5) + " " + r.GetString(6)).Trim(),
                            TipoPersona = r.GetString(7),
                            NumDoc = r.GetString(9)
                        };
                    }
                }
            }
        }

        static int Actualizar(string codUsuario, string claveCifrada, bool debeCrear)
        {
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "update aususis set causpasswo = @p, causactpas = @a where pauscodusu = @c", cn))
                {
                    cmd.Parameters.AddWithValue("@p", claveCifrada);
                    cmd.Parameters.AddWithValue("@a", debeCrear);
                    cmd.Parameters.AddWithValue("@c", codUsuario);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        static int MarcarCrearClave(string codUsuario)
        {
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "update aususis set causactpas = true where pauscodusu = @c", cn))
                {
                    cmd.Parameters.AddWithValue("@c", codUsuario);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        [HttpPost, Route("api/login")]
        public IHttpActionResult Login(LoginDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.usuario) || string.IsNullOrEmpty(dto.clave))
                return BadRequest("Ingrese su usuario y contraseña");
            try
            {
                UsuarioDb u = Buscar("u.causnomlog", dto.usuario.Trim());

                bool correcto = false;
                if (u != null && u.Activo)
                {
                    if (u.DebeCrearClave)
                    {
                        // Primer ingreso: la clave es el número de documento de la persona
                        correcto = !string.IsNullOrWhiteSpace(u.NumDoc) &&
                                   string.Equals(dto.clave.Trim(), u.NumDoc.Trim(),
                                                 StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        string cifrada = Auth.Encriptar(dto.clave);
                        correcto = cifrada != null && cifrada == u.ClaveCifrada;
                    }
                }
                if (!correcto)
                    return Content(HttpStatusCode.Unauthorized, "Usuario o contraseña incorrectos");

                if (u.Rol == null)
                    return Content(HttpStatusCode.Forbidden,
                                   "Su tipo de usuario no tiene acceso a la aplicación");

                if (u.DebeCrearClave)
                {
                    Sesion t = Auth.Nueva("NUEVA_CLAVE", u.Cod, u.Login, u.Nombre, u.EsMesera);
                    return Ok(new { estado = "NUEVA_CLAVE", ticket = t.Token, usuario = u.Login, nombre = u.Nombre });
                }

                Sesion s = Auth.Nueva("ACCESO", u.Cod, u.Login, u.Nombre, u.EsMesera);
                return Ok(new { estado = "OK", token = s.Token, usuario = u.Login, nombre = u.Nombre, rol = u.Rol });
            }
            catch (Exception ex)
            {
                Db.Log(ex);
                return InternalServerError();
            }
        }

        [HttpPost, Route("api/login/clave")]
        public IHttpActionResult CrearClave(ClaveDto dto)
        {
            if (dto == null) return BadRequest("Solicitud vacía");
            Sesion t = Auth.Obtener(dto.ticket, "NUEVA_CLAVE");
            if (t == null)
                return Content(HttpStatusCode.Unauthorized,
                               "El tiempo para crear la contraseña terminó. Ingrese de nuevo.");
            if (dto.clave != dto.clave2)
                return BadRequest("Las contraseñas no coinciden");
            try
            {
                UsuarioDb u = Buscar("u.pauscodusu", t.CodUsuario);
                if (u == null || !u.Activo)
                    return Content(HttpStatusCode.Unauthorized, "Usuario no disponible");

                string error = Auth.ValidarClave(dto.clave, u.NumDoc);
                if (error != null) return BadRequest(error);

                if (Actualizar(u.Cod, Auth.Encriptar(dto.clave), false) != 1)
                    return InternalServerError();

                Auth.Quitar(t.Token);
                Sesion s = Auth.Nueva("ACCESO", u.Cod, u.Login, u.Nombre, u.EsMesera);
                return Ok(new
                {
                    estado = "OK",
                    token = s.Token,
                    usuario = u.Login,
                    nombre = u.Nombre,
                    rol = u.EsMesera ? "MESERA" : "CLIENTE"
                });
            }
            catch (Exception ex)
            {
                Db.Log(ex);
                return InternalServerError();
            }
        }

        // La persona con sesión borra su contraseña: queda con su documento como
        // contraseña temporal y debe crear una nueva en el siguiente ingreso.
        [HttpPost, Route("api/cuenta/borrar-clave")]
        
        public IHttpActionResult BorrarClave()
        {
            Sesion s = Auth.Actual(Request);
            if (s == null) return Unauthorized();
            try
            {
                if (MarcarCrearClave(s.CodUsuario) != 1) return Unauthorized();
                Auth.QuitarUsuario(s.CodUsuario);
                return Ok(new { mensaje = "Contraseña eliminada. Ingrese con su número de documento." });
            }
            catch (Exception ex)
            {
                Db.Log(ex);
                return InternalServerError();
            }
        }

        [HttpPost, Route("api/logout")]
        public IHttpActionResult Logout()
        {
            var h = Request.Headers.Authorization;
            if (h != null) Auth.Quitar(h.Parameter);
            return Ok(new { ok = true });
        }
    }
}