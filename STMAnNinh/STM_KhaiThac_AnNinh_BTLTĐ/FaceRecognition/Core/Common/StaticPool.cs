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

        public static string SystemName = "CMS-AIS_Client";
        static string systemDescription = "Phần mềm tích hợp, khai thác dữ liệu AI";
        public static string SystemDescription { get { return Lang.T(systemDescription); } set { systemDescription = value; } }
        public static string copyright = "Copyright © Silver Sea Software 2010 - 2026";
        public static string buildDate = "Buid Date: 03/12/2026";
        public static string Information = "Thông báo";
        public static string License = "";

        // Bật/tắt các nhóm báo cáo và loại cảnh báo an ninh: cấu hình trong file configFile\features.json
        // (xem LoadBaoCaoConfig). Mặc định BẬT HẾT khi không có file / file lỗi / thiếu khóa;
        // muốn tắt thì chỉnh trong features.json (phần mềm tự tạo file này nếu chưa có).
        public static bool isCoKhuonMat = true;
        public static bool isCoBienSo = true;
        public static bool isCoAnNinh = true;

        // Các loại cảnh báo an ninh được HIỂN THỊ ở combo "Loại báo cáo". null = hiện tất cả.
        public static LoaiCanhBaoAnNinh[] loaiAnNinhHienThi = null;

        /// <summary>Một loại cảnh báo an ninh: khóa (baocao.json, KetQuaObjectAI.LoaiBaoCao) và bảng sự kiện tương ứng.</summary>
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
        /// Đọc configFile\features.json, mỗi tính năng / loại cảnh báo một dòng true (hiện) / false (ẩn):
        /// face, plate, fireSmoke, crowd, restrictedArea, restrictedAreaFace, fight. Thiếu khóa = hiện.
        /// Vẫn đọc được file cũ baocao.json (khóa khuonMat, bienSo, anNinh...) nếu chưa có features.json.
        /// Không có file nào thì tạo features.json bật hết (máy mới cài); file lỗi -> giữ mặc định (hiện hết).
        /// </summary>
        public static void LoadBaoCaoConfig()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "configFile", "features.json");
                bool legacy = false;
                string old = Path.Combine(Application.StartupPath, "configFile", "baocao.json");
                if (!File.Exists(path))
                {
                    string oldRoot = Path.Combine(Application.StartupPath, "baocao.json");
                    if (!File.Exists(old) && !File.Exists(oldRoot))
                    {
                        // máy mới: tạo features.json bật hết (đúng như mặc định) để có sẵn file mà sửa
                        JsonConfigFile.Save(path, new { face = true, plate = true, fireSmoke = true, crowd = true, restrictedArea = true, restrictedAreaFace = true, fight = true });
                        return;
                    }
                    path = File.Exists(old) ? old : oldRoot;   // file cũ
                    legacy = true;
                }
                var cfg = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(path));

                Action<string, Action<bool>> flag = (key, set) =>
                {
                    var v = cfg[key];
                    if (v != null && v.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) set((bool)v);
                };
                flag(legacy ? "khuonMat" : "face", b => isCoKhuonMat = b);
                flag(legacy ? "bienSo" : "plate", b => isCoBienSo = b);

                // kiểu cũ: "anNinh": true/false/"all"/["khoi_chay", ...]
                var an = cfg["anNinh"];
                if (an != null)
                {
                    if (an.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) { isCoAnNinh = (bool)an; loaiAnNinhHienThi = null; }
                    else if (an.Type == Newtonsoft.Json.Linq.JTokenType.String && string.Equals((string)an, "all", StringComparison.OrdinalIgnoreCase)) { isCoAnNinh = true; loaiAnNinhHienThi = null; }
                    else if (an.Type == Newtonsoft.Json.Linq.JTokenType.Array)
                    {
                        var ds = new List<LoaiCanhBaoAnNinh>();
                        foreach (var t in an)
                        {
                            LoaiCanhBaoAnNinh loai;
                            if (TryLayLoai((string)t, out loai)) { if (!ds.Contains(loai)) ds.Add(loai); }
                            else SaveToLogFile("LoadBaoCaoConfig: bỏ qua loại an ninh không nhận ra '" + (string)t + "'");
                        }
                        loaiAnNinhHienThi = ds.ToArray();
                        isCoAnNinh = ds.Count > 0;
                    }
                    return;
                }

                // kiểu mới: mỗi loại một dòng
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
                SaveToLogFile("LoadBaoCaoConfig: " + ex.Message);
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
        /// rồi ẩn các loại đang tắt trong baocao.json. SelectedIndex vẫn là giá trị enum.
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
        /// (vd KhuonMat | AnNinh cho "Khuôn mặt + An ninh"). Tính năng bật/tắt theo baocao.json.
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

        //Save event
        public static void SaveToLogFile(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\LogFile_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                using (StreamWriter writer = new StreamWriter(pathFile, true))
                { //false means: textfile is overwritten
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {

            }
        }

        //Save event
        public static void SaveToLogFile_AppUnhandle(string logEvent)
        {
            try
            {
                string pathFile = Path.GetDirectoryName(Application.ExecutablePath);
                pathFile += @"\logs\AppUnhandle_" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                using (StreamWriter writer = new StreamWriter(pathFile, true))
                { //false means: textfile is overwritten
                    writer.WriteLine();
                    writer.Write("Date: " + DateTime.Now.ToString("dd/MM/yyyy") + " - " + "Time: " + DateTime.Now.ToString("HH:mm:ss") + " - " + "Message: " + logEvent);
                    writer.WriteLine();
                }
            }
            catch
            {

            }
        }

        public static void LoadLicense()
        {
            try
            {
                if (File.Exists(Application.StartupPath + "\\licenses.txt"))
                {
                    string info = File.ReadAllText(Application.StartupPath + "\\licenses.txt").Trim();
                    string[] strings = info.Split(';');
                    if (strings.Length == 2)
                    {
                        SystemDescription = strings[0];
                        License = strings[1];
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
