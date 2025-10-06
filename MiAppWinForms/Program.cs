using System;
using System.Windows.Forms;

namespace EjemploFormulario
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // Para .NET 6+
            Application.Run(new Form1());
        }
    }
}
