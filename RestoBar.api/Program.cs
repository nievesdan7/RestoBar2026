using Microsoft.Owin.Hosting;
using Owin;
using System;
using System.Web.Http;

namespace RestoBar.Api
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            var config = new HttpConfiguration();
            config.MapHttpAttributeRoutes();
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            app.UseWebApi(config);
        }
    }

    class Program
    {
        static void Main()
        {
            using (WebApp.Start<Startup>("http://+:5000/"))
            {
                Console.WriteLine("API escuchando en el puerto 5000. Enter para salir.");
                Console.ReadLine();
            }
        }
    }
}