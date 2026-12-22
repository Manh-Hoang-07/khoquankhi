using System;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Forms.Main;

namespace STM_AnNinh.Forms.Employees
{
    /// <summary>
    /// Đăng ký một người từ ảnh khuôn mặt đã cắt sẵn (cùng luồng với nút thêm từ cảnh báo trong ThongTinKhuonMatKhac):
    /// mở frmChiTietNguoiCB có sẵn ảnh, lưu, nạp lại danh sách.
    /// </summary>
    public static class PersonRegistration
    {
        /// <param name="faceFile">Đường dẫn gốc của khuôn mặt (kèm file "KM.jpg" và "DacDiemAI").</param>
        public static bool Register(IWin32Window owner, string faceFile)
        {
            bool en = StaticPool.language == "en-US";
            if (AccessManager.currentUser == null)
            {
                new frmMessage { Message = en ? "You are not logged in yet" : "Bạn chưa đăng nhập" }.ShowDialog(owner);
                return false;
            }
            if (!AccessManager.currentUser.Has("employee.create"))
            {
                new frmMessage { Message = en ? "Your account is not authorized to do this" : "Tài khoản của bạn không được quyền thao tác này" }.ShowDialog(owner);
                return false;
            }

            try
            {
                using (var frm = new frmChiTietNguoiCB())
                {
                    frm.hienAnhDangKyNhanh(faceFile);
                    if (frm.ShowDialog(owner) != DialogResult.OK)
                        return false;
                    if (!EmployeeService.AddNhanVien(frm.ThongTinNhanVien))
                    {
                        MessageBox.Show(owner, en ? "Could not save the person." : "Không lưu được người.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                EmployeeService.LoadNhanviens();
                AppState.configs.UpdateCapNhapThongTin();
                AppLog.Add(LogType.Info, LogModule.UI, "Đã thêm người từ camera");
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong PersonRegistration.Register", ex);
                MessageBox.Show(owner, (en ? "Could not add the person: " : "Không thêm được người: ") + UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
