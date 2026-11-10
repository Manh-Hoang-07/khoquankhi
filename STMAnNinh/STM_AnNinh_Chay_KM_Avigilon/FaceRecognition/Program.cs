using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Registration;
using SilverSea.Databases;
using SilverSea.Untilities;
using System.IO;
using System.Reflection;
using System.Globalization;

namespace STM_AnNinh
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            StaticPool.SaveToLogFile("**************** START ****************");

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
                //Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);
                // Apply language
                //Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(StaticPool.language);
                //Thread.CurrentThread.CurrentUICulture = CultureInfo.InstalledUICulture;
                //Console.WriteLine("Current UI Culture: " + Thread.CurrentThread.CurrentUICulture.Name);
                bool ownmutex;
                using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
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

                                if (StaticPool.language == "en-US")
                                {
                                    StaticPool.Information = "Information";
                                }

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
                                CryptorEngine.SetKey("STM - 2011 - 1");

                                StaticPool.SaveToLogFile("LoadDatabaseConfigFile");
                                Configuration.LoadDatabaseConfigFile(Configuration.databaseConfigFile);

                                StaticPool.SaveToLogFile("CheckDatabaseConnection");
                                if (Configuration.CheckDatabaseConnection())
                                {
                                    //if (Configuration.timeDemNguoc > 0)
                                    //{
                                    //    frmDelayStartLane frm = new frmDelayStartLane();
                                    //    frm.TimeDelay = Configuration.timeDemNguoc; //giay
                                    //    frm.ShowDialog();
                                    //}
                                    StaticPool.LoadLicense();
                                    // run app
                                    Application.Run(new MainForm());
                                }
                                else
                                {
                                    frmMessage frm = new frmMessage();
                                    frm.Message = "Không kết nối được đến Cơ sở dữ liệu, vui lòng kiểm tra lại";
                                    frm.CountTimeToExit = 20;
                                    frm.ShowDialog();
                                    //MessageBox.Show("Không kết nối được đến Cơ sở dữ liệu, vui lòng kiểm tra lại. SQL Server: [" + Configuration.databaseServerName + ", Database: " + Configuration.databaseName + "]", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    //System.Diagnostics.Process.Start(Application.StartupPath + "\\DatabaseConfig.exe");

                                    Application.Exit();
                                }    
                            }
                            #endregion
                        }
                        else
                        {
                            //MessageBox.Show("Bạn cần thiết lập để chạy chương trình với quyền Quản trị hệ thống (Run as Administrator).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                //MessageBox.Show("Error: " + ex.Message);
            }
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