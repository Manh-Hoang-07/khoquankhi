using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>
    /// Bật/tắt các chức năng AI của máy này (true = hiện, false = ẩn). Lưu ở
    /// configFile\features.json (cùng chỗ với appsettings.json); sửa tay rồi mở lại chương trình.
    /// Giá trị mặc định lấy từ các cờ isCo* trong <see cref="StaticPool"/>.
    /// </summary>
    public class FeatureConfig
    {
        public bool FaceRecognition { get; set; }
        public bool LicensePlate { get; set; }
        public bool FireSmoke { get; set; }
        public bool Crowd { get; set; }
        public bool RestrictedArea { get; set; }
        public bool Weapon { get; set; }
        public bool Fall { get; set; }
        public bool CameraTamper { get; set; }
        public bool Fight { get; set; }
        public bool PersonLeftPosition { get; set; }

        /// <summary>Cấu hình theo các cờ hiện có trong StaticPool.</summary>
        public static FeatureConfig FromStaticPool()
        {
            return new FeatureConfig
            {
                FaceRecognition = StaticPool.isCoKhuonMat,
                LicensePlate = StaticPool.isCoBienSo,
                FireSmoke = StaticPool.isCoKhoiChay,
                Crowd = StaticPool.isCoDamDong,
                RestrictedArea = StaticPool.isCoVungCam,
                Weapon = StaticPool.isCoVuKhi,
                Fall = StaticPool.isCoNga,
                CameraTamper = StaticPool.isCoCamChe,
                Fight = StaticPool.isCoDanhNhau,
                PersonLeftPosition = StaticPool.isCoNguoiRoiViTri,
            };
        }

        /// <summary>Gán vào các cờ isCo* mà toàn bộ chương trình đang đọc.</summary>
        public void ApplyToStaticPool()
        {
            StaticPool.isCoKhuonMat = FaceRecognition;
            StaticPool.isCoBienSo = LicensePlate;
            StaticPool.isCoKhoiChay = FireSmoke;
            StaticPool.isCoDamDong = Crowd;
            StaticPool.isCoVungCam = RestrictedArea;
            StaticPool.isCoVuKhi = Weapon;
            StaticPool.isCoNga = Fall;
            StaticPool.isCoCamChe = CameraTamper;
            StaticPool.isCoDanhNhau = Fight;
            StaticPool.isCoNguoiRoiViTri = PersonLeftPosition;
        }
    }

    public static class FeatureConfigStore
    {
        public static string FilePath
        {
            get
            {
                return Path.Combine(Application.StartupPath, "configFile", "features.json");
            }
        }

        /// <summary>Bản trước lưu ở %ProgramData% (<see cref="Edition.ConfigDir"/>): chuyển về configFile một lần rồi xóa file cũ.</summary>
        static void MoveFromProgramData(string path)
        {
            string old = Path.Combine(Edition.ConfigDir, "features.json");
            if (File.Exists(path) || !File.Exists(old)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.Copy(old, path);
            StaticPool.SaveToLogFile("Đã chuyển " + old + " sang " + path);
            try { File.Delete(old); }
            catch (Exception ex) { StaticPool.SaveToLogFile("Không xóa được " + old + ": " + ex.Message); }
        }

        /// <summary>
        /// Nạp features.json vào StaticPool. Chưa có file thì tạo file mẫu từ giá trị mặc định; file hỏng thì giữ mặc định.
        /// Khóa thiếu trong file giữ giá trị mặc định của khóa đó. Không bao giờ ném lỗi.
        /// </summary>
        public static void LoadAndApply()
        {
            try
            {
                string path = FilePath;
                MoveFromProgramData(path);
                if (!File.Exists(path))
                {
                    Save(FeatureConfig.FromStaticPool());
                    StaticPool.SaveToLogFile("Đã tạo " + path + " từ giá trị mặc định");
                    return;
                }

                // Deserialize vào đối tượng đã có sẵn mặc định: khóa thiếu giữ nguyên giá trị mặc định
                var cfg = FeatureConfig.FromStaticPool();
                JsonConvert.PopulateObject(File.ReadAllText(path, Encoding.UTF8), cfg);
                cfg.ApplyToStaticPool();
                StaticPool.SaveToLogFile("Chức năng AI theo " + path);
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile("Đọc features.json lỗi, dùng mặc định: " + ex.Message);
            }
        }

        static void Save(FeatureConfig cfg)
        {
            string path = FilePath;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(cfg, Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(path)) File.Replace(tmp, path, null);
            else File.Move(tmp, path);
        }
    }
}
