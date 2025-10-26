using System;
using System.Windows.Forms;
using RepoDb;
using Registro_Notas.Formularios;

namespace Registro_Notas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Nueva forma recomendada (quita el warning CS0618)
            GlobalConfiguration
                .Setup()
                .UseSqlServer();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmRegistrarNota());
        }
    }
}
