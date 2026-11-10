namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblLog")]
    public partial class tblLog
    {
        public int ID { get; set; }

        [StringLength(50)]
        public string IPMayTinh { get; set; }

        public DateTime? NgayGio { get; set; }

        [StringLength(50)]
        public string TenDangNhap { get; set; }

        [StringLength(100)]
        public string TenDayDu { get; set; }

        [StringLength(255)]
        public string MoTa { get; set; }

        [StringLength(255)]
        public string GhiChu { get; set; }
    }
}
