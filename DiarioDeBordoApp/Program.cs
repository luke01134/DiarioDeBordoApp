using System;
using System.Windows.Forms;
using DiarioDeBordoApp.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace DiarioDeBordoApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureDI.ConfigureServices();    
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPrincipal());
        }
    }
}