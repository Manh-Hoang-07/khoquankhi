using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Databases;

namespace STM_CanhBao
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
            //Application.Run(new MainForm());
            bool ownmutex;
            using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
            {
                if (ownmutex)
                {
                    // get current system setting as: dateSeparator, shortDateFormat, timeSeparator, ....
                    SystemUntils.GetCurrentSystemSettings();
                    // set standard setting
                    SystemUntils.SetStandardSystemSetting();
                    // check for register
                    CryptorEngine.SetKey("STM - 2011 - 1");
                    RegisterEx register = new RegisterEx(Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\STM_KT_DC.ini", Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\STM_KT_AT.ini", "RL");
                    //register.HideDemoButton = true;
                    //register.DayDemo = 0;
                    RunType rt = register.ShowDialog();
                    if (rt != RunType.Expired)
                    {                     
                        frmDelayStartLane frm = new frmDelayStartLane();
                        frm.TimeDelay = Configuration.timeDemNguoc; //giay
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            // run app
                            Application.Run(new MainForm());
                        }
                    }
                    //else Application.Exit();
                }
                else
                {
                    frmMessage frmM = new frmMessage();
                    frmM.Message = "Chương trình STM CanhBao đang được mở hoặc đang được chạy ngầm.";
                    frmM.ShowDialog();
                    Application.Exit();
                }
            }
        }
    }
}
