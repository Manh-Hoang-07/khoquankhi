using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using STM_CanhBao.Core;
using STM_CanhBao.Forms.Main;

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
            // "STM_CanhBao.exe --migrate": chỉ nâng cấp CSDL theo version rồi thoát (phần mềm không tự nâng cấp khi khởi động)
            if (args != null && args.Any(a => string.Equals(a, "--migrate", StringComparison.OrdinalIgnoreCase)))
            {
                ChayMigrate();
                return;
            }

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
        static void ChayMigrate()
        {
            // ngôn ngữ giao diện cho mọi luồng (form tạo ở luồng nền không lấy ngôn ngữ Windows)
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);

            Application.EnableVisualStyles();
            CryptorEngine.SetKey("STM - 2011 - 1");   // để đọc được mật khẩu mã hóa trong database.config
            Configuration cfg = AppState.configs;
            cfg.LoadDatabaseConfigFile();
            string ketQua;
            if (!cfg.OpenDatabase())
                ketQua = "Không kết nối được CSDL: " + cfg.lastDbError;
            else
            {
                string loi = cfg.MigrateDatabase();
                ketQua = loi == null ? "CSDL đã ở version " + cfg.GetSchemaVersion() + "." : "Nâng cấp CSDL thất bại:" + Environment.NewLine + loi;
            }
            MessageBox.Show(ketQua, "Nâng cấp CSDL", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = (Exception)e.ExceptionObject;
                Console.WriteLine(ex);
                StaticPool.SaveToLogFile_AppUnhandle(ex.Message + "\n" + ex.StackTrace);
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
                StaticPool.SaveToLogFile_AppUnhandle(e.Exception.Message + "\n" + e.Exception.StackTrace);
            }
            finally
            {
            }
        }
    }
}
