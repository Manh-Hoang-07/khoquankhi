using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Main
{
    /// <summary>
    /// Lưới video trên màn hình chính dựng theo bố cục của máy xử lý (tbl_machine_layouts: số hàng × số cột).
    /// Ô đánh số theo cột (cột 0: ô 0..hàng-1, cột 1: tiếp theo...) để lưới 5 × 2 giữ đúng thứ tự như trước.
    /// Camera có display_slot vào đúng ô; camera chưa đặt ô xếp vào ô trống đầu tiên.
    /// </summary>
    public partial class MainForm
    {
        // các ô video, theo số thứ tự ô
        private readonly List<Panel> khungCameras = new List<Panel>();

        /// <summary>Số camera hiển thị tối đa = số ô của lưới.</summary>
        public static int maxCamera
        {
            get { return AppState.configs.SoOLuoiCamera; }
        }

        /// <summary>Bố cục trong cấu hình khác lưới đang dựng (cần ngắt camera rồi dựng lại).</summary>
        private bool LuoiCameraDaDoi()
        {
            return tableLLayoutPanelCam.RowCount != Math.Max(1, AppState.configs.soHangLuoiCamera)
                || tableLLayoutPanelCam.ColumnCount != Math.Max(1, AppState.configs.soCotLuoiCamera)
                || khungCameras.Count != AppState.configs.SoOLuoiCamera;
        }

        /// <summary>Dựng lại các ô theo bố cục. Chỉ gọi khi camera đã ngắt (các ô đang trống).</summary>
        private void DungLuoiCamera()
        {
            if (!LuoiCameraDaDoi())
                return;

            int soHang = Math.Max(1, AppState.configs.soHangLuoiCamera);
            int soCot = Math.Max(1, AppState.configs.soCotLuoiCamera);

            tableLLayoutPanelCam.SuspendLayout();
            try
            {
                foreach (Panel cu in khungCameras)
                    cu.Dispose();
                khungCameras.Clear();
                tableLLayoutPanelCam.Controls.Clear();

                tableLLayoutPanelCam.RowStyles.Clear();
                tableLLayoutPanelCam.ColumnStyles.Clear();
                tableLLayoutPanelCam.RowCount = soHang;
                tableLLayoutPanelCam.ColumnCount = soCot;
                for (int h = 0; h < soHang; h++)
                    tableLLayoutPanelCam.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / soHang));
                for (int c = 0; c < soCot; c++)
                    tableLLayoutPanelCam.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / soCot));

                for (int o = 0; o < soHang * soCot; o++)
                {
                    var khung = new Panel { Dock = DockStyle.Fill, Name = "panelCam" + (o + 1) };
                    khungCameras.Add(khung);
                    tableLLayoutPanelCam.Controls.Add(khung, o / soHang, o % soHang);
                }
            }
            finally
            {
                tableLLayoutPanelCam.ResumeLayout(true);
            }
            AppLog.Add(LogType.Info, LogModule.UI, "Dựng lưới video hàng x cột", data: new { soHang = soHang, soCot = soCot });
        }

        /// <summary>
        /// Ô của từng camera đang bật (-1 = không hiển thị). Ô cố định hợp lệ và chưa bị chiếm được ưu tiên,
        /// các camera còn lại lấp ô trống theo thứ tự camera.
        /// </summary>
        private int[] XepOCamera()
        {
            CameraList cams = AppState.configs.cameras;
            Dictionary<int, int> oCoDinh = AppState.configs.oHienThiCamera;
            int soO = khungCameras.Count;
            var ketQua = new int[cams.Count];
            var daDung = new bool[soO];

            for (int i = 0; i < cams.Count; i++)
            {
                ketQua[i] = -1;
                int o;
                if (cams[i].Enable && cams[i].ID > 0 && oCoDinh.TryGetValue(cams[i].ID, out o) && o >= 0 && o < soO && !daDung[o])
                {
                    ketQua[i] = o;
                    daDung[o] = true;
                }
            }

            int tiep = 0;
            for (int i = 0; i < cams.Count; i++)
            {
                if (!cams[i].Enable || ketQua[i] >= 0)
                    continue;
                while (tiep < soO && daDung[tiep])
                    tiep++;
                if (tiep >= soO)
                    break;
                ketQua[i] = tiep;
                daDung[tiep] = true;
            }
            return ketQua;
        }

        /// <summary>
        /// Chữ ký danh sách camera của máy (ID, bật, nguồn, loại, ô) để biết sau khi nạp lại từ CSDL có phải chạy lại camera không
        /// (vd. camera được chuyển sang / khỏi máy này ở danh mục máy xử lý).
        /// </summary>
        private static string ChuKyCamera()
        {
            var sb = new System.Text.StringBuilder();
            CameraList cams = AppState.configs.cameras;
            Dictionary<int, int> oCoDinh = AppState.configs.oHienThiCamera;
            for (int i = 0; i < cams.Count; i++)
            {
                int o;
                if (!oCoDinh.TryGetValue(cams[i].ID, out o)) o = -1;
                sb.Append(cams[i].ID).Append('|').Append(cams[i].Enable).Append('|').Append(cams[i].VideoSource)
                  .Append('|').Append(cams[i].CameraType).Append('|').Append(o).Append(';');
            }
            return sb.ToString();
        }

        /// <summary>Sau khi đổi bố cục (Tùy chọn): lưới khác số hàng/cột thì ngắt camera, dựng lại lưới, chạy lại.</summary>
        private void ApDungLuoiCameraNeuDoi()
        {
            if (!LuoiCameraDaDoi())
                return;
            StopCamera();
            StartCamera();
            BaoLoiCameraKhoiDong();
        }
    }
}
