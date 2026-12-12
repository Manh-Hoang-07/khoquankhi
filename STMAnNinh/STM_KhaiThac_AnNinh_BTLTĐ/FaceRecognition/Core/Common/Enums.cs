using Nest;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_KhaiThac_AnNinh.Core.Common
{
    /// <summary>
    /// Loại cảnh báo an ninh = chỉ số item của combo "Loại báo cáo" (frmBCAnNinh, frmBCAnNinhAnh),
    /// do <see cref="StaticPool.NapComboLoaiAnNinh"/> nạp theo đúng thứ tự enum. Khóa chuỗi và bảng sự kiện: <see cref="StaticPool.dsLoaiAnNinh"/>.
    /// </summary>
    public enum LoaiCanhBaoAnNinh
    {
        DamDong = 0,    // "dam_dong"    Cảnh báo đám đông
        VungCam = 1,    // "vung_cam"    Xâm nhập vùng cấm
        KhoiChay = 2,   // "khoi_chay"   Cảnh báo khói/cháy
        VungCamKM = 3,  // "vung_cam_km" Vùng cấm (khuôn mặt)
        DanhNhau = 4    // "danh_nhau"   Cảnh báo đánh nhau
    }

    /// <summary>Nhóm báo cáo bật/tắt trong features.json (dùng để lọc combo "Loại hiển thị").</summary>
    [Flags]
    public enum TinhNangBaoCao
    {
        KhuonMat = 1,
        BienSo = 2,
        AnNinh = 4
    }

    public enum LaneDirectionType
    {
        IN = 0,
        OUT = 1
    }
}
