using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace STM_KhaiThac_AnNinh
{
    public static class StaticPool
    {
        public static string language = "vi";
        public static string userCode = "";
        public static string activationKey = "";
        public static string productKey = "";
        public static bool isDemo = false;
        public static bool isMaster = false;
        public static string demoCode = "";
        public static bool isUSBKey = false;


        public static bool isRestartAppByError = false;

        public static string SystemName = "CMS-AIS_Client";
        public static string SystemDescription = "Phần mềm tích hợp, khai thác dữ liệu AI";
        public static string copyright = "Copyright © Silver Sea Software 2010 - 2025";
        public static string buildDate = "Buid Date: 12/11/2025";
        public static string Information = "Thông báo";
        public static string License = "";

        // Khai thác chỉ dùng biển số + khói cháy; muốn bật lại khuôn mặt thì đổi thành true
        public static bool isCoKhuonMat = false;

        // Các loại cảnh báo an ninh được HIỂN THỊ ở combo "Loại báo cáo" (chỉ về giao diện, logic theo chỉ số giữ nguyên).
        // Muốn hiện thêm loại nào thì thêm vào mảng; null = hiện tất cả.
        public static LoaiCanhBaoAnNinh[] loaiAnNinhHienThi = { LoaiCanhBaoAnNinh.KhoiChay };

        /// <summary>Chỉ hiện các loại trong danh sách; item còn lại bị ẩn về mặt hiển thị (vẫn giữ chỉ số): cao 0, không chọn được.</summary>
        public static void LocItemCombo(ComboLoc cbx, LoaiCanhBaoAnNinh[] loaiHienThi)
        {
            if (loaiHienThi == null) return;
            var anList = new List<int>();
            for (int i = 0; i < cbx.Items.Count; i++)
                if (Array.IndexOf(loaiHienThi, (LoaiCanhBaoAnNinh)i) < 0) anList.Add(i);
            AnItemTheoChiSo(cbx, anList.ToArray());
        }

        /// <summary>Loại cảnh báo an ninh (chuỗi LoaiBaoCao của KetQuaObjectAI) có đang được hiển thị không.</summary>
        public static bool CoHienLoaiAnNinh(string loaiBaoCao)
        {
            LoaiCanhBaoAnNinh loai;
            switch (loaiBaoCao)
            {
                case "dam_dong": loai = LoaiCanhBaoAnNinh.DamDong; break;
                case "vung_cam": loai = LoaiCanhBaoAnNinh.VungCam; break;
                case "vung_cam_km": loai = LoaiCanhBaoAnNinh.Nga; break;
                case "khoi_chay": loai = LoaiCanhBaoAnNinh.KhoiChay; break;
                default: return false;
            }
            return loaiAnNinhHienThi == null || Array.IndexOf(loaiAnNinhHienThi, loai) >= 0;
        }

        /// <summary>Ẩn các item combo theo chỉ số (chỉ về hiển thị, vẫn giữ chỉ số): cao 0, không chọn được.</summary>
        public static void AnItemTheoChiSo(ComboLoc cbx, int[] anIndex)
        {
            cbx.AnItem(anIndex);
        }
        public static bool isCoBienSo = true;
        public static bool isCoAnNinh = true;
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
            //0, 79, 159 //31,31,31
            //public static Color Color_PanelTop = Color.FromArgb(0, 79, 159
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
