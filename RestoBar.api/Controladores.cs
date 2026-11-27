using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using static System.Net.Mime.MediaTypeNames;
using System.Linq;
using System.Net;

namespace RestoBar.Api
{
    public class ProductosController : ApiController
    {
        [HttpGet, Route("api/productos")]
        public IHttpActionResult Get()
        {
            // Consulta propia: no trae la foto en Base64, solo si existe
            var lista = new List<object>();
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "select papdcodpro, capdnompro, capddespro, capdpreven, fapdcodcat, " +
                    "(length(trim(capdfotpro)) > 0) " +
                    "from aproduc where capdestpro = true order by capdnompro", cn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        lista.Add(new
                        {
                            codigo = r.GetString(0),
                            nombre = r.GetString(1),
                            descripcion = r.GetString(2),
                            precio = r.GetDecimal(3),
                            categoria = r.GetString(4),
                            tieneFoto = r.GetBoolean(5)
                        });
                    }
                }
            }
            return Ok(lista);
        }

        // usings extra: System.Drawing, System.Drawing.Drawing2D, System.Drawing.Imaging

        [HttpGet, Route("api/productos/{codigo}/foto")]
        public HttpResponseMessage Foto(string codigo, int w = 0)
        {
            string b64;
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "select capdfotpro from aproduc where papdcodpro = @c", cn))
                {
                    cmd.Parameters.AddWithValue("@c", codigo);
                    b64 = cmd.ExecuteScalar() as string;
                }
            }
            if (string.IsNullOrWhiteSpace(b64))
                return Request.CreateResponse(HttpStatusCode.NotFound);

            byte[] bytes = Convert.FromBase64String(b64);
            string tipo = "image/png";

            if (w > 0)
            {
                w = Math.Min(w, 800);
                using (var ms = new MemoryStream(bytes))
                using (var img = System.Drawing.Image.FromStream(ms))
                {
                    if (img.Width > w)
                    {
                        int h = img.Height * w / img.Width;
                        using (var bmp = new Bitmap(w, h))
                        {
                            using (var g = Graphics.FromImage(bmp))
                            {
                                g.Clear(Color.White);
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.DrawImage(img, 0, 0, w, h);
                            }
                            using (var salida = new MemoryStream())
                            {
                                bmp.Save(salida, ImageFormat.Jpeg);
                                bytes = salida.ToArray();
                                tipo = "image/jpeg";
                            }
                        }
                    }
                }
            }

            var resp = new HttpResponseMessage(HttpStatusCode.OK);
            resp.Content = new ByteArrayContent(bytes);
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue(tipo);
            resp.Headers.CacheControl = new CacheControlHeaderValue { MaxAge = TimeSpan.FromHours(1) };
            return resp;
        }
    }

    public class EstadoDto { public string estado { get; set; } }

    public class PedidosController : ApiController
    {
        static readonly string[] Estados = { "EN PREPARACION", "ENTREGADO", "CANCELADO" };

        // Cliente o mesera: crea un pedido
        [HttpPost, Route("api/pedidos")]
        public IHttpActionResult Crear(PedidoDto dto)
        {
            if (dto == null) return BadRequest("Solicitud vacía");
            try
            {
                string cod = PedidoRepo.Crear(dto.mesa, dto.observacion, dto.items, "");
                return Ok(new { codigo = cod });
            }
            catch (PedidoException ex) { return BadRequest(ex.Message); }
            catch (Exception ex) { Db.Log(ex); return InternalServerError(); }
        }

        // Solo mesera: lista de pedidos (opcional ?estado=EN PREPARACION)
        [HttpGet, Route("api/pedidos")]
        public IHttpActionResult Listar(string estado = null)
        {
            Sesion s = Auth.Actual(Request);
            if (s == null) return Unauthorized();
            if (!s.EsMesera) return Content(HttpStatusCode.Forbidden, "Solo el personal puede ver todos los pedidos");
            if (estado != null && !Estados.Contains(estado)) return BadRequest("Estado inválido");
            try { return Ok(PedidoRepo.Listar(estado, null)); }
            catch (Exception ex) { Db.Log(ex); return InternalServerError(); }
        }

        // Cualquiera con sesión: sus propios pedidos
        [HttpGet, Route("api/pedidos/mios")]
        public IHttpActionResult Mios()
        {
            Sesion s = Auth.Actual(Request);
            if (s == null) return Unauthorized();
            try { return Ok(PedidoRepo.Listar(null, s.CodUsuario)); }
            catch (Exception ex) { Db.Log(ex); return InternalServerError(); }
        }

        // Solo mesera: marcar ENTREGADO o CANCELADO
        [HttpPut, Route("api/pedidos/{codigo}/estado")]
        public IHttpActionResult CambiarEstado(string codigo, EstadoDto dto)
        {
            Sesion s = Auth.Actual(Request);
            if (s == null) return Unauthorized();
            if (!s.EsMesera) return Content(HttpStatusCode.Forbidden, "Solo el personal puede cambiar el estado");
            if (dto == null || (dto.estado != "ENTREGADO" && dto.estado != "CANCELADO"))
                return BadRequest("El estado debe ser ENTREGADO o CANCELADO");
            try
            {
                int filas = PedidoRepo.CambiarEstado(codigo, dto.estado);
                if (filas == 1) return Ok(new { ok = true });
                return Content(HttpStatusCode.Conflict, "El pedido ya no está en preparación");
            }
            catch (Exception ex) { Db.Log(ex); return InternalServerError(); }
        }
    }

    public class CategoriasController : ApiController
    {
        [HttpGet, Route("api/categorias")]
        public IHttpActionResult Get()
        {
            var lista = new List<object>();
            using (var cn = new NpgsqlConnection(Db.Cadena()))
            {
                cn.Open();
                using (var cmd = new NpgsqlCommand(
                    "select pacpcodcat, cacpnomcat from acatpro " +
                    "where cacpestcat = true order by cacpnomcat", cn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        lista.Add(new { codigo = r.GetString(0), nombre = r.GetString(1) });
                }
            }
            return Ok(lista);
        }
    }
}