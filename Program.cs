using System;
using System.Windows.Forms;

namespace ShellyPowerManager
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length > 0)
            {
                try { Application.Run(new FormShellyPowerManager(args[0])); }
                catch { }
            }
            else
                Application.Run(new FormShellyPowerManager(null));
        }
    }
}
