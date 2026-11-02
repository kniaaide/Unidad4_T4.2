using System;
using System.Windows.Forms;

namespace Unidad4.ABB
{
    /// <summary>Punto de entrada de la aplicación de la Tarea 4.2 (Árbol Binario de Búsqueda).</summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
