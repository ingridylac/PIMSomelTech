using System;
using System.Windows.Forms;
using SomelTechDesktop.Services;

namespace SomelTechDesktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ajuste a connectionString conforme seu ambiente SQL Server
            string connectionString = "Server=INGRIDY;Database=DBSomelTech;Trusted_Connection=True;TrustServerCertificate=True;";

            var db = new DbService(connectionString);

            Application.Run(new SomelTechDesktop.Views.LoginForm(db));
        }
    }
}
