using System;
using System.Threading;
using System.Windows.Forms;
using SilverSea.Registration;
using SilverSea.Untilities;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;

namespace STM_AnNinh
{
    static class Program
    {
        private static EventWaitHandle suKienDangThoat;    // giữ đến khi tiến trình kết thúc

        private static string TenSuKienDangThoat
        {
            get { return Application.ProductName + "_DangThoat"; }
        }

        /// <summary>Gọi khi phần mềm bắt đầu thoát: cửa sổ đã ẩn nhưng tiến trình còn ngắt camera thêm một lúc,
        /// bản mở ngay sau đó phải chờ thay vì coi là phần mềm đang chạy.</summary>
        public static void BaoDangThoat()
        {
            if (suKienDangThoat == null)
                suKienDangThoat = new EventWaitHandle(true, EventResetMode.ManualReset, TenSuKienDangThoat);
        }

        // true nếu phiên đang chạy đang thoát và đã nhường lại mutex trong thời gian chờ
        private static bool ChoPhienCuThoat(Mutex mutex)
        {
            EventWaitHandle dangThoat;
            if (!EventWaitHandle.TryOpenExisting(TenSuKienDangThoat, out dangThoat))
                return false;
            dangThoat.Dispose();

            try { return mutex.WaitOne(30000); }
            catch (AbandonedMutexException) { return true; }    // phiên cũ kết thúc mà không trả mutex
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            StaticPool.SaveToLogFile("**************** START ****************");

            // Add the event handler for handling UI thread exceptions to the event.
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            // Set the unhandled exception mode to force all Windows Forms errors to go through our handler.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Add the event handler for handling non-UI thread exceptions to the event.
            Thread.GetDomain().UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                bool ownmutex;
                using (Mutex mutex = new Mutex(true, Application.ProductName, out ownmutex))
                {
                    if (!ownmutex)
                        ownmutex = ChoPhienCuThoat(mutex);

                    if (ownmutex)
                    {
                        // kiểm tra chương trình chạy với quyền quản trị hệ thống
                        if (SystemUntils.IsAdministator())
                        {
                            // get current system setting as: dateSeparator, shortDateFormat, timeSeparator, ....
                            SystemUntils.GetCurrentSystemSettings();
                            // set standard setting
                            SystemUntils.SetStandardSystemSetting();

                            bool flag = false;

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
                                StaticPool.userCode = register.UserCode;
                                StaticPool.activationKey = register.ActivationKey;
                                StaticPool.productKey = register.ProductKey;
                                StaticPool.isDemo = false;
                                StaticPool.isMaster = register.IsServer;

                                flag = true;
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
                                    StaticPool.LoadLicense();
                                    // run app
                                    Application.Run(new MainForm());
                                }
                                else
                                {
                                    frmMessage frm = new frmMessage();
                                    frm.Message = "Không kết nối được đến Cơ sở dữ liệu, vui lòng kiểm tra lại";
                                    frm.CountTimeToExit = 20;
                                    frm.ShowDialog();

                                    Application.Exit();
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            Application.Exit();
                        }
                    }
                    else
                    {
                        // đã có một phiên bản đang chạy: đưa cửa sổ đó lên trước
                        // (phải ghi đủ namespace: trong STM_AnNinh có lớp Win32 khác)
                        SilverSea.Untilities.Win32.ShowFirstInstance();
                    }
                }
            }
            catch (Exception)
            {
                // lỗi khởi động không được báo ra ngoài, chương trình chỉ thoát
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            StaticPool.SaveToLogFile_AppUnhandle(ex.Message + "\n" + ex.StackTrace);
        }

        public static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            StaticPool.SaveToLogFile_AppUnhandle(e.Exception.Message + "\n" + e.Exception.StackTrace);
        }
    }
}
