namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblNhanVien")]
    public partial class tblNhanVien
    {
        public long ID { get; set; }

        [StringLength(50)]
        public string MaDinhDanh { get; set; }

        [StringLength(200)]
        public string HoTen { get; set; }

        [StringLength(50)]
        public string NamSinh { get; set; }

        public int? GioiTinh { get; set; }

        [StringLength(50)]
        public string DienThoai { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(50)]
        public string MaSoNhanVien { get; set; }

        [StringLength(200)]
        public string ChucVu { get; set; }

        [StringLength(200)]
        public string PhongBan { get; set; }

        [StringLength(200)]
        public string DonVi { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        public string FileAnhKhuonMatChinh { get; set; }

        public string ThongTinKhuonMat { get; set; }

        public int? NguongChonTrackbarDoiChieu { get; set; }

        public int? GioiHanDiemDoiChieu { get; set; }

        public int? SoLanNhanDangLapLai { get; set; }

        public bool? KhongSoSanhSaiLech { get; set; }

        public bool? IsKhoaNhanVien { get; set; }

        public bool? IsGioiHanMoCua { get; set; }

        [StringLength(200)]
        public string ListIndexCameraMoCua { get; set; }

        public int? IDLichMoCua { get; set; }

        [StringLength(50)]
        public string ADAcount { get; set; }

        [StringLength(50)]
        public string BienSo { get; set; }

        [StringLength(200)]
        public string BietDanh { get; set; }

        [StringLength(200)]
        public string VuViec { get; set; }

        [StringLength(200)]
        public string Nhom { get; set; }

        public DateTime? NgayPhatLenhTruyTim { get; set; }

        [StringLength(200)]
        public string DonViTruyTim { get; set; }

        [StringLength(200)]
        public string LyDoTruyTim { get; set; }

        public string DonViCanCanhBao { get; set; }

        public int? BlackList { get; set; }

        [StringLength(200)]
        public string BlackListGroupName { get; set; }

        public int? WhiteList { get; set; }

        [StringLength(200)]
        public string WhiteListGroupName { get; set; }

        public int? Status { get; set; }

        public string Description { get; set; }
    }
}
