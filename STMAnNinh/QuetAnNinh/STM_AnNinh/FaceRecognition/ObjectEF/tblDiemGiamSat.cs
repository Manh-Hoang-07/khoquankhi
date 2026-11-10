namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblDiemGiamSat")]
    public partial class tblDiemGiamSat
    {
        public int ID { get; set; }

        public int? LoaiGiamSat { get; set; }

        [StringLength(255)]
        public string LoiGiamSat { get; set; }

        public int? MaSoDiemGS { get; set; }

        [StringLength(255)]
        public string MoTaDiemGS { get; set; }

        public int? MaSoHuongGS { get; set; }

        [StringLength(255)]
        public string MoTaHuongGS { get; set; }

        [StringLength(255)]
        public string ThanhPhoTinh { get; set; }

        [StringLength(255)]
        public string DonViQuanLy { get; set; }

        [StringLength(255)]
        public string TenMayBatViPham { get; set; }

        [StringLength(255)]
        public string GhiChu { get; set; }

        [StringLength(255)]
        public string IPDiemGiamSat { get; set; }

        [StringLength(255)]
        public string ThuMucLuuAnh { get; set; }

        [Column(TypeName = "image")]
        public byte[] AnhBanDo { get; set; }

        [StringLength(255)]
        public string ToaDoGPS { get; set; }

        public int? CoChuGPS { get; set; }

        [StringLength(50)]
        public string IPMayXuLy { get; set; }

        public int? DonViKhaiThac { get; set; }

        [StringLength(255)]
        public string TenTuyenDuong { get; set; }

        [StringLength(255)]
        public string TenTinhThanh { get; set; }

        [StringLength(255)]
        public string TenQuanHuyen { get; set; }

        [StringLength(255)]
        public string TenPhuongXa { get; set; }

        [StringLength(200)]
        public string DiaChiGPSGoogle { get; set; }

        [StringLength(50)]
        public string KinhDo { get; set; }

        [StringLength(50)]
        public string ViDo { get; set; }

        public int? GioiHanLuuLuong { get; set; }

        [StringLength(50)]
        public string IPMayVMS { get; set; }
    }
}
