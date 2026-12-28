using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Stores
{
    /// <summary>
    /// Bật/tắt các chức năng AI của máy này (true = hiện, false = ẩn). Lưu ở
    /// configFile\features.json (cùng chỗ với appsettings.json); sửa tay rồi mở lại chương trình.
    /// Giá trị mặc định lấy từ các cờ isCo* trong <see cref="StaticPool"/>.
    ///
    /// Schema dùng CHUNG với Reporting và Web, 12 khóa camelCase:
    /// face, plate, fireSmoke, crowd, restrictedArea, restrictedAreaFace, fight,
    /// weapon, fall, cameraTamper, personLeftPosition, personDetection.
    /// Chỉ đọc đúng các khóa này; khóa khác (kể cả PascalCase của bản cũ) bị bỏ qua.
    /// </summary>
    public class FeatureConfig
    {
        [JsonProperty("face")] public bool FaceRecognition { get; set; }
        [JsonProperty("plate")] public bool LicensePlate { get; set; }
        [JsonProperty("fireSmoke")] public bool FireSmoke { get; set; }
        [JsonProperty("crowd")] public bool Crowd { get; set; }
        [JsonProperty("restrictedArea")] public bool RestrictedArea { get; set; }
        [JsonProperty("restrictedAreaFace")] public bool RestrictedAreaFace { get; set; }
        [JsonProperty("fight")] public bool Fight { get; set; }
        [JsonProperty("weapon")] public bool Weapon { get; set; }
        [JsonProperty("fall")] public bool Fall { get; set; }
        [JsonProperty("cameraTamper")] public bool CameraTamper { get; set; }
        [JsonProperty("personLeftPosition")] public bool PersonLeftPosition { get; set; }
        [JsonProperty("personDetection")] public bool PersonDetection { get; set; }

        /// <summary>Có PAR không — chỉ bản gộp (không tách theo Edition) mới có; bản Plate / FireSmoke thì không.</summary>
        public static bool PersonDetectionSupported
        {
            get { return !Edition.IsSplit; }
        }

        /// <summary>Cấu hình theo các cờ hiện có trong StaticPool.</summary>
        public static FeatureConfig FromStaticPool()
        {
            return new FeatureConfig
            {
                FaceRecognition = StaticPool.isCoKhuonMat,
                LicensePlate = StaticPool.isCoBienSo,
                FireSmoke = StaticPool.isCoKhoiChay,
                Crowd = StaticPool.isCoDamDong,
                // Processing không tách vùng cấm thành bản khuôn mặt riêng: hai khóa cùng phản ánh isCoVungCam.
                RestrictedArea = StaticPool.isCoVungCam,
                RestrictedAreaFace = StaticPool.isCoVungCam,
                Weapon = StaticPool.isCoVuKhi,
                Fall = StaticPool.isCoNga,
                CameraTamper = StaticPool.isCoCamChe,
                Fight = StaticPool.isCoDanhNhau,
                PersonLeftPosition = StaticPool.isCoNguoiRoiViTri,
                PersonDetection = StaticPool.isCoNguoiPar,
            };
        }

        /// <summary>Gán vào các cờ isCo* mà toàn bộ chương trình đang đọc.</summary>
        public void ApplyToStaticPool()
        {
            StaticPool.isCoKhuonMat = FaceRecognition;
            StaticPool.isCoBienSo = LicensePlate;
            StaticPool.isCoKhoiChay = FireSmoke;
            StaticPool.isCoDamDong = Crowd;
            // Bật bất kỳ biến thể vùng cấm nào thì cờ dùng chung cũng bật.
            StaticPool.isCoVungCam = RestrictedArea || RestrictedAreaFace;
            StaticPool.isCoVuKhi = Weapon;
            StaticPool.isCoNga = Fall;
            StaticPool.isCoCamChe = CameraTamper;
            StaticPool.isCoDanhNhau = Fight;
            StaticPool.isCoNguoiRoiViTri = PersonLeftPosition;
            StaticPool.isCoNguoiPar = PersonDetection;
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

        /// <summary>
        /// Nạp features.json vào StaticPool. Chưa có file thì tạo file mẫu từ giá trị mặc định; file hỏng thì giữ mặc định.
        /// Khóa thiếu trong file giữ giá trị mặc định của khóa đó. Không bao giờ ném lỗi.
        /// Chỉ đọc đúng 12 khóa camelCase của schema chung; không sửa file khi đọc.
        /// </summary>
        public static void LoadAndApply()
        {
            try
            {
                string path = FilePath;
                if (!File.Exists(path))
                {
                    Save(FeatureConfig.FromStaticPool());
                    AppLog.Add(LogType.Info, LogModule.App, "Đã tạo từ giá trị mặc định", data: new { path = path });
                    return;
                }

                // Deserialize vào đối tượng đã có sẵn mặc định: khóa thiếu giữ nguyên giá trị mặc định
                var cfg = FeatureConfig.FromStaticPool();
                JsonConvert.PopulateObject(File.ReadAllText(path, Encoding.UTF8), cfg);
                cfg.ApplyToStaticPool();
                AppLog.Add(LogType.Info, LogModule.App, "Chức năng AI theo", data: new { path = path });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.App, "Đọc features.json lỗi, dùng mặc định", ex);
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
