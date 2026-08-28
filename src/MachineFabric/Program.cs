using System;
using System.Windows.Forms;

namespace MachineFabric
{
    static class Program
    {
        // Autor: Cesar Bedoya
        // Punto de entrada de la aplicación. Inicializa la configuración de Windows
        // Forms y arranca el formulario principal (MainForm) que contiene la UI.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Forms.MainForm());
        }
    }
}
