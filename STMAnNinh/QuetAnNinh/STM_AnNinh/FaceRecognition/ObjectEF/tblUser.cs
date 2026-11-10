namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblUser")]
    public partial class tblUser
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Logins { get; set; }

        [StringLength(50)]
        public string Passwords { get; set; }

        public int? IDNhomUser { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public bool? QuanLyNguoiDung { get; set; }

        public bool? CauHinhHeThong { get; set; }

        public bool? BaoCaoLog { get; set; }

        public bool? BaoCaoThongKe { get; set; }

        public bool? BaoCaoWeb { get; set; }

        [StringLength(100)]
        public string QuanLyNhanVien { get; set; }

        [StringLength(100)]
        public string BCSuKien { get; set; }

        [StringLength(100)]
        public string BCAnhThumbnail { get; set; }

        [StringLength(100)]
        public string BCDoiChieu { get; set; }

        [StringLength(50)]
        public string LoginWeb { get; set; }

        [StringLength(50)]
        public string PasswordWeb { get; set; }
    }
}
