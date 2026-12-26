using SilverSea.Untilities;
using System;
using STM_Monitor.Core.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using SilverSea.Registration;
using Win32 = STM_Monitor.Core.Common.Win32;
using STM_Monitor.Forms.Main;
using STM_Monitor.Core.Common;

using STM_Monitor.Core.Startup;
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
            ErrorReporter.Show = message => MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppLog.Init();
            AppLog.Add(LogType.Info, LogModule.App, "Khởi động chương trình", data: new { version = Application.ProductVersion, machine = Environment.MachineName });
            // ghi lại lỗi làm chương trình sập
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                AppLog.Add(LogType.Fatal, LogModule.App, "Lỗi không được bắt, chương trình sập", e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

                string keyProblem = STM.Shared.Security.MasterKey.Problem(STM_Monitor.Core.Stores.ConnectionStore.FilePath, STM_Monitor.Core.Stores.AppSettingsStore.FilePath, System.IO.Path.Combine(Application.StartupPath, "configFile", "dongbothoigian.config"));
                if (keyProblem != null)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Dừng khởi động vì master.key", data: new { error = keyProblem });
                    MessageBox.Show(keyProblem, "master.key", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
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
                // tự mở lại sau khi đổi cấu hình: chờ bản cũ thoát hẳn
                if (!ownmutex && Array.IndexOf(Environment.GetCommandLineArgs(), DatabaseStartup.RestartArgument) >= 0)
                {
                    try { ownmutex = mutex.WaitOne(TimeSpan.FromSeconds(30)); }
                    catch (AbandonedMutexException) { ownmutex = true; }
                }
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
                        StaticPool.LoadAbout();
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
