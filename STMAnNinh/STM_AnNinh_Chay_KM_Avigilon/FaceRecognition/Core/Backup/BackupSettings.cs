using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Core.Backup
{
    /// <summary>Thiết lập sao lưu CSDL của riêng máy này, lưu ở backup.json cạnh file kết nối.</summary>
    public class BackupSettings
    {
        /// <summary>Máy này tự sao lưu theo lịch. Chỉ bật trên một máy.</summary>
        public bool Enabled { get; set; }
        public int Hour { get; set; } = 2;
        public int Minute { get; set; }
        public string Folder { get; set; } = "";
        /// <summary>Nơi chép thêm một bản (ổ khác, NAS); để trống là không chép.</summary>
        public string CopyFolder { get; set; } = "";
        public int KeepDaily { get; set; } = 14;
        public int KeepMonthly { get; set; } = 12;
        /// <summary>Thư mục chứa pg_dump, pg_restore, psql; để trống là lấy từ bản PostgreSQL mới nhất cài trên máy.</summary>
        public string PgToolsFolder { get; set; } = "";

        public static string FilePath
        {
            get
            {
                string file = Path.Combine(Edition.ConfigDir, "backup.json");
                // lịch sao lưu đặt từ trước nằm ở thư mục cũ
                string old = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), Edition.PreviousDir, "backup.json");
                if (!File.Exists(file) && File.Exists(old))
                {
                    Directory.CreateDirectory(Edition.ConfigDir);
                    File.Copy(old, file);
                }
                return file;
            }
        }

        /// <summary>Chưa có file thì trả mặc định (tắt). File hỏng thì ném lỗi, không âm thầm coi là tắt.</summary>
        public static BackupSettings Load()
        {
            if (!File.Exists(FilePath)) return new BackupSettings();
            return JsonConvert.DeserializeObject<BackupSettings>(File.ReadAllText(FilePath, Encoding.UTF8)) ?? new BackupSettings();
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(this, Formatting.Indented), new UTF8Encoding(false));
            if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null);
            else File.Move(tmp, FilePath);
        }
    }
}
