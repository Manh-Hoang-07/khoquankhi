using System;
using STM_KhaiThac_AnNinh.Core.Logging;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using System.IO;
using System.Linq;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Forms.Setup.General;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            AppLog.Init();
            STM.Shared.Security.DbSecrets.KeyFilePath = () => STM_KhaiThac_AnNinh.Core.Configuration.connectionsFile;
            STM.Shared.Security.DbSecrets.LogError = (message, ex) => AppLog.Add(LogType.Error, LogModule.App, message, ex);
            ErrorReporter.Show = message => MessageBox.Show(message, Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppLog.Add(LogType.Info, LogModule.App, "Khởi động chương trình", data: new { version = Application.ProductVersion, machine = Environment.MachineName });
            // Add the event handler for handling UI thread exceptions to the event.
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            // Set the unhandled exception mode to force all Windows Forms errors to go through our handler.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Add the event handler for handling non-UI thread exceptions to the event.
            Thread.GetDomain().UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                string keyProblem = STM.Shared.Security.MasterKey.Problem(STM_KhaiThac_AnNinh.Core.Configuration.connectionsFile);
                if (keyProblem != null)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Dừng khởi động vì master.key", data: new { error = keyProblem });
                    MessageBox.Show(keyProblem, "master.key", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ApplyLanguage();

                bool ownmutex;
                using (Mutex mutex = new Mutex(true, "STM-KhaiThac_AnNinh", out ownmutex))
                {
                    if (ownmutex)
                    {
                        // kiểm tra chương trình chạy với quyền quản trị hệ thống
                        if (SilverSea.Untilities.SystemUntils.IsAdministator())
                        {
                            // get current system setting as: dateSeparator, shortDateFormat, timeSeparator, ....
                            SystemUntils.GetCurrentSystemSettings();
                            // set standard setting
                            SystemUntils.SetStandardSystemSetting();

                            bool flag = false;

                            if (!flag)
                            {
                                CryptorEngine.SetKey("SPM - 2011");
                                // check for register
                                RegisterEx register = new RegisterEx(Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\SPMDKEx.ini", Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\SPMATEx.ini", "PM");
                                register.HideDemoButton = true;
                                register.DayDemo = 0;
                                RunType rt = register.ShowDialog();
                                if (rt != RunType.Expired)
                                {
                                    StaticPool.userCode = register.UserCode;
                                    StaticPool.activationKey = register.ActivationKey;
                                    StaticPool.productKey = register.ProductKey;
                                    StaticPool.isDemo = false;
                                    StaticPool.isMaster = register.IsServer;

                                    flag = true;
                                }
                            }
                            else
                            {
                                StaticPool.isUSBKey = true;
                            }

                            #region run app
                            if (flag)
                            {
                                bool readyToRun = true;

                                if (readyToRun)
                                {
                                    CryptorEngine.SetKey("STM - 2011 - 1");

                                    AppLog.Add(LogType.Info, LogModule.Db, "Nạp cấu hình kết nối");
                                    Configuration.LoadConnectionSettings();
                                    Configuration.LoadStartupSettings();
                                    ApplyLanguage();

                                    AppLog.Add(LogType.Info, LogModule.Db, "Kiểm tra kết nối CSDL");
                                    bool dbOk;
                                    // máy mới cài chưa có kết nối: mở thẳng form để nhập, bỏ qua thì không chạy tiếp
                                    string loiFile;
                                    var ketNoi = ConnectionStore.Load(out loiFile);
                                    bool lanDau = loiFile == null && (ketNoi == null || ketNoi.Database == null);
                                    if (lanDau)
                                    {
                                        using (var frmCauHinh = new frmCauHinhPostgreSQL())
                                            dbOk = frmCauHinh.ShowDialog() == DialogResult.OK;
                                        if (dbOk)
                                        {
                                            Configuration.LoadConnectionSettings();
                                            dbOk = Configuration.CheckDatabaseConnection();
                                        }
                                    }
                                    else
                                        dbOk = Configuration.CheckDatabaseConnection();
                                    // không kết nối được: cho cấu hình lại kết nối PostgreSQL rồi thử lại, tới khi được hoặc người dùng bỏ
                                    while (!dbOk && !lanDau)
                                    {
                                        string loi = Lang.T("Không kết nối được đến Cơ sở dữ liệu PostgreSQL [") + Configuration.databaseServerName + ", Database: " + Configuration.databaseName + "]." + Lang.T("\n\nBạn có muốn cấu hình lại kết nối không?");
                                        if (MessageBox.Show(loi, Lang.T("Thông báo"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) break;
                                        using (var frmCauHinh = new frmCauHinhPostgreSQL())
                                            if (frmCauHinh.ShowDialog() != DialogResult.OK) break;
                                        Configuration.LoadConnectionSettings();
                                        dbOk = Configuration.CheckDatabaseConnection();
                                    }

                                    if (dbOk)
                                    {
                                        Configuration.DatabaseReady = true;
                                        // mở lại sau khi đổi ngôn ngữ thì không đếm ngược nữa
                                        if (Configuration.timeDemNguoc > 0 && !Environment.GetCommandLineArgs().Contains(LanguageRestartArgument))
                                        {
                                            frmDelayStartLane frm = new frmDelayStartLane();
                                            frm.TimeDelay = Configuration.timeDemNguoc; //giay
                                            frm.ShowDialog();
                                        }
                                        StaticPool.LoadLicense();
                                        StaticPool.LoadOEMInfo();
                                        StaticPool.LoadBaoCaoConfig();
                                        // run app
                                        Application.Run(new MainForm());
                                    }
                                    else
                                    {

                                        Application.Exit();
                                    }
                                }
                                else
                                {
                                    Application.Exit();
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            MessageBox.Show(Lang.T("Bạn cần thiết lập để chạy chương trình với quyền Quản trị hệ thống (Run as Administrator)."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Application.Exit();
                        }
                    }
                    else
                    {

                        SilverSea.Untilities.Win32.ShowFirstInstance();
                    }
                }

                // mở lại sau khi đã giải phóng mutex ở trên, nếu không bản mới sẽ tưởng phần mềm đang chạy
                if (StaticPool.restartForLanguage)
                    System.Diagnostics.Process.Start(Application.ExecutablePath, LanguageRestartArgument);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Fatal, LogModule.App, "Lỗi chương trình, thoát", ex);
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        const string LanguageRestartArgument = "--language-restart";

        // Đặt cho MỌI luồng (luồng nền, Task.Run, BackgroundWorker...) chứ không chỉ luồng chính,
        // nếu không form/control tạo ở luồng khác sẽ lấy ngôn ngữ của Windows (en-US) và hiện chữ tiếng Anh.
        static void ApplyLanguage()
        {
            var uiCulture = new System.Globalization.CultureInfo(StaticPool.language);
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
            Thread.CurrentThread.CurrentUICulture = uiCulture;
            StaticPool.Information = StaticPool.language == "en-US" ? "Information" : "Thông báo";
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = (Exception)e.ExceptionObject;
                AppLog.Add(LogType.Fatal, LogModule.App, "Lỗi không được bắt, chương trình sập", ex);
            }
            finally
            {
                ////MainForm.prepareToRestartOrShutdown = true;
                ////Application.Exit();
            }
        }

        public static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi không được bắt trên luồng giao diện", e.Exception);
            }
            finally
            {
                ////MainForm.prepareToRestartOrShutdown = true;
                ////Application.Exit();
            }
        }

    }
}