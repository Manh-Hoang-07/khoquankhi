namespace STM_AnNinh
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblVehicle")]
    public partial class tblVehicle
    {
        public int ID { get; set; }

        [StringLength(50)]
        public string PlateNumber { get; set; }

        [StringLength(200)]
        public string VehicleType { get; set; }

        [StringLength(200)]
        public string VehicleColor { get; set; }

        [StringLength(200)]
        public string VehicleBrand { get; set; }

        [StringLength(200)]
        public string VehicleModel { get; set; }

        [StringLength(200)]
        public string VehicleGroup { get; set; }

        public string VehicleDetailInfo { get; set; }

        [StringLength(100)]
        public string OwnerCode { get; set; }

        [StringLength(200)]
        public string OwnerName { get; set; }

        public DateTime? OwnerBirthday { get; set; }

        public int? OwnerSex { get; set; }

        [StringLength(200)]
        public string OwnerPhone { get; set; }

        public string OwnerAddress { get; set; }

        [StringLength(200)]
        public string OwnerGroup { get; set; }

        [StringLength(200)]
        public string OwnerCompany { get; set; }

        [StringLength(200)]
        public string OwnerDepartment { get; set; }

        [StringLength(255)]
        public string OwnerDetailInfo { get; set; }

        [StringLength(200)]
        public string Nhom { get; set; }

        public DateTime? NgayPhatLenhTruyTim { get; set; }

        [StringLength(255)]
        public string DonViTruyTim { get; set; }

        [StringLength(255)]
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
