using System;
using System.Collections.Generic;
using System.Drawing;
using Nest;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Core.Live
{
    /// <summary>Đọc các cảnh báo biển số đã lưu trên Elasticsearch, dùng chung cho màn giám sát và bản đồ số.</summary>
    public static class PlateAlertLoader
    {
        /// <summary>Tối đa max cảnh báo (biển số đối chiếu thành công) kể từ from, mới nhất trước. Lỗi thì ghi log và trả danh sách rỗng.</summary>
        public static List<KetQuaObjectAI> Load(DateTime from, int max)
        {
            var result = new List<KetQuaObjectAI>();

            // biển số được lưu theo index tháng
            string tenBang = "tbleventbs_" + from.ToString("yyyy_MM");

            ISearchResponse<BienSoLuuES> response = AppState.configs.clientES.Search<BienSoLuuES>(s => s
                .Index(tenBang)
                .From(0)
                .Size(max)
                .Query(q => q
                    .Bool(b => b
                        .Must(
                            mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query("true")),
                            mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(from))
                        )
                    )
                )
                .Sort(srt => srt.Descending(p => p.EventDateTime))
            );

            if (!response.IsValid)
            {
                // đầu tháng chưa có xe nào thì index chưa tồn tại, dòng cảnh báo này là bình thường
                AppLog.Add(LogType.Warning, LogModule.App, "Không đọc được cảnh báo biển số từ", data: new { tenBang = tenBang, debugInformation = response.DebugInformation });
                return result;
            }

            foreach (IHit<BienSoLuuES> item in response.Hits)
            {
                try { result.Add(ToResult(item.Source)); }
                catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong Load", ex); }
            }
            return result;
        }

        static KetQuaObjectAI ToResult(BienSoLuuES bs)
        {
            KetQuaObjectAI kq = new KetQuaObjectAI();

            kq.IndexCam = bs.CamID;
            kq.TenCam = bs.ViTri;
            kq.KinhDo = bs.KinhDo.ToString();
            kq.ViDo = bs.ViDo.ToString();

            kq.BienSo = bs.PlateNumber;
            kq.EventDateTime = bs.EventDateTime;
            kq.IsDoiChieuOK = bs.IsDoiChieuThanhCong;
            kq.TenDoiTuong = string.IsNullOrEmpty(bs.HoTenDoiTuong) ? bs.PlateNumber : bs.HoTenDoiTuong;

            kq.FileAnhTrungKhop = "";
            kq.IdDoiTuong = bs.IDDoiTuong;
            kq.FileAnh = "";

            kq.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(bs.PathImageBienSo, bs.IPMay);
            kq.PathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(bs.PathImagePhuongTien, bs.IPMay);
            kq.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanh, bs.IPMay);
            kq.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanhVeHinh, bs.IPMay);

            kq.MauBien = bs.MauBien;
            kq.MauXe = bs.MauXe;
            kq.LoaiXe = bs.VehicleType;

            kq.IsMoCua = false;
            kq.DonViTruyTim = bs.DonVi;
            kq.GhiChuBienSoDen = bs.GhiChuDoiTuong;

            if (bs.RecPhuongTien != null && bs.RecPhuongTien.Length > 6 && bs.RecPhuongTien.Contains(";"))
            {
                string[] parts = bs.RecPhuongTien.Split(';');
                int x, y, w, h;
                if (parts.Length >= 4 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y)
                    && int.TryParse(parts[2], out w) && int.TryParse(parts[3], out h))
                    kq.RecPhuongTien = new Rectangle(x, y, w, h);
            }
            return kq;
        }
    }
}
