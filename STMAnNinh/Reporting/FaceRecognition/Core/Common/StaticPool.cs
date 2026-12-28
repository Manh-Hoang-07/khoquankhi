using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Core.Stores;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Common
{
    public static class StaticPool
    {
        // Gán giá trị cho ô số / thanh trượt, tự kẹp vào khoảng Minimum..Maximum. Dữ liệu cấu hình trống hoặc cũ có thể
        // nằm ngoài khoảng, gán thẳng sẽ ném ArgumentOutOfRangeException làm form không mở được.
        public static void SetValue(NumericUpDown control, decimal value)
        {
            control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        public static void SetValue(TrackBar control, int value)
        {
            control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        public static string language = "vi";
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static bool isDemo = false;
        public static bool isMaster = false;
        public static string demoCode = "";
        public static bool isUSBKey = false;


        public static bool isRestartAppByError = false;
        // người dùng đổi ngôn ngữ: đóng form chính rồi Program mở lại phần mềm
        public static bool restartForLanguage = false;

        public static string SystemName = "CMS-AIS";
        static string systemDescription = "Phần mềm tích hợp, khai thác dữ liệu AI";
        public static string SystemDescription { get { return Lang.T(systemDescription); } set { systemDescription = value; } }
        public static string copyright = "Copyright © Silver Sea Software 2010 - 2026";
        public static string Information = "Thông báo";
        public static string License = ""; // key ban quyen cap qua about.txt (LicenseKey=...), thieu file thi de trong

        // Bật/tắt các nhóm báo cáo và loại cảnh báo an ninh: cấu hình trong file configFile\features.json
        // (xem LoadBaoCaoConfig). Mặc định BẬT HẾT khi không có file / file lỗi / thiếu khóa;
        // muốn tắt thì chỉnh trong features.json (phần mềm tự tạo file này nếu chưa có).
        public static bool isCoKhuonMat = true;
        public static bool isCoBienSo = true;
        public static bool isCoAnNinh = true;
        public static bool isCoNguoi = true;   // báo cáo người (PAR, ES tblpar_yyyy_MM) — khóa personDetection

        // Các loại cảnh báo an ninh được HIỂN THỊ ở combo "Loại báo cáo". null = hiện tất cả.
        public static LoaiCanhBaoAnNinh[] loaiAnNinhHienThi = null;

        /// <summary>Một loại cảnh báo an ninh: khóa (features.json, KetQuaObjectAI.LoaiBaoCao) và bảng sự kiện tương ứng.</summary>
        public sealed class ThongTinLoaiAnNinh
        {
            public readonly LoaiCanhBaoAnNinh Loai;
            public readonly string Khoa;
            public readonly string BangSuKien;
            public ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh loai, string khoa, string bangSuKien)
            {
                Loai = loai; Khoa = khoa; BangSuKien = bangSuKien;
            }
        }

        /// <summary>Danh sách mọi loại cảnh báo an ninh, theo đúng thứ tự giá trị enum (= vị trí item trong combo).</summary>
        public static readonly ThongTinLoaiAnNinh[] dsLoaiAnNinh = new[]
        {
            new ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh.DamDong,   "dam_dong",    EventTables.Crowd),
            new ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh.VungCam,   "vung_cam",    EventTables.RestrictedArea),
            new ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh.KhoiChay,  "khoi_chay",   EventTables.FireSmoke),
            new ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh.VungCamKM, "vung_cam_km", EventTables.RestrictedArea),
            new ThongTinLoaiAnNinh(LoaiCanhBaoAnNinh.DanhNhau,  "danh_nhau",   EventTables.Fight)
        };

        public static ThongTinLoaiAnNinh ThongTinLoai(LoaiCanhBaoAnNinh loai) { return dsLoaiAnNinh[(int)loai]; }
        public static string KhoaCuaLoai(LoaiCanhBaoAnNinh loai) { return ThongTinLoai(loai).Khoa; }
        public static string BangSuKienCuaLoai(LoaiCanhBaoAnNinh loai) { return ThongTinLoai(loai).BangSuKien; }

        /// <summary>Đổi khóa (vd "danh_nhau") sang loại; false nếu không phải loại cảnh báo an ninh được quản lý ở đây.</summary>
        public static bool TryLayLoai(string khoa, out LoaiCanhBaoAnNinh loai)
        {
            khoa = (khoa ?? "").Trim();
            foreach (ThongTinLoaiAnNinh t in dsLoaiAnNinh)
            {
                if (string.Equals(t.Khoa, khoa, StringComparison.OrdinalIgnoreCase)) { loai = t.Loai; return true; }
            }
            loai = default(LoaiCanhBaoAnNinh);
            return false;
        }

        /// <summary>
        /// Đọc configFile\features.json, mỗi tính năng / loại cảnh báo một dòng true (hiện) / false (ẩn).
        /// Schema dùng chung với Processing và Web, 12 khóa camelCase: face, plate, fireSmoke, crowd,
        /// restrictedArea, restrictedAreaFace, fight, weapon, fall, cameraTamper, personLeftPosition,
        /// personDetection. Reporting dùng face, plate, 5 khóa an ninh và personDetection; khóa còn lại bỏ qua. Thiếu khóa = hiện.
        /// Chưa có file thì tạo features.json chỉ bật plate và fireSmoke; file lỗi -> giữ mặc định (hiện hết).
        /// </summary>
        public static void LoadBaoCaoConfig()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "configFile", "features.json");
                // máy mới: tạo features.json chỉ bật biển số và khói cháy (giống file trong bộ cài), rồi đọc như thường
                if (!File.Exists(path))
                    JsonConfigFile.Save(path, new { face = false, plate = true, fireSmoke = true, crowd = false, restrictedArea = false, restrictedAreaFace = false, fight = false, weapon = false, fall = false, cameraTamper = false, personLeftPosition = false, personDetection = false });
                var cfg = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(path));

                Action<string, Action<bool>> flag = (key, set) =>
                {
                    var v = cfg[key];
                    if (v != null && v.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) set((bool)v);
                };
                flag("face", b => isCoKhuonMat = b);
                flag("plate", b => isCoBienSo = b);
                flag("personDetection", b => isCoNguoi = b);

                var map = new[]
                {
                    new KeyValuePair<string, LoaiCanhBaoAnNinh>("crowd", LoaiCanhBaoAnNinh.DamDong),
                    new KeyValuePair<string, LoaiCanhBaoAnNinh>("restrictedArea", LoaiCanhBaoAnNinh.VungCam),
                    new KeyValuePair<string, LoaiCanhBaoAnNinh>("fireSmoke", LoaiCanhBaoAnNinh.KhoiChay),
                    new KeyValuePair<string, LoaiCanhBaoAnNinh>("restrictedAreaFace", LoaiCanhBaoAnNinh.VungCamKM),
                    new KeyValuePair<string, LoaiCanhBaoAnNinh>("fight", LoaiCanhBaoAnNinh.DanhNhau)
                };
                if (map.Any(m => cfg[m.Key] != null))
                {
                    var ds = new List<LoaiCanhBaoAnNinh>();
                    foreach (var m in map)
                    {
                        bool on = true;
                        flag(m.Key, b => on = b);
                        if (on) ds.Add(m.Value);
                    }
                    loaiAnNinhHienThi = ds.ToArray();
                    isCoAnNinh = ds.Count > 0;   // tắt hết -> ẩn luôn menu báo cáo an ninh
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi LoadBaoCaoConfig", ex);
            }
        }
        /// <summary>Loại cảnh báo an ninh có đang được bật hiển thị không (null = bật tất cả).</summary>
        public static bool CoHienLoaiAnNinh(LoaiCanhBaoAnNinh loai)
        {
            return loaiAnNinhHienThi == null || Array.IndexOf(loaiAnNinhHienThi, loai) >= 0;
        }

        /// <summary>Theo chuỗi LoaiBaoCao của KetQuaObjectAI; chuỗi không phải loại an ninh quản lý ở đây -> false.</summary>
        public static bool CoHienLoaiAnNinh(string loaiBaoCao)
        {
            LoaiCanhBaoAnNinh loai;
            return TryLayLoai(loaiBaoCao, out loai) && CoHienLoaiAnNinh(loai);
        }

        /// <summary>
        /// Nạp combo "Loại báo cáo" với đủ mọi loại cảnh báo an ninh theo thứ tự enum (tên do form quyết định),
        /// rồi ẩn các loại đang tắt trong features.json. SelectedIndex vẫn là giá trị enum.
        /// </summary>
        public static void NapComboLoaiAnNinh(ComboLoc cbx, Func<LoaiCanhBaoAnNinh, string> tenHienThi)
        {
            var items = new List<object>();
            var an = new List<int>();
            foreach (ThongTinLoaiAnNinh t in dsLoaiAnNinh)
            {
                items.Add(tenHienThi(t.Loai));
                if (!CoHienLoaiAnNinh(t.Loai)) an.Add((int)t.Loai);
            }
            cbx.NapItem(items.ToArray());
            cbx.AnItem(an.ToArray());
        }

        /// <summary>
        /// Ẩn các item của combo đòi hỏi tính năng đang tắt. tinhNangCuaItem[i] = các tính năng item gốc thứ i hiển thị
        /// (vd KhuonMat | AnNinh cho "Khuôn mặt + An ninh"). Tính năng bật/tắt theo features.json.
        /// </summary>
        public static void LocComboTheoTinhNang(ComboLoc cbx, TinhNangBaoCao[] tinhNangCuaItem)
        {
            TinhNangBaoCao bat = 0;
            if (isCoKhuonMat) bat |= TinhNangBaoCao.KhuonMat;
            if (isCoBienSo) bat |= TinhNangBaoCao.BienSo;
            if (isCoAnNinh) bat |= TinhNangBaoCao.AnNinh;

            var an = new List<int>();
            for (int i = 0; i < tinhNangCuaItem.Length && i < cbx.Items.Count; i++)
                if ((tinhNangCuaItem[i] & ~bat) != 0) an.Add(i);
            cbx.AnItem(an.ToArray());
        }

        // Version hiển thị trên form About; dòng chỉ hiện khi about.txt có key version (giá trị có thể rỗng)
        public static string Version = "";

        // Các key about.txt còn lại của bộ key chuẩn dùng chung cho mọi project; bản AI không có dòng
        // hiển thị tương ứng trong form About nên chỉ nạp để sau này bổ sung, không ảnh hưởng chạy.
        public static string BuildDate = "";
        public static string Support = "";
        public static string LicenseInfo = "";
        public static string LicensePeriod = "";
        public static string Company = "";
        public static string MainFormTitle = "";
        public static string MadeIn = "";
        public static string Rights = "";

        // Có dòng tương ứng trong about.txt không: form About hiện dòng có key, thiếu key thì ẩn dòng đó
        public static bool coSystemName = false;
        public static bool coSystemDescription = false;
        public static bool coCopyright = false;
        public static bool coLicense = false;
        public static bool coVersion = false;
        public static bool coBuildDate = false;
        public static bool coSupport = false;
        public static bool coLicenseInfo = false;
        public static bool coLicensePeriod = false;
        public static bool coCompany = false;
        public static bool coMainFormTitle = false;
        public static bool coMadeIn = false;
        public static bool coRights = false;

        /// <summary>
        /// Nạp thông tin hiển thị (form About, màn đăng nhập, tiêu đề MainForm) và key bản quyền từ file about.txt cạnh exe.
        /// Mỗi dòng một trường "key=gia_tri" viết snake_case;
        /// Trường nào không có trong file thì cờ co* giữ false để form About ẩn dòng tương ứng.
        /// </summary>
        public static void LoadAbout()
        {
            try
            {
                string path = Application.StartupPath + "\\about.txt";
                if (!File.Exists(path)) return;

                foreach (string dong in File.ReadAllLines(path))
                {
                    string line = dong.Trim();
                    if (line.Length == 0) continue;
                    // dòng bắt đầu bằng # là ghi chú: coi như key đó không có trong file
                    if (line.StartsWith("#")) continue;

                    int vt = line.IndexOf('=');
                    if (vt < 0) continue;

                    string key = line.Substring(0, vt).Trim().ToLowerInvariant();
                    string value = line.Substring(vt + 1).Trim();

                    switch (key)
                    {
                        // key chuẩn trong about.txt viết snake_case.
        case "system_name":
                            SystemName = value;
                            coSystemName = true;
                            break;
                        case "system_description":
                            SystemDescription = value;
                            coSystemDescription = true;
                            break;
                        case "copyright":
                            copyright = value;
                            coCopyright = true;
                            break;
                        case "license_key":
                            License = value;
                            coLicense = true;
                            break;
                        case "version":
                            Version = value;
                            coVersion = true;
                            break;
                        case "build_date":
                            BuildDate = value;
                            coBuildDate = true;
                            break;
                        case "support":
                            Support = value;
                            coSupport = true;
                            break;
                        case "license_info":
                            LicenseInfo = value;
                            coLicenseInfo = true;
                            break;
                        case "license_period":
                            LicensePeriod = value;
                            coLicensePeriod = true;
                            break;
                        case "company":
                            Company = value;
                            coCompany = true;
                            break;
                        case "main_form_title":
                            MainFormTitle = value;
                            coMainFormTitle = true;
                            break;
                        case "made_in":
                            MadeIn = value;
                            coMadeIn = true;
                            break;
                        case "rights":
                            Rights = value;
                            coRights = true;
                            break;
                    }
                }
            }
            catch
            {
            }
        }
        public static string oemInfo = "";
        public static void LoadOEMInfo()
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\oeminfo.txt"))
                {
                    oemInfo = File.ReadAllText(Application.StartupPath + "\\oeminfo.txt").Trim();
                }

            }
            catch
            {
            }
        }
        public struct SilverSeaColors
        {
            public static Color Color_MainFormBackground = Color.FromArgb(51,53,71);
            public static Color Color_MainFormBackground2 = Color.FromArgb(70, 70, 70);
            public static Color Color_PanelTop = Color.FromArgb(0, 80, 160);
            public static Color Color_PanelLeft = Color.FromArgb(51, 51, 51);

            public static Color Color_LeftMenuButton = Color.FromArgb(50, 79, 159);
            public static Color Color_LeftSubMenuButton = Color.FromArgb(253, 138, 114);


            public static Color Color_MenuActive = Color.FromArgb(24, 161, 251);
            public static Color Color_SubMenuActive = Color.FromArgb(24, 161, 251);

            public static Color Color_FontMenuActive = Color.FromArgb(249, 88, 155);

        }
    }

    /// <summary>
    /// ComboBox có thể bỏ hẳn một số item khỏi danh sách hiển thị (không để lại khoảng trống) nhưng
    /// SelectedIndex vẫn trả/nhận chỉ số GỐC, nên logic cũ dựa theo chỉ số không bị ảnh hưởng.
    /// </summary>
    public class ComboLoc : ComboBox
    {
        private List<int> chiSoGoc;      // vị trí hiển thị -> chỉ số gốc (null = chưa lọc)

        /// <summary>Nạp lại toàn bộ item và xóa trạng thái lọc cũ (chỉ số gốc = vị trí trong mảng).</summary>
        public void NapItem(object[] items)
        {
            chiSoGoc = null;
            Items.Clear();
            Items.AddRange(items);
        }

        /// <summary>Ẩn các item có chỉ số gốc trong danh sách (gọi sau khi đã nạp Items).</summary>
        public void AnItem(int[] anIndex)
        {
            if (anIndex == null || anIndex.Length == 0) return;
            if (chiSoGoc != null) return; // đã lọc rồi
            List<int> giu = new List<int>();
            List<object> text = new List<object>();
            for (int i = 0; i < Items.Count; i++)
            {
                if (Array.IndexOf(anIndex, i) >= 0) continue;
                giu.Add(i);
                text.Add(Items[i]);
            }
            chiSoGoc = giu;
            Items.Clear();
            Items.AddRange(text.ToArray());
        }

        public new int SelectedIndex
        {
            get
            {
                int p = base.SelectedIndex;
                return (chiSoGoc == null || p < 0 || p >= chiSoGoc.Count) ? p : chiSoGoc[p];
            }
            set
            {
                if (chiSoGoc == null) { base.SelectedIndex = value; return; }
                int p = chiSoGoc.IndexOf(value);
                // chỉ số gốc đã bị ẩn -> chọn item hiển thị đầu tiên
                base.SelectedIndex = (p < 0 && value >= 0 && Items.Count > 0) ? 0 : p;
            }
        }
    }
}
