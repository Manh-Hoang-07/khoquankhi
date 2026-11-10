namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblDoiTuong")]
    public partial class tblDoiTuong
    {
        public long ID { get; set; }

        [StringLength(50)]
        public string HoTenDoiTuong { get; set; }

        [StringLength(50)]
        public string BienSo { get; set; }

        public int? GioiTinhDoiTuong { get; set; }

        [StringLength(200)]
        public string DiaChiDoiTuong { get; set; }

        [StringLength(200)]
        public string GhiChuDoiTuong { get; set; }

        [StringLength(50)]
        public string CanBoLienHe { get; set; }

        [StringLength(200)]
        public string ChucVu { get; set; }

        [StringLength(200)]
        public string DonVi { get; set; }

        [StringLength(50)]
        public string DienThoai { get; set; }

        public int? GioiHanDiemDoiChieu { get; set; }

        public int? SoLanNhanDangLapLai { get; set; }

        public string FileAnhKhuonMatChinh { get; set; }

        public string ThongTinKhuonMat { get; set; }
    }
}
