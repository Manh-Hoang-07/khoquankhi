using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STM_AnNinh.Models.DoiTuong
{
    public class Vehicle
    {
       
        public int ID { get; set; }
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public string VehicleColor { get; set; }
        public string VehicleBrand { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleGroup { get; set; }
        public string VehicleDetailInfo { get; set; }

        public string OwnerCode { get; set; }
        public string OwnerName { get; set; }
        public DateTime OwnerBirthday { get; set; }
        public int OwnerSex { get; set; }
        public string OwnerPhone { get; set; }
        public string OwnerAddress { get; set; }
        public string OwnerGroup { get; set; }
        public string OwnerCompany { get; set; }
        public string OwnerDepartment { get; set; }
        public string OwnerDetailInfo { get; set; }
        public string Nhom { get; set; }
        public DateTime DatePhatLenhTruyTim { get; set; }
        public string DonViTruyTim { get; set; }
        public string LyDoTruyTim { get; set; }
        public string DonViCanCanhBao { get; set; }
        public int BlackList { get; set; }
        public string BlackListGroupName { get; set; }
        public int WhiteList { get; set; }
        public string WhiteListGroupName { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }


        private int soCuoi = 0; //lấy số cuối của biển số để tách riêng nhóm đối chiếu
        public int SoCuoi
        {
            get { return soCuoi; }
            set { soCuoi = value; }
        }

        // constructor
        public Vehicle()
        {
            ID = 0;
            PlateNumber = "";
            VehicleType = "";
            VehicleColor = "";
            VehicleBrand = "";
            VehicleModel = "";
            VehicleGroup = "";
            VehicleDetailInfo = "";
            OwnerCode = "";
            OwnerName = "";
            OwnerBirthday = new DateTime(1970, 1, 1);
            OwnerSex = 0;
            OwnerPhone = "";
            OwnerAddress = "";
            OwnerGroup = "";
            OwnerCompany = "";
            OwnerDepartment = "";
            OwnerDetailInfo = "";
            Nhom = "";
            DatePhatLenhTruyTim = DateTime.Now.Date;
            DonViTruyTim = "";
            LyDoTruyTim = "";
            DonViCanCanhBao = "";
            BlackList = 0;
            BlackListGroupName = "";
            WhiteList = 0;
            WhiteListGroupName = "";
            Status = 0; //0 là ds xe Đen, 1 là ds xe đặc biệt
            Description = "";
    }
    }
}
