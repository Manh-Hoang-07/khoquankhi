using System;
using STM_CanhBao.Core.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Main;
using STM_CanhBao.Core.Common;
using STM_CanhBao.Core.Startup;

namespace STM_CanhBao
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            ErrorReporter.Show = message => MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppLog.Init();
            AppLog.Add(LogType.Info, LogModule.App, "Khởi động chương trình", data: new { version = Application.ProductVersion, machine = Environment.MachineName });
            // ngôn ngữ giao diện cho mọi luồng (form tạo ở luồng nền không lấy ngôn ngữ Windows)
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);

            Application.EnableVisualStyles();
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            // Set the unhandled exception mode to force all Windows Forms errors to go through our handler.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Add the event handler for handling non-UI thread exceptions to the event.
            Thread.GetDomain().UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            Application.SetCompatibleTextRenderingDefault(false);

                string keyProblem = STM.Shared.Security.MasterKey.Problem(STM_CanhBao.Core.Stores.ConnectionStore.FilePath);
                if (keyProblem != null)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Dừng khởi động vì master.key", data: new { error = keyProblem });
                    MessageBox.Show(keyProblem, "master.key", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            //Application.Run(new MainForm());
            bool ownmutex;
            using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
            {
                // tự mở lại sau khi đổi cấu hình: chờ bản cũ thoát hẳn
                bool restarting = Array.IndexOf(Environment.GetCommandLineArgs(), DatabaseStartup.RestartArgument) >= 0;
                if (!ownmutex && restarting)
                {
                    try { ownmutex = mutex.WaitOne(TimeSpan.FromSeconds(30)); }
                    catch (AbandonedMutexException) { ownmutex = true; }
                }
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
                        bool start = restarting;   // tự mở lại thì không đếm ngược
                        if (!start)
                        {
                            frmDelayStartLane frm = new frmDelayStartLane();
                            frm.TimeDelay = Configuration.timeDemNguoc; //giay
                            start = frm.ShowDialog() == DialogResult.OK;
                        }
                        // chưa có kết nối CSDL thì mở form nhập, chưa kết nối được thì chờ
                        if (start && DatabaseStartup.Run())
                        {
                            // run app
                            StaticPool.LoadAbout();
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
        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = (Exception)e.ExceptionObject;
                Console.WriteLine(ex);
                AppLog.Add(LogType.Fatal, LogModule.App, "Lỗi không được bắt, chương trình sập", ex);
            }
            finally
            {
            }
        }
        public static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                Console.WriteLine(e);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi không được bắt trên luồng giao diện", e.Exception);
            }
            finally
            {
            }
        }
    }
}
