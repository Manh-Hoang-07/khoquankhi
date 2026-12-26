
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Data.Connection;
using STM_KhaiThac_AnNinh.Models.Users;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Core.Services
{
    /// <summary>Nhân viên/đối tượng, điểm giám sát, lịch mở cửa, xe.</summary>
    public static class VehicleService
    {
        public static VehicleCollection vehicles = new VehicleCollection();

        static Repositories Repo { get { return AppState.configs.Repo; } }
        static AppDatabase Database { get { return AppState.Database; } }

        #region vehicle
        // load vehicle, danh sách đen, đặc biệt
        public static void LoadVehicle()
        {
            try
            {
                vehicles.Clear();
                DataTable table = Repo.Vehicles.GetActiveTable();
                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            for (int i = 0; i < numRows; i++)
                            {
                                DataRow dtr = table.Rows[i];
                                Vehicle vehicle = new Vehicle();

                                vehicle.ID = Convert.ToInt32(dtr["id"].ToString());
                                vehicle.PlateNumber = dtr["plate_number"].ToString();

                                vehicle.VehicleType = dtr["vehicle_type"].ToString();
                                vehicle.VehicleColor = dtr["vehicle_color"].ToString();
                                vehicle.VehicleBrand = dtr["vehicle_brand"].ToString();
                                vehicle.VehicleModel = dtr["vehicle_model"].ToString();
                                vehicle.VehicleGroup = dtr["vehicle_group"].ToString();
                                vehicle.VehicleDetailInfo = dtr["vehicle_detail_info"].ToString();

                                vehicle.OwnerCode = dtr["owner_code"].ToString();
                                vehicle.OwnerName = dtr["owner_name"].ToString();


                                vehicle.OwnerBirthday = new DateTime (1970,1,1);
                                if (!string.IsNullOrEmpty(dtr["owner_birthday"].ToString()))
                                {
                                    vehicle.OwnerBirthday = Convert.ToDateTime(dtr["owner_birthday"].ToString());
                                }
                                    
                                    
                                if (dtr["owner_gender"].ToString() != null && dtr["owner_gender"].ToString() != "")
                                {
                                    vehicle.OwnerSex = Convert.ToInt16(dtr["owner_gender"].ToString());
                                }
                                vehicle.OwnerPhone = dtr["owner_phone"].ToString();
                                vehicle.OwnerAddress = dtr["owner_address"].ToString();
                                vehicle.OwnerGroup = dtr["owner_group"].ToString();
                                vehicle.OwnerCompany = dtr["owner_company"].ToString();
                                vehicle.OwnerDepartment = dtr["owner_department"].ToString();
                                vehicle.OwnerDetailInfo = dtr["owner_detail_info"].ToString();
                                vehicle.Nhom = dtr["group_name"].ToString();
                                vehicle.DatePhatLenhTruyTim = Convert.ToDateTime(dtr["wanted_order_date"].ToString());
                                vehicle.DonViTruyTim = dtr["wanted_unit"].ToString();
                                vehicle.LyDoTruyTim = dtr["wanted_reason"].ToString();
                                vehicle.DonViCanCanhBao = dtr["alert_unit"].ToString();

                                if (dtr["is_blacklist"].ToString() != null && dtr["is_blacklist"].ToString() != "")
                                {
                                    vehicle.BlackList = Convert.ToInt16(dtr["is_blacklist"].ToString());
                                }
                                vehicle.BlackListGroupName = dtr["blacklist_group_name"].ToString();

                                if (dtr["is_whitelist"].ToString() != null && dtr["is_whitelist"].ToString() != "")
                                {
                                    vehicle.WhiteList = Convert.ToInt16(dtr["is_whitelist"].ToString());
                                }
                                vehicle.WhiteListGroupName = dtr["whitelist_group_name"].ToString();

                                if (dtr["status"].ToString() != null && dtr["status"].ToString() != "") 
                                { 
                                    vehicle.Status = Convert.ToInt16(dtr["status"].ToString()); 
                                }
                                vehicle.Description = dtr["description"].ToString();

                                vehicles.Add(vehicle);
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorReporter.Report(Lang.T("Lỗi truy cập CSDL/LoadVehicle(): ") + UserError.Text(ex));
                            AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong LoadVehicle", ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table User", ex);
            }
        }

        // add vehicle
        public static bool AddVehicle(string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo, 
            string ownerCode, string ownerName, DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
            string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description)
        {


            try
            {
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.create", mota, target: plateNumber, detail: new { list = "black" });
                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.create", mota, target: plateNumber, detail: new { list = "special" });
                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Database.Try(() => Repo.Vehicles.Insert(vRec) > 0))
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddVehicle", ex);
                return false;
            }
        }
        public static bool AddVehicle(Vehicle vehicle)
        {
            try
            {

                string plateNumber = vehicle.PlateNumber;
                string vehicleType = vehicle.VehicleType;
                string vehicleColor = vehicle.VehicleColor;
                string vehicleBrand = vehicle.VehicleBrand;
                string vehicleModel = vehicle.VehicleModel;
                string vehicleGroup = vehicle.VehicleGroup;
                string vehicleDetailInfo = vehicle.VehicleDetailInfo;
                string ownerCode = vehicle.OwnerCode;
                string ownerName = vehicle.OwnerName;
                DateTime ownerBirthday = vehicle.OwnerBirthday;
                int ownerSex = vehicle.OwnerSex;
                string ownerPhone = vehicle.OwnerPhone;
                string ownerAddress = vehicle.OwnerAddress;
                string ownerGroup = vehicle.OwnerGroup;
                string ownerCompany = vehicle.OwnerCompany;
                string ownerDepartment = vehicle.OwnerDepartment;
                string ownerDetailInfo = vehicle.OwnerDetailInfo;
                string nhom = vehicle.Nhom;
                DateTime ngayPhatLenhTruyTim = vehicle.DatePhatLenhTruyTim;
                string donViTruyTim = vehicle.DonViTruyTim;
                string lyDoTruyTim = vehicle.LyDoTruyTim;
                string donViCanCanhBao = vehicle.DonViCanCanhBao;
                int blackList = vehicle.BlackList;
                string blackListGroupName = vehicle.BlackListGroupName;
                int whiteList = vehicle.WhiteList;
                string whiteListGroupName = vehicle.WhiteListGroupName;
                int status = vehicle.Status;
                string description = vehicle.Description;

                
                if (status == 0)
                {
                    string mota = "thêm biển số đen " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.create", mota, target: plateNumber, detail: new { list = "black" });

                }
                else
                {
                    string mota = "thêm biển số đặc biệt " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.create", mota, target: plateNumber, detail: new { list = "special" });

                }
                var vRec = RepoMap.Vehicle(0, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Database.Try(() => Repo.Vehicles.Insert(vRec) > 0))
                {

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong AddVehicle", ex);
                return false;
            }
        }

        // edit vehicle
        public static bool EditVehicle(Vehicle currentVehicle,
                                string plateNumber, string vehicleType, string vehicleColor, string vehicleBrand, string vehicleModel, string vehicleGroup, string vehicleDetailInfo,
                                string ownerCode, string ownerName,DateTime ownerBirthday, int ownerSex, string ownerPhone, string ownerAddress, string ownerGroup, string ownerCompany, string ownerDepartment, string ownerDetailInfo,
                                string nhom, DateTime ngayPhatLenhTruyTim, string donViTruyTim, string lyDoTruyTim, string donViCanCanhBao, int blackList, string blackListGroupName, int whiteList, string whiteListGroupName, int status, string description
                                )
        {
            try
            {
                if (status == 0)
                {
                    string mota = "sửa biển số đen " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.update", mota, target: plateNumber, detail: new { list = "black" });

                }
                else
                {
                    string mota = "sửa biển số đặc biệt " + plateNumber;
                    ActivityLog.Record("vehicle", "vehicle.update", mota, target: plateNumber, detail: new { list = "special" });

                }

                var vRec = RepoMap.Vehicle(currentVehicle.ID, plateNumber, vehicleType, vehicleColor, vehicleBrand, vehicleModel, vehicleGroup, vehicleDetailInfo, ownerCode, ownerName, ownerBirthday, ownerSex, ownerPhone, ownerAddress, ownerGroup, ownerCompany, ownerDepartment, ownerDetailInfo, nhom, ngayPhatLenhTruyTim, donViTruyTim, lyDoTruyTim, donViCanCanhBao, blackList, blackListGroupName, whiteList, whiteListGroupName, status, description);
                if (Database.Try(() => Repo.Vehicles.Update(vRec)))
                {
                    currentVehicle.PlateNumber = plateNumber ;

                    currentVehicle.VehicleType = vehicleType ;
                    currentVehicle.VehicleColor = vehicleColor;
                    currentVehicle.VehicleBrand = vehicleBrand ;
                    currentVehicle.VehicleModel = vehicleModel ;
                    currentVehicle.VehicleGroup = vehicleGroup ;
                    currentVehicle.VehicleDetailInfo =  vehicleDetailInfo ;

                    currentVehicle.OwnerCode =  ownerCode  ;
                    currentVehicle.OwnerName =  ownerName  ;
                    currentVehicle.OwnerBirthday = ownerBirthday;
                    currentVehicle.OwnerSex = ownerSex;
                    currentVehicle.OwnerPhone =  ownerPhone ;
                    currentVehicle.OwnerAddress =  ownerAddress  ;
                    currentVehicle.OwnerGroup =  ownerGroup  ;
                    currentVehicle.OwnerCompany =  ownerCompany  ;
                    currentVehicle.OwnerDepartment =  ownerDepartment  ;
                    currentVehicle.OwnerDetailInfo =  ownerDetailInfo  ;

                    currentVehicle.Nhom = nhom;
                    currentVehicle.DatePhatLenhTruyTim =  ngayPhatLenhTruyTim  ;
                    currentVehicle.DonViTruyTim =  donViTruyTim ;
                    currentVehicle.LyDoTruyTim =  lyDoTruyTim ;
                    currentVehicle.DonViCanCanhBao = donViCanCanhBao;

                    currentVehicle.BlackList =  blackList  ;
                    currentVehicle.BlackListGroupName = blackListGroupName ;
                    currentVehicle.WhiteList =  whiteList ;
                    currentVehicle.WhiteListGroupName =  whiteListGroupName ;

                    currentVehicle.Status =  status ;
                    currentVehicle.Description = description;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong EditVehicle", ex);
                return false;
            }
        }

        // delete vehicle
        public static bool DeleteVehicle(Vehicle vehicle)
        {
            try
            {
                if (vehicle.Status == 0)
                {
                    string mota = "xóa biển số đen " + vehicle.PlateNumber;
                    ActivityLog.Record("vehicle", "vehicle.delete", mota, target: vehicle.PlateNumber, detail: new { list = "black" });

                }
                else
                {
                    string mota = "xóa biển số đặc biệt " + vehicle.PlateNumber;
                    ActivityLog.Record("vehicle", "vehicle.delete", mota, target: vehicle.PlateNumber, detail: new { list = "special" });

                }


                if (Database.Try(() => Repo.Vehicles.Delete(vehicle.ID)))
                {
                    vehicles.Remove(vehicle);

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.App, "Error while loading and diplay table User", ex);
                return false;
            }
        }


        #endregion


        #region delete check in event
        // xóa sự kiện vào
        #endregion
    }
}
