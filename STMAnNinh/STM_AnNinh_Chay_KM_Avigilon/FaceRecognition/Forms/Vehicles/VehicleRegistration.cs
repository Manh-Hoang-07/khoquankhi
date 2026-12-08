using System;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;

namespace STM_AnNinh.Forms.Vehicles
{
    /// <summary>
    /// Đăng ký một biển số vào danh sách xe đen / xe đặc biệt (cùng luồng với nút Thêm của frmDanhSachXeCB và
    /// nút thêm từ cảnh báo trong ThongTinBienSo): mở frmChiTietXeCB điền sẵn, kiểm tra trùng, lưu, nạp lại danh sách xe.
    /// </summary>
    public static class VehicleRegistration
    {
        /// <summary>true nếu đã thêm được xe.</summary>
        public static bool Register(IWin32Window owner, string plate, string vehicleType, string vehicleColor, bool blackList)
        {
            bool en = StaticPool.language == "en-US";
            if (AppState.configs.currentUser == null)
            {
                new frmMessage { Message = en ? "You are not logged in yet" : "Bạn chưa đăng nhập" }.ShowDialog(owner);
                return false;
            }
            if (!AppState.configs.currentUser.Has("employee.create"))
            {
                new frmMessage { Message = en ? "Your account is not authorized to do this" : "Tài khoản của bạn không được quyền thao tác này" }.ShowDialog(owner);
                return false;
            }

            try
            {
                var frm = new frmChiTietXeCB
                {
                    PlateNumber = plate ?? "",
                    VehicleType = vehicleType ?? "",
                    VehicleColor = vehicleColor ?? "",
                    IsXeBienSoDen = blackList
                };
                while (frm.ShowDialog(owner) == DialogResult.OK)
                {
                    Vehicle existing = AppState.configs.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);
                    if (existing != null)
                    {
                        string msg = existing.Status == 0
                            ? (en ? "This license plate already exists on the black vehicle list.\nPlease enter another license plate." : "Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác.")
                            : (en ? "This license plate already exists in the special vehicle list.\nPlease enter another license plate." : "Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác.");
                        MessageBox.Show(owner, msg, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    if (!AppState.configs.AddVehicle(frm.PlateNumber, frm.VehicleType, frm.VehicleColor, frm.VehicleBrand, frm.VehicleModel,
                                                     frm.VehicleGroup, frm.VehicleDetailInfo,
                                                     frm.OwnerCode, frm.OwnerName, frm.OwnerBirthday, frm.OwnerSex, frm.OwnerPhone,
                                                     frm.OwnerAddress, frm.OwnerGroup, frm.OwnerCompany, frm.OwnerDepartment, frm.OwnerDetailInfo,
                                                     frm.Nhom, frm.DatePhatLenhTim, frm.DonViTruyTim, frm.LyDoTruyTim, frm.DonViCanCanhBao,
                                                     frm.BlackList, frm.BlackListGroupName, frm.WhiteList, frm.WhiteListGroupName,
                                                     frm.Status, frm.Description))
                    {
                        MessageBox.Show(owner, en ? "Could not save the vehicle." : "Không lưu được xe.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    AppState.configs.LoadVehicle();
                    Configuration.logger.Information((blackList ? "Them bien so den: " : "Them bien so dac biet: ") + frm.PlateNumber + " (tu bao cao)");
                    MessageBox.Show(owner, (en ? "Registered plate " : "Đã đăng ký biển số ") + frm.PlateNumber, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show(owner, (en ? "Could not add the vehicle: " : "Không thêm được xe: ") + ex.Message, StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return false;
        }
    }
}
