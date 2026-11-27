using System;
using System.IO;
using System.Configuration;

namespace RestoBar.Api
{
    public static class Db
    {
        public static string Cadena()
        {
            return "Server=" + ConfigurationManager.AppSettings["SV"] +
                   ";Port=" + ConfigurationManager.AppSettings["PT"] +
                   ";User Id=" + ConfigurationManager.AppSettings["US"] +
                   ";Password=" + ConfigurationManager.AppSettings["PW"] +
                   ";Database=" + ConfigurationManager.AppSettings["BD"] +
                   ";Timeout=15";
        }

        public static void Log(Exception ex)
        {
            try { File.AppendAllText("ApiError.log", DateTime.Now + " | " + ex + Environment.NewLine); }
            catch { }
        }
    }
}