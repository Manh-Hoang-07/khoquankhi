using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using System.IO;
using System.Linq;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Setup;
using STM_KhaiThac_AnNinh.Forms.Main;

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
            // "--migrate": chỉ nâng cấp CSDL (module khaithac) rồi thoát; phần mềm không tự nâng cấp khi khởi động
            if (args != null && args.Any(a => string.Equals(a, "--migrate", StringComparison.OrdinalIgnoreCase)))
            {
                ChayMigrate();
                return;
            }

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

                // Apply language: đặt cho MỌI luồng (luồng nền, Task.Run, BackgroundWorker...) chứ không chỉ luồng chính,
                // nếu không form/control tạo ở luồng khác sẽ lấy ngôn ngữ của Windows (en-US) và hiện chữ tiếng Anh.
                var uiCulture = new System.Globalization.CultureInfo(StaticPool.language);
                System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
                Thread.CurrentThread.CurrentUICulture = uiCulture;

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
                                if (StaticPool.language == "en-US")
                                {
                                    StaticPool.Information = "Information";
                                }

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

                                    StaticPool.SaveToLogFile("LoadDatabaseConfigFile");
                                    Configuration.LoadDatabaseConfigFile(Configuration.databaseConfigFile);

                                    StaticPool.SaveToLogFile("CheckDatabaseConnection");
                                    bool dbOk = Configuration.CheckDatabaseConnection();
                                    // không kết nối được: cho cấu hình lại kết nối PostgreSQL rồi thử lại, tới khi được hoặc người dùng bỏ
                                    while (!dbOk)
                                    {
                                        string loi = "Không kết nối được đến Cơ sở dữ liệu PostgreSQL [" + Configuration.databaseServerName + ", Database: " + Configuration.databaseName + "]." + "\n\nBạn có muốn cấu hình lại kết nối không?";
                                        if (MessageBox.Show(loi, "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) break;
                                        using (var frmCauHinh = new frmCauHinhPostgreSQL())
                                            if (frmCauHinh.ShowDialog() != DialogResult.OK) break;
                                        dbOk = Configuration.CheckDatabaseConnection();
                                    }

                                    if (dbOk)
                                    {
                                        if (Configuration.timeDemNguoc > 0)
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
                            MessageBox.Show("Bạn cần thiết lập để chạy chương trình với quyền Quản trị hệ thống (Run as Administrator).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            Application.Exit();
                        }
                    }
                    else
                    {

                        SilverSea.Untilities.Win32.ShowFirstInstance();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        static void ChayMigrate()
        {
            Application.EnableVisualStyles();
            CryptorEngine.SetKey("STM - 2011 - 1");   // để đọc được tài khoản mã hóa trong database_AnNinh.config
            string ketQua;
            try
            {
                Configuration.LoadDatabaseConfigFile(Configuration.databaseConfigFile);
                var db = new Pg.Db(new Pg.PgOptions { Host = Configuration.databaseServerName, Database = Configuration.databaseName, Username = Configuration.databaseUserName, Password = Configuration.databasePassword });
                string loiKetNoi;
                if (!db.Ping(out loiKetNoi))
                    ketQua = "Không kết nối được CSDL: " + loiKetNoi;
                else
                {
                    var r = Pg.Migrator.Run(db, Configuration.SchemaModuleKhaiThac, Pg.Migrator.LoadEmbedded(typeof(Program).Assembly, "Migrations."));
                    ketQua = "CSDL (module '" + Configuration.SchemaModuleKhaiThac + "') đang ở version " + r.CurrentVersion + (r.Applied.Count > 0 ? ", đã áp dụng: " + string.Join(", ", r.Applied) : ", đã là mới nhất.");
                }
            }
            catch (Exception ex)
            {
                ketQua = "Nâng cấp CSDL thất bại:" + Environment.NewLine + ex.Message;
            }
            MessageBox.Show(ketQua, "Nâng cấp CSDL", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = (Exception)e.ExceptionObject;
                StaticPool.SaveToLogFile_AppUnhandle(ex.Message + "\n" + ex.StackTrace);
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
                StaticPool.SaveToLogFile_AppUnhandle(e.Exception.Message + "\n" + e.Exception.StackTrace);
            }
            finally
            {
                ////MainForm.prepareToRestartOrShutdown = true;
                ////Application.Exit();
            }
        }

    }
}