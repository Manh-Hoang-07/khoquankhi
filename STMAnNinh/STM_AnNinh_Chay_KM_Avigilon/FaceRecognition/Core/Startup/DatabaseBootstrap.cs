using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using Pg;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Forms.Setup.General;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Data.Connection;

namespace STM_AnNinh.Core.Startup
{
    /// <summary>CSDL đã được phần mềm bản mới hơn nâng cấp: bản này không được chạy tiếp.</summary>
    public class SchemaTooNewException : Exception
    {
        public SchemaTooNewException(int dbVersion, int appVersion)
            : base("CSDL đang ở phiên bản cấu trúc " + dbVersion + ", mới hơn phiên bản phần mềm này hỗ trợ (" + appVersion +
                   "). Hãy cập nhật phần mềm.") { }
    }

    /// <summary>
    /// Khởi động CSDL (giống Shared\STM.UI\Settings\DatabaseBootstrap của STM_AnNinh bản Postgres):
    /// đọc connection.json (lần đầu chuyển từ database.config cũ) → bật dịch vụ PostgreSQL cục bộ → kiểm tra kết nối →
    /// tạo/nâng cấp cấu trúc theo version (Migrator) → tạo partition → đăng ký máy xử lý → nhịp tim.
    /// Thiếu cấu hình hoặc lỗi thì mở <see cref="frmKetNoiCSDL"/> để người dùng sửa ngay trên phần mềm.
    /// </summary>
    public static class DatabaseBootstrap
    {
        /// <summary>Tên module trong tbl_schema_versions (các phần mềm khác dùng chung DB có lịch sử riêng).</summary>
        public const string Module = "anninh_xuly";
        const string ResourcePrefix = "Migrations.";

        /// <summary>Cấu hình đang dùng (sau khi <see cref="Run"/> thành công).</summary>
        public static ConnectionConfig Current { get; private set; }

        static List<MigrationScript> scripts;
        public static List<MigrationScript> Scripts
        {
            get { return scripts ?? (scripts = Migrator.LoadEmbedded(typeof(DatabaseBootstrap).Assembly, ResourcePrefix)); }
        }

        /// <summary>Phiên bản cấu trúc mới nhất phần mềm này biết.</summary>
        public static int LatestVersion
        {
            get { return Scripts.Count == 0 ? 0 : Scripts.Max(s => s.Version); }
        }

        static string LegacyConfigDir
        {
            get { return Path.Combine(Application.StartupPath, "configFile"); }
        }

