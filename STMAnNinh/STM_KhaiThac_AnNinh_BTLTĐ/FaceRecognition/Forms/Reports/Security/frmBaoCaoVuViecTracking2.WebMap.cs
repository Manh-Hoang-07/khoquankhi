using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Forms.Reports.Security
{
    // Hành trình trên trang bản đồ của máy chủ khi Tùy chọn chọn bản đồ offline; chọn Google Maps thì dùng GMap.
    public partial class frmBaoCaoVuViecTracking2
    {
        bool useWebMap;

        void InitWebMap()
        {
            useWebMap = MapView.UseOffline;
            if (!useWebMap) return;
            map.Visible = false;
            mapView.Visible = true;
            mapView.MarkerOpened += OpenTrackPoint;
        }

        /// <summary>Đánh số các điểm theo thứ tự thời gian; activeStt: dòng đang chọn trong bảng.</summary>
        void ShowWebTrack(string activeStt)
        {
            var points = new List<TrackPoint>();
            int active = -1;
            for (int i = 0; i < listDoiTuongChonTrackings.Count; i++)
            {
                var item = listDoiTuongChonTrackings[i];
                if (item.vido == 0 && item.kinhdo == 0) continue; // sự kiện không có tọa độ
                if (item.stt == activeStt) active = i;
                points.Add(new TrackPoint
                {
                    index = i,
                    number = i + 1,
                    lat = Convert.ToDouble(item.vido),
                    lng = Convert.ToDouble(item.kinhdo),
                    title = item.vitri,
                    detail = "Time: " + item.ngaygio.ToString("dd/MM/yyyy HH:mm:ss") + ", No: " + item.stt
                });
            }
            mapView.ShowTrack(points, active);
        }

        void OpenTrackPoint(int index)
        {
            try
            {
                if (index >= 0 && index < listDoiTuongChonTrackings.Count) OpenEvent(listDoiTuongChonTrackings[index]);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không mở được chi tiết sự kiện từ bản đồ", ex);
                MessageBox.Show(UserError.Text(ex));
            }
        }

        void OpenEvent(DoiTuongChonTracking item)
        {
            // điểm do truy vết tìm ra: mở đúng form chi tiết đã bấm truy vết, không kèm nút truy vết
            if (item.ketQua != null && item.loaiBaoCao == 1)
            {
                using (var frm = new ThongTinBienSo { AllowTrace = false, ObjectBS = item.ketQua }) frm.ShowDialog(this);
            }
            else if (item.ketQua != null)
            {
                using (var frm = new ThongTinKhuonMatGiong { AllowTrace = false, ObjectKM = item.ketQua }) frm.ShowDialog(this);
            }
            else if (item.loaiBaoCao == 0)
            {
                using (var frm = new ThongTinDoiTuongKhac())
                {
                    frm.IDEvent = item.idEvent;
                    frm.dtEvent = item.ngaygio;
                    frm.fileAnhAI = item.fileAnhGoc;
                    frm.loaiBaoCao = item.loaiBaoCao;
                    frm.ShowDialog(this);
                }
            }
            else if (item.loaiBaoCao == 1)
            {
                using (var frm = new ThongTinBienSo2())
                {
                    frm.thongtin = item.ngaygio.ToString("dd/MM/yyyy HH:mm:ss") + " " + item.vitri;
                    frm.loaiBaoCao = "bs";
                    frm.tenBang = item.tenbang;
                    frm.idElasticBienSo = item.idElasticBienSo;
                    frm.bienso = item.bienSo;
                    frm.vehicleImagePath = item.vehicleimagepath;
                    frm.ShowDialog(this);
                }
            }
        }
    }
}
