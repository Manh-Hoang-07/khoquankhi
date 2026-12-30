using System;
using System.Threading;
using System.Windows.Forms;
using SilverSea.Registration;
using SilverSea.Untilities;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;

namespace STM_AnNinh
{
    static class Program
    {
        private static EventWaitHandle suKienDangThoat;    // giữ đến khi tiến trình kết thúc

        private static string TenSuKienDangThoat
        {
            get { return Edition.InstanceName + "_DangThoat"; }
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
            AppLog.Init();
            STM.Shared.Security.DbSecrets.LogError = (message, ex) => AppLog.Add(LogType.Error, LogModule.Db, message, ex);
            ErrorReporter.Show = message => MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppLog.Add(LogType.Info, LogModule.App, "Khởi động chương trình", data: new { version = Application.ProductVersion, machine = Environment.MachineName });

            // Ngôn ngữ giao diện: nạp ngôn ngữ đã lưu NGAY ĐẦU chương trình và đặt cho mọi luồng.
            // Trước đây chỉ nạp khi mở MainForm, nên các cửa sổ hiện trước (đăng ký bản quyền, cấu hình CSDL, đếm ngược)
            // và form tạo ở luồng nền lấy ngôn ngữ của Windows (en-US) và hiện tiếng Anh.
            try
            {
                string lang = Properties.Settings.Default.AppLanguage;
                StaticPool.language = lang == "en-US" ? "en-US" : "vi";
                var uiCulture = new System.Globalization.CultureInfo(StaticPool.language);
                System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
                Thread.CurrentThread.CurrentUICulture = uiCulture;
            }
            catch (Exception ex)
            {
                StaticPool.language = "vi";
                System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo("vi");
                Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.DefaultThreadCurrentUICulture;
                AppLog.Add(LogType.Warning, LogModule.App, "Không nạp được ngôn ngữ", ex);
            }

            // Add the event handler for handling UI thread exceptions to the event.
            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            // Set the unhandled exception mode to force all Windows Forms errors to go through our handler.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // Add the event handler for handling non-UI thread exceptions to the event.
            Thread.GetDomain().UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                // DPI awareness PerMonitorV2 (khop app.manifest): app lay pixel that theo tung man hinh,
                // khong bi Windows scaling ao khi dat 125%/150%. Phai goi truoc EnableVisualStyles.
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                string keyProblem = STM.Shared.Security.MasterKey.Problem(STM_AnNinh.Core.Stores.ConnectionConfigStore.FilePath);
                if (keyProblem != null)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Dừng khởi động vì master.key", data: new { error = keyProblem });
                    MessageBox.Show(keyProblem, "master.key", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool ownmutex;
                using (Mutex mutex = new Mutex(true, Edition.InstanceName, out ownmutex))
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

                                // bật/tắt chức năng AI theo features.json (phải nạp trước khi MainForm đọc các cờ isCo*)
                                FeatureConfigStore.LoadAndApply();

                                // Đọc connections.json, kiểm tra kết nối,
                                // tự tạo / nâng cấp CSDL theo version, đăng ký máy xử lý. Thiếu/lỗi thì mở form cấu hình CSDL.
                                AppLog.Add(LogType.Info, LogModule.Db, "Kiểm tra, nâng cấp CSDL (DatabaseBootstrap)");
                                if (DatabaseBootstrap.Run())
                                {
                                    StaticPool.LoadAbout();
                                    // run app
                                    Application.Run(new MainForm());
                                }
                                else
                                {
                                    AppLog.Add(LogType.Warning, LogModule.Db, "Người dùng hủy hoặc CSDL không dùng được, thoát");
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
            catch (Exception ex)
            {
                // lỗi khởi động không báo ra màn hình, chương trình chỉ thoát
                AppLog.Add(LogType.Fatal, LogModule.App, "Khởi động lỗi, chương trình thoát", ex);
            }
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            AppLog.Add(LogType.Fatal, LogModule.App, "Lỗi không được bắt, chương trình sập", ex);
        }

        public static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi không được bắt trên luồng giao diện", e.Exception);
        }
    }
}
