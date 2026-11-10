using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace DatabaseConfig
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool ownmutex;
            using (Mutex mutex = new Mutex(true, "FaceRS_DatabaseConfig", out ownmutex))
            {
                if (ownmutex)
                {
                    Application.Run(new MainFrom_DatabaseConfig());
                }
            }
        }
    }
}
