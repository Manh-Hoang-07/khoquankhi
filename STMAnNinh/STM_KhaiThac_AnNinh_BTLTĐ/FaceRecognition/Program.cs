using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Untilities;
using System.IO;
using System.Linq;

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
            //AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Apply language
                Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);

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
                                    //bool isDemo = true;
                                    //if (rt == RunType.Demo)
                                    //    isDemo = true;
                                    //else
                                    //    isDemo = false;
                                    StaticPool.userCode = register.UserCode;
                                    StaticPool.activationKey = register.ActivationKey;
                                    StaticPool.productKey = register.ProductKey;
                                    StaticPool.isDemo = false;
                                    StaticPool.isMaster = register.IsServer;
                                    //StaticPool.isPlateRecognize = register.ProductKey != "";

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
                                    if (Configuration.CheckDatabaseConnection())
                                    {
                                        if (Configuration.timeDemNguoc > 0)
                                        {
                                            frmDelayStartLane frm = new frmDelayStartLane();
                                            frm.TimeDelay = Configuration.timeDemNguoc; //giay
                                            frm.ShowDialog();
                                        }
                                        StaticPool.LoadLicense();
                                        StaticPool.LoadOEMInfo();
                                        // run app
                                        Application.Run(new MainForm());
                                    }
                                    else
                                    {
                                        MessageBox.Show("Không kết nối được đến Cơ sở dữ liệu, vui lòng kiểm tra lại. PostgreSQL: [" + Configuration.databaseServerName + ", Database: " + Configuration.databaseName + "]", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        System.Diagnostics.Process.Start(Application.StartupPath + "\\DatabaseConfig.exe");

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
                        //MessageBox.Show("Chương trình SPM đang được mở hoặc đang được chạy ngầm. Bạn hãy kiểm tra trong 'Task Manager / Processes'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //Application.Exit();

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
                //Application.Exit();
                ////MainForm.prepareToRestartOrShutdown = true;
                ////Application.Exit();
                //StaticPool.isRestartAppByError = true;
                //Application.Restart();
                //Environment.Exit(-1);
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
                //Application.Exit();
                ////MainForm.prepareToRestartOrShutdown = true;
                ////Application.Exit();
                //StaticPool.isRestartAppByError = true;
                //Application.Restart();
                //Environment.Exit(-1);
            }
        }

    }
}