        #region khởi động
        /// <summary>Gọi trong Program.Main trước khi tạo MainForm. false = người dùng hủy / không chạy được, phải thoát.</summary>
        public static bool Run()
        {
            ConnectionConfig cfg = ConnectionConfigStore.Load();
            if (cfg == null)
            {
                cfg = ConnectionConfigStore.ImportLegacy(LegacyConfigDir);
                if (cfg != null)
                {
                    ConnectionConfigStore.Save(cfg);
                    AppLog.Add(LogType.Info, LogModule.Db, "Đã chuyển cấu hình CSDL từ configFile\\database.config sang", data: new { filePath = ConnectionConfigStore.FilePath });
                }
            }

            string error = null;
            while (true)
            {
                if (cfg != null)
                {
                    KetQuaKhoiDong kq;
                    try
                    {
                        kq = KiemTraKhoiDong(cfg);
                    }
                    catch (SchemaTooNewException ex)
                    {
                        MessageBox.Show(ex.Message, "CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // lỗi tạm thời (máy chủ chưa lên, mạng chưa sẵn sàng): form chờ tự kết nối lại, không cần người vận hành
                    if (kq.Error != null && kq.Transient)
                    {
                        AppLog.Add(LogType.Warning, LogModule.Db, "Khởi động CSDL: → chờ kết nối lại", data: new { error = kq.Error });
                        using (var cho = new frmChoKetNoiCSDL(cfg, kq.Error))
                        {
                            cho.ShowDialog();
                            if (cho.LoiNghiemTrong is SchemaTooNewException)
                            {
                                MessageBox.Show(cho.LoiNghiemTrong.Message, "CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;
                            }
                            if (cho.KetQua == frmChoKetNoiCSDL.KetQuaCho.Thoat)
                                return false;
                            kq = cho.KetQuaCuoi;
                        }
                    }

                    error = kq.Error;
                    if (error == null)
                    {
                        Current = cfg;
                        ConnectionConfigStore.ApplyToLegacyStatics(cfg);
                        StartHeartbeat(cfg);
                        return true;
                    }
                    AppLog.Add(LogType.Error, LogModule.Db, "Khởi động CSDL lỗi", data: new { error = error });
                }

                using (var frm = new frmKetNoiCSDL(cfg ?? ConnectionConfig.Blank(), error, true))
                {
                    if (frm.ShowDialog() != DialogResult.OK)
                        return false;
                    cfg = frm.Config;
                }
            }
        }

        /// <summary>
        /// Đang chạy mà đổi thông số không thuộc kết nối (thư mục ảnh, ElasticSearch...): dùng ngay cấu hình mới.
        /// Đổi máy chủ / CSDL / máy xử lý thì phải khởi động lại, không gọi hàm này.
        /// </summary>
        public static void UpdateCurrent(ConnectionConfig cfg)
        {
            if (cfg == null) return;
            Current = cfg;
            ConnectionConfigStore.ApplyToLegacyStatics(cfg);
        }

        /// <summary>Kết quả kiểm tra lúc khởi động. Error = null: sẵn sàng chạy.</summary>
        public sealed class KetQuaKhoiDong
        {
            public string Error;
            /// <summary>Lỗi tạm thời (mạng / máy chủ chưa sẵn sàng): tự thử lại được, không cần sửa cấu hình.</summary>
            public bool Transient;

            public static readonly KetQuaKhoiDong Ok = new KetQuaKhoiDong();

            public static KetQuaKhoiDong Loi(string error, bool transient)
            {
                return new KetQuaKhoiDong { Error = error, Transient = transient };
            }
        }

        /// <summary>
        /// Kiểm tra kết nối → nâng cấp cấu trúc nếu thiếu → đăng ký máy xử lý. Chạy được trên luồng nền.
        /// Ném <see cref="SchemaTooNewException"/> nếu CSDL mới hơn phần mềm.
        /// </summary>
        public static KetQuaKhoiDong KiemTraKhoiDong(ConnectionConfig cfg)
        {
            AppDatabase.StartLocalPostgresServiceIfNeeded(cfg.Host);

            DbTestResult t = DbBootstrapper.Test(cfg.ToPgOptions(AppName("test")));
            if (!t.ServerReachable)
                return KetQuaKhoiDong.Loi("Không kết nối được máy chủ PostgreSQL: " + t.Error, t.Transient);
            if (t.Error != null)
                return KetQuaKhoiDong.Loi(t.Error, t.Transient);
            if (!t.DatabaseExists)
                return KetQuaKhoiDong.Loi("CSDL \"" + cfg.Database + "\" chưa tồn tại. Bấm \"Tạo / nâng cấp CSDL\" để tạo mới.", false);

            // CSDL đã có: tự nâng cấp cấu trúc nếu còn thiếu (đã mới nhất thì chỉ kiểm tra checksum, rất nhanh)
            try
            {
                EnsureDatabase(cfg, null);
            }
            catch (SchemaTooNewException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return KetQuaKhoiDong.Loi("Nâng cấp cấu trúc CSDL lỗi: " + ex.Message, DbBootstrapper.IsTransient(ex));
            }

            if (!cfg.MachineId.HasValue)
                return KetQuaKhoiDong.Loi("Chưa chọn máy xử lý cho máy tính này.", false);

            try
            {
                RegisterMachine(cfg);
            }
            catch (Exception ex)
            {
                return KetQuaKhoiDong.Loi("Đăng ký máy xử lý lỗi: " + ex.Message, DbBootstrapper.IsTransient(ex));
            }
            return KetQuaKhoiDong.Ok;
        }
        #endregion

        #region tạo / nâng cấp
        public static string AppName(string suffix)
        {
            return "CMS-AIS@" + Environment.MachineName + (string.IsNullOrEmpty(suffix) ? "" : "/" + suffix);
        }

        /// <summary>Db dùng cho cài đặt: không giới hạn thời gian lệnh (tạo index trên bảng lớn có thể lâu), không giữ pool.</summary>
        public static Db OpenSetupDb(ConnectionConfig cfg)
        {
            PgOptions o = cfg.ToPgOptions(AppName("setup"));
            o.CommandTimeoutSeconds = 0;
            o.MaxPoolSize = 2;
            var db = new Db(o);
            db.Error += (sql, ex) => AppLog.Add(LogType.Error, LogModule.Db, "Setup SQL lỗi", ex, new { sql = (sql.Length > 300 ? sql.Substring(0, 300) : sql) });
            return db;
        }

        /// <summary>
        /// Tạo CSDL nếu chưa có → chạy các bước migrate còn thiếu → tạo partition 12 tháng tới.
        /// CSDL trống chạy xong là đủ bảng, index, trigger, dữ liệu mặc định (tùy chọn, loại sự kiện, tài khoản admin/123456).
        /// </summary>
        public static MigrationResult EnsureDatabase(ConnectionConfig cfg, Action<string> progress)
        {
            Action<string> report = progress ?? (s => { });

            report("Kiểm tra / tạo CSDL \"" + cfg.Database + "\"...");
            if (DbBootstrapper.CreateDatabaseIfMissing(cfg.ToPgOptions(AppName("setup"))))
                AppLog.Add(LogType.Info, LogModule.Db, "Đã tạo CSDL mới", data: new { database = cfg.Database });

            Db db = OpenSetupDb(cfg);
            if (HasPreMergeHistory(db))
            {
                report("Tạo partition bảng sự kiện...");
                db.Execute("select fn_create_all_event_partitions(12)");
                report("Hoàn tất: CSDL ở phiên bản " + LatestVersion + " (lịch sử trước khi gộp V003).");
                return new MigrationResult { CurrentVersion = LatestVersion };
            }

            int cur = Migrator.GetCurrentVersion(db, Module);
            if (cur > LatestVersion)
                throw new SchemaTooNewException(cur, LatestVersion);

            report(cur < LatestVersion
                ? "Nâng cấp cấu trúc CSDL từ phiên bản " + cur + " lên " + LatestVersion + "..."
                : "Cấu trúc CSDL đã mới nhất (phiên bản " + cur + "), kiểm tra lại...");
            MigrationResult r = Migrator.Run(db, Module, Scripts);
            if (r.Applied.Count > 0)
                AppLog.Add(LogType.Info, LogModule.Db, "Migrate CSDL: đã áp dụng", data: new { database = cfg.Database, v = string.Join(", ", r.Applied.Select(v => "V" + v.ToString("000"))) });

            report("Tạo partition bảng sự kiện...");
            db.Execute("select fn_create_all_event_partitions(12)");

            report("Hoàn tất: CSDL ở phiên bản " + r.CurrentVersion + ".");
            return r;
        }

        /// <summary>
        /// Lịch sử của CSDL dựng trước khi các V003 được gộp vào V001, V002: V001, V002 bản cũ + V003__digital_map_permission.
        /// Cấu trúc tương đương V002 hiện tại (riêng tbl_encryption_info và quyền sao lưu / phục hồi được thêm bằng tay).
        /// Không ghi lại lịch sử, vì phần mềm bản cũ còn chạy trên CSDL này kiểm đúng các checksum đó khi khởi động.
        /// </summary>
        static readonly string[] PreMergeHistory =
        {
            "1:3ff670b0b47372b04766d6fd8c15cdfc4513cdffdca8c022c3563e9c90fcaeca",
            "2:2d5a71b96d87d3b1b3077952ed146656fe65700ec80cd946f4585990a93d8a87",
            "3:5570b184490126dd5c327d75983d2be99e099f7dddb4583fd66e41a0db637226",
        };

        static bool HasPreMergeHistory(Db db)
        {
            // có script mới hơn V002 thì không còn coi là tương đương: phải xử lý lịch sử trước
            if (LatestVersion != 2 || !db.Scalar<bool>("select to_regclass('tbl_schema_versions') is not null"))
                return false;
            List<string> rows = db.Query<string>("select version || ':' || checksum from tbl_schema_versions where module = @m order by version", new { m = Module });
            return rows.SequenceEqual(PreMergeHistory);
        }

        /// <summary>Phiên bản cấu trúc hiện tại của module (0 nếu chưa có).</summary>
        public static int GetSchemaVersion(ConnectionConfig cfg)
        {
            Db db = OpenSetupDb(cfg);
            return HasPreMergeHistory(db) ? LatestVersion : Migrator.GetCurrentVersion(db, Module);
        }

        /// <summary>Lịch sử migrate của module: version, name, applied_at (mới nhất trước).</summary>
        public static DataTable GetHistory(ConnectionConfig cfg)
        {
            Db db = OpenSetupDb(cfg);
            if (!db.Scalar<bool>("select to_regclass('tbl_schema_versions') is not null"))
                return new DataTable();
            return db.GetTable("select version, name, applied_at from tbl_schema_versions where module = @m order by version desc", new { m = Module });
        }

        public static string GetDatabaseSize(ConnectionConfig cfg)
        {
            return OpenSetupDb(cfg).Scalar<string>("select pg_size_pretty(pg_database_size(current_database()))");
        }
        #endregion

        #region máy xử lý
        static System.Threading.Timer heartbeatTimer;
        static Db heartbeatDb;

        static void RegisterMachine(ConnectionConfig cfg)
        {
            var repo = new MachineRepository(OpenSetupDb(cfg));
            repo.RegisterSelf(cfg.MachineId.Value, Environment.MachineName, LocalIp(), Application.ProductVersion);
        }

        /// <summary>Nhịp tim 30 giây (luồng nền, không dùng timer giao diện).</summary>
        static void StartHeartbeat(ConnectionConfig cfg)
        {
            if (heartbeatTimer != null) return;
            PgOptions o = cfg.ToPgOptions(AppName("heartbeat"));
            o.MaxPoolSize = 1;
            heartbeatDb = new Db(o);
            int id = cfg.MachineId.Value;
            heartbeatTimer = new System.Threading.Timer(_ =>
            {
                try { new MachineRepository(heartbeatDb).Heartbeat(id); }
                catch (Exception ex) { AppLog.Add(LogType.Warning, LogModule.Db, "Heartbeat máy xử lý lỗi", ex); }
            }, null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
        }

        public static string LocalIp()
        {
            try
            {
                foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                    if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                        return ip.ToString();
            }
            catch { }
            return "127.0.0.1";
        }
        #endregion
    }
}
