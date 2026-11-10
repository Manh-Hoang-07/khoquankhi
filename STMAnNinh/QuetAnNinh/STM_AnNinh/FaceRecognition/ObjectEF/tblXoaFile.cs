namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblXoaFile")]
    public partial class tblXoaFile
    {
        public long ID { get; set; }

        public DateTime? NgayGio { get; set; }

        public string DuongDan { get; set; }
    }
}
