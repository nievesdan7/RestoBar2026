using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace RestoBar.Web.Modulos.Impresion;

/// <summary>
/// Envía bytes a una impresora instalada en Windows (por ejemplo, una térmica USB) sin que su
/// controlador los modifique. Usa winspool.drv, la parte de Windows que maneja la cola de impresión.
/// </summary>
[SupportedOSPlatform("windows")]
static class ImpresoraWindows
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct Documento
    {
        public string Nombre;
        public string? Archivo;
        public string Tipo;
    }

    [DllImport("winspool.drv", EntryPoint = "OpenPrinterW", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool OpenPrinter(string nombre, out IntPtr impresora, IntPtr opciones);

    [DllImport("winspool.drv", SetLastError = true)]
    static extern bool ClosePrinter(IntPtr impresora);

    [DllImport("winspool.drv", EntryPoint = "StartDocPrinterW", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern int StartDocPrinter(IntPtr impresora, int nivel, ref Documento documento);

    [DllImport("winspool.drv", SetLastError = true)]
    static extern bool EndDocPrinter(IntPtr impresora);

    [DllImport("winspool.drv", SetLastError = true)]
    static extern bool StartPagePrinter(IntPtr impresora);

    [DllImport("winspool.drv", SetLastError = true)]
    static extern bool EndPagePrinter(IntPtr impresora);

    [DllImport("winspool.drv", SetLastError = true)]
    static extern bool WritePrinter(IntPtr impresora, byte[] datos, int cantidad, out int escritos);

    public static void Enviar(string nombre, string titulo, byte[] datos)
    {
        Comprobar(OpenPrinter(nombre, out IntPtr impresora, IntPtr.Zero));
        try
        {
            var documento = new Documento { Nombre = titulo, Tipo = "RAW" }; // RAW: tal cual, sin convertir
            Comprobar(StartDocPrinter(impresora, 1, ref documento) != 0);
            try
            {
                Comprobar(StartPagePrinter(impresora));
                Comprobar(WritePrinter(impresora, datos, datos.Length, out int escritos) && escritos == datos.Length);
                Comprobar(EndPagePrinter(impresora));
            }
            finally
            {
                EndDocPrinter(impresora);
            }
        }
        finally
        {
            ClosePrinter(impresora);
        }
    }

    static void Comprobar(bool funciono)
    {
        if (!funciono) throw new Win32Exception(Marshal.GetLastWin32Error());
    }
}
