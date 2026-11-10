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
using STM_AnNinh.FormThietLapCauHinh;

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
                {                    if (ownmutex)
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
                                    StaticPool.isMaster = register.IsServer;
                                    //StaticPool.isPlateRecognize = register.ProductKey != "";

                                    flag = true;
                                }
                            }
                            else
                            {
                                StaticPool.isUSBKey = true;
                            }

                            if (StaticPool.isDemo && StaticPool.DateExp < DateTime.Now)
                            {
                                flag = false;
                                MessageBox.Show("Đã hết thời hạn sử dụng", "Thông báo");
                            }
                            #region run app
                            if (flag)
                            {
                                CryptorEngine.SetKey("STM - 2011 - 1");

                                StaticPool.SaveToLogFile("LoadDatabaseConfigFile");
                                Configuration.LoadDatabaseConfigFile(Configuration.databaseConfigFile);
                                Configuration.LoadDatabaseConfigFile_Cam(Configuration.databaseConfigFile_Cam);

                                StaticPool.SaveToLogFile("CheckDatabaseConnection");
                                if (Configuration.CheckDatabaseConnection())
                                {
                                    //Thái phạm - Add - 29/11/2024
                                    #region EF main
                                    string dbstring = @"data source=" + Configuration.databaseServerName + ";initial catalog=" + Configuration.databaseName + ";persist security info=True;user id=" + Configuration.databaseUserName + ";password=" + Configuration.databasePassword + ";MultipleActiveResultSets=True;App=EntityFramework";
                                    if (Configuration.databaseAuthentication == 0)
                                    {

                                        dbstring = "data source=" + Configuration.databaseServerName + ";initial catalog=" + Configuration.databaseName + ";integrated security=True;MultipleActiveResultSets=True;App=EntityFramework";
                                        Configuration.ConString = $"Server={Configuration.databaseServerName};Database={Configuration.databaseName};Trusted_Connection=True;";
                                    }
                                    else Configuration.ConString = $"Server={Configuration.databaseServerName};Database={Configuration.databaseName};User Id={Configuration.databaseUserName};Password={Configuration.databasePassword};";

                                    Configuration.connectionString = dbstring;
                                    #endregion

                                    //CreateWindowsConnection(Configuration.IPMayChuLuuAnh, Configuration.WindowsIDServer1, Configuration.WindowsPasswordServer1);

                                    StaticPool.LoadLicense();
                                    // run app
                                    Application.Run(new MainForm());
                                    //Application.Run(new frmCauHinhCameraHangLoat());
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
                Console.WriteLine(ex);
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
        public static void CreateWindowsConnection(string serverIP, string windowsID, string windowsPassword)
        {
            string command = "net use " + "\\\\" + serverIP + " " + windowsPassword + " /user:" + windowsID;
            ExecuteCommandSync(command);

            //ThreadPool.QueueUserWorkItem(ExecuteCommandSync, command);
        }

        public static void ExecuteCommandSync(object command)
        {
            try
            {
                // create the ProcessStartInfo using "cmd" as the program to be run,
                // and "/c " as the parameters.
                // Incidentally, /c tells cmd that we want it to execute the command that follows,
                // and then exit.
                System.Diagnostics.ProcessStartInfo procStartInfo = new System.Diagnostics.ProcessStartInfo("cmd", "/c " + command);
                // The following commands are needed to redirect the standard output.
                // This means that it will be redirected to the Process.StandardOutput StreamReader.
                procStartInfo.RedirectStandardOutput = true;
                procStartInfo.UseShellExecute = false;
                // Do not create the black window.
                procStartInfo.CreateNoWindow = true;
                // Now we create a process, assign its ProcessStartInfo and start it
                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                proc.StartInfo = procStartInfo;
                proc.Start();
                //// Get the output into a string
                //string result = proc.StandardOutput.ReadToEnd();
                //// Display the command output.
                //Console.WriteLine(result);

                //StaticPool.SaveToLogFile_Unhandle(result.ToString());
            }
            catch (Exception ex)
            {
                // Log the exception
                StaticPool.SaveToLogFile(ex.ToString());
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