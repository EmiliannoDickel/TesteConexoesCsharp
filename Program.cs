using Syncfusion.Licensing;
using System;
using System.IO;
using System.Windows.Forms;

namespace Estudos_Consultas
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                string licenseKey = File.ReadAllText("syncfusion-license.txt");
                SyncfusionLicenseProvider.RegisterLicense(licenseKey.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível encontrar a chave de licença (syncfusion-license.txt).\n" + ex.Message);
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
