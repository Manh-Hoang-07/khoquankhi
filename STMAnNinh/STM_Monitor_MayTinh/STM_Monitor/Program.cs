using SilverSea.Untilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using SilverSea.Registration;
using Win32 = STM_Monitor.Core.Common.Win32;
using STM_Monitor.Forms.Main;
using STM_Monitor.Core.Common;

namespace STM_Monitor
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
            //bool ownmutex;
            //using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
            //{
            //    if (ownmutex)
            //    {       
            //        Application.Run(new MainForm());
            //    }
            //    else
            //    {
            //        //bat lai phan mem dang chay len
            //        Win32.ShowFirstInstance();
            //    }
            //}
            //Application.Run(new MainForm());
            bool ownmutex;
            using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
            {
                if (ownmutex)
                {
                    //// get current system setting as: dateSeparator, shortDateFormat, timeSeparator, ....
                    //SystemUntils.GetCurrentSystemSettings();
                    //// set standard setting
                    //SystemUntils.SetStandardSystemSetting();
                    // check for register
                    CryptorEngine.SetKey("STM - 2011 - 1");
                    RegisterEx register = new RegisterEx(Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\STM_KT_DC.ini", Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\STM_KT_AT.ini", "RL");
                    register.HideDemoButton = true;
                    register.DayDemo = 0;
                    RunType rt = register.ShowDialog();
                    if (rt != RunType.Expired)
                    {                     
                        Application.Run(new MainForm());
                    }
                    else Application.Exit();
                }
                else
                {
                    //bat lai phan mem dang chay len
                     Win32.ShowFirstInstance();
                }
            }
        }
    }
}
