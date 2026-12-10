#region Using 
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using RestSharp;
using ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Controls;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Setup;
using STM_AnNinh.Forms.Records;
using STM_AnNinh.Forms.Admin;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Models.Users;

#endregion

namespace STM_AnNinh.Forms.Main
{
    public partial class MainForm
    {
        #region menu
        #region Hethong
        #region exit
        private void miExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region system configuration
        private void miConfiguration_Click(object sender, EventArgs e)
        {
            MoThietLapHeThong();
        }

        // Camera vẫn chạy khi mở form cấu hình; form chỉ yêu cầu ngắt khi người dùng bắt đầu chỉnh sửa,
        // và chỉ khi đã ngắt thì mới khởi động lại sau khi đóng form
        // đang mở form thiết lập camera: nạp lại cấu hình nền không tự chạy lại camera (form tự chạy lại khi đóng)
        private bool dangMoThietLapCamera;

        private void MoThietLapHeThong()
        {
            bool daDungCamera = false;
            int? mayXuLyMoi = null;
            StopMqttClient();
            dangMoThietLapCamera = true;

            try
            {
                using (frmSystemConfiguration frm = new frmSystemConfiguration())
                {
                    frm.YeuCauDungCamera = delegate
                    {
                        if (daDungCamera) return;
                        daDungCamera = true;
                        StopCamera();
                    };
                    frm.SuaMotCamera = SuaMotCamera;
                    frm.ShowDialog(this);
                    mayXuLyMoi = frm.MayXuLyMoi;
                }
            }
            catch (Exception ex)
            {
                // lỗi khi mở form cấu hình: ghi log và báo để không bị "bấm không thấy gì"
                Configuration.logger.Error("Mở form cấu hình hệ thống lỗi: " + ex.ToString());
                MessageBox.Show("Không mở được form cấu hình hệ thống:\r\n" + ex.ToString(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangMoThietLapCamera = false;
                // đã đổi máy xử lý: khởi động lại để nạp camera của máy mới (không chạy lại camera của máy cũ)
                if (mayXuLyMoi.HasValue &&
                    MessageBox.Show(this, "Đã đổi máy xử lý của máy tính này sang máy " + mayXuLyMoi.Value + ".\nKhởi động lại phần mềm ngay?",
                        "Đổi máy xử lý", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Restart();
                }
                else
                {
                    if (daDungCamera)
                        StartCamera();
                    StartMqttClient();
                    if (daDungCamera)
                        BaoLoiCameraKhoiDong();
                }
            }
        }
        #endregion

        #region cấu hình CSDL / máy xử lý
        private void miKetNoiCSDL_Click(object sender, EventArgs e)
        {
            MoCauHinhCSDL();
        }

        private void icbHT_KetNoiCSDL_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            MoCauHinhCSDL();
        }

        private void miMayXuLy_Click(object sender, EventArgs e)
        {
            MoDanhMucMayXuLy();
        }

        private void icbHT_MayXuLy_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            MoDanhMucMayXuLy();
        }

        // Camera vẫn chạy trong lúc mở form; form chỉ ghi connection.json khi bấm Lưu.
        // Đổi máy chủ / CSDL / máy xử lý thì phải khởi động lại mới dùng cấu hình mới.
        private void MoCauHinhCSDL()
        {
            ConnectionConfig cfg = DatabaseBootstrap.Current;
            if (cfg == null) return;

            bool doiKetNoi;
            ConnectionConfig moi;
            using (var frm = new frmKetNoiCSDL(cfg, null, false))
            {
                if (frm.ShowDialog(this) != DialogResult.OK)
                    return;
                doiKetNoi = frm.ConnectionChanged;
                moi = frm.Config;
            }

            if (!doiKetNoi)
            {
                DatabaseBootstrap.UpdateCurrent(moi);
                Configuration.logger.Information("Đã lưu cấu hình CSDL (không đổi kết nối)");
                MessageBox.Show(this, "Đã lưu cấu hình.\nThông số nhận dạng và ElasticSearch áp dụng đầy đủ sau khi khởi động lại phần mềm.",
                    "Cấu hình CSDL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Configuration.logger.Information("Đã đổi kết nối CSDL / máy xử lý: " + moi.Host + ":" + moi.Port + "/" + moi.Database + ", máy " + moi.MachineId);
            if (MessageBox.Show(this, "Đã lưu cấu hình kết nối mới.\nPhần mềm cần khởi động lại để dùng CSDL / máy xử lý mới.\n\nKhởi động lại ngay?",
                    "Cấu hình CSDL", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void MoDanhMucMayXuLy()
        {
            try
            {
                using (var frm = new frmMayXuLy())
                    frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Mở danh mục máy xử lý lỗi: " + ex);
                MessageBox.Show(this, "Không mở được danh mục máy xử lý:\r\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region option
        private void miOption_Click(object sender, EventArgs e)
        {
            tblOption frm = new tblOption();
            frm.ShowDialog(this);

            AppState.configs.ptdt_a = (double)(AppState.configs.nguongScoreCaoNhat * 100 - AppState.configs.nguongScoreThapNhat * 100) / (99 - 1);
            AppState.configs.ptdt_b = AppState.configs.nguongScoreThapNhat * 100 - 1 * AppState.configs.ptdt_a;
            AppState.configs.diemDoiChieuGH = (AppState.configs.nguongChonTrackbarDoiChieu * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            if (AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
                AppState.configs.diemDoiChieuGH2 = (AppState.configs.nguongChonTrackbarDoiChieu2 * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;

            DatLaiLayoutGiaoDien();
            ApDungLuoiCameraNeuDoi();
        }
        #endregion

        #region operator
        private void miOperator_Click(object sender, EventArgs e)
        {
            frmAccountManagement frm = new frmAccountManagement();
            frm.ShowDialog();
        }
        #endregion

        #region change password
        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
        }
        #endregion

        #region login click
        private void miLogin_Click(object sender, EventArgs e)
        {
            AppState.configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AppState.configs.currentUser);

                Configuration.logger.Information("Login: " + AppState.configs.currentUser.Name);
            }
        }
        #endregion

        #region login
        // Hiện/ẩn chức năng theo quyền (đã đăng nhập thì cho bấm được, không có quyền thì ẩn hẳn)
        static void ShowIf(Control c, bool visible) { c.Enabled = true; c.Visible = visible; }
        static void ShowIf(ToolStripItem c, bool visible) { c.Enabled = true; c.Visible = visible; }

        static readonly System.Reflection.MethodInfo getControlState = typeof(Control).GetMethod("GetState",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new[] { typeof(int) }, null);

        // Control.Visible của nút con trả về false khi panel cha đang ẩn, nên đọc cờ hiển thị của riêng nút (STATE_VISIBLE = 2)
        static bool OwnVisible(Control c)
        {
            try { return (bool)getControlState.Invoke(c, new object[] { 2 }); }
            catch { return c.Visible; }
        }

        // Panel menu con có chiều cao cố định: co lại theo số mục đang hiển thị để không chừa khoảng trống
        static void FitSubMenu(Panel panel)
        {
            int h = 0;
            foreach (Control c in panel.Controls)
                if (OwnVisible(c)) h += c.Height;
            panel.Height = h;
        }
        private void Login(User user)
        {
            if (user != null)
            {
                // Chức năng không có quyền thì ẩn hẳn (không chỉ làm mờ). Menu theo tính năng
                // (khuôn mặt / biển số) vẫn ẩn nếu tính năng đó đang tắt trong cấu hình.
                bool um = user.Has("user.manage"), sm = user.Has("system.manage"), cam = user.Has("camera.manage"), emp = user.Has("employee.view");
                bool km = StaticPool.isCoKhuonMat, bs = StaticPool.isCoBienSo;

                // He thong
                icbHeThong.Enabled = true;
                ShowIf(icbHT_QuantriNguoiDung, um);
                ShowIf(icbHT_Roles, false); // ẩn menu Vai trò (vẫn giữ form frmRoleManagement)
                icbHT_DoiMatKhau.Enabled = true;
                ShowIf(icbCamSetting, cam);
                ShowIf(icbHT_TuyChon, sm);
                ShowIf(icbHT_MayXuLy, sm);
                ShowIf(icbHT_KetNoiCSDL, sm);

                // Du lieu
                ShowIf(icbDuLieu, emp);
                ShowIf(icbDL_DuLieuHeThong, false); // ẩn: chỉ chứa danh sách Địa điểm
                ShowIf(icbDL_DSDiemGS, emp);
                ShowIf(icbDL_DSKhuonMatCB, emp && km);
                ShowIf(icbDL_DSBienSoCB, emp && bs);
                ShowIf(icbDL_NguoiNhanCB, emp && sm);   // người nhận cảnh báo: chỉ người quản trị hệ thống

                FitSubMenu(panelSubMenuHeThong);
                FitSubMenu(panelSubMenuDuLieu);

                // Dang nhap & Dang xuat
                icbDangNhap.Visible = false;
                icbDangXuat.Visible = true;

                // He thong
                ShowIf(miOperator, um);
                ShowIf(miConfiguration, cam);
                ShowIf(miOption, sm);
                ShowIf(miMayXuLy, sm);
                ShowIf(miKetNoiCSDL, sm);
                miChangePassword.Enabled = true;
                miLogin.Enabled = false;
                miLogout.Enabled = true;

                // Du lieu
                ShowIf(msData, emp);
                ShowIf(miNguoiNhanCB, sm);

                // Bao cao: từng báo cáo theo quyền (MainForm.Reports.cs)
                ApplyReportPermissions(user);
            }
            else
            {
                // He thong
                icbHeThong.Enabled = false;
                icbHT_QuantriNguoiDung.Enabled = false;
                icbHT_Roles.Enabled = false;
                icbHT_DoiMatKhau.Enabled = false;
                icbHT_TuyChon.Enabled = false;
                icbHT_MayXuLy.Enabled = false;
                icbHT_KetNoiCSDL.Enabled = false;

                // Du lieu
                icbDuLieu.Enabled = false;
                icbDL_DuLieuHeThong.Enabled = false;
                icbDL_DSDiemGS.Enabled = false;
                icbDL_DSKhuonMatCB.Enabled = false;
                icbDL_DSBienSoCB.Enabled = false;
                icbDL_NguoiNhanCB.Enabled = false;

                // Dang nhap & Dang xuat
                icbDangNhap.Visible = true;
                icbDangXuat.Visible = false;

                msData.Enabled = false;
                ApplyReportPermissions(null);

                miOperator.Enabled = false;
                miChangePassword.Enabled = false;
                miLogin.Enabled = true;
                miLogout.Enabled = false;
                miConfiguration.Enabled = false;
                miOption.Enabled = false;
                miMayXuLy.Enabled = false;
                miKetNoiCSDL.Enabled = false;

                lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
                lblUserName.ForeColor = Color.Red;
            }
        }
        #endregion

        #region logout click
        private void miLogout_Click(object sender, EventArgs e)
        {
            AppState.configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + AppState.configs.currentUser.Name);

            AppState.configs.currentUser = null;
            miLogin_Click(null, null);
        }
        #endregion

        #endregion

        #region DuLieu
        private void miDuLieuHeThong_Click(object sender, EventArgs e)
        {
            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
        }

        private void miDSKhuonMatCanhBao_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog(this);
        }

        private void miDSBienSoCanhBao_Click(object sender, EventArgs e)
        {
            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.LoadVehicle();
            }
        }
        #endregion

        #region BaoCao
        private void icbBaoCao_Click(object sender, EventArgs e)
        {
            ToggleReportMenu(sender);
        }

        private void msReport_Click(object sender, EventArgs e)
        {
            try
            {
                string khaiThac = TimPhanMemKhaiThac();
                if (khaiThac == null)
                {
                    MessageBox.Show("Máy này chưa cài phần mềm Khai Thác (CMS-AIS Khai Thac).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Khai Thác đọc một số file theo thư mục làm việc nên phải đặt WorkingDirectory
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(khaiThac) { WorkingDirectory = Path.GetDirectoryName(khaiThac) });
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
                MessageBox.Show(ex.Message);
            }
        }

        private static string TimPhanMemKhaiThac()
        {
            const string tenFile = "CMS-AIS_Client.exe";
            // thư mục cài mà bộ cài Khai Thác ghi vào registry (AppId trong CMS-AIS_Client.iss)
            const string khoaGoCai = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{B3A94D72-8E15-4F6A-A0C9-71D2E5B83F40}_is1";
            List<string> thuMuc = new List<string>();
            using (var hklm = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64))
            using (var khoa = hklm.OpenSubKey(khoaGoCai))
            {
                string noiCai = khoa == null ? null : khoa.GetValue("InstallLocation") as string;
                if (!string.IsNullOrEmpty(noiCai))
                    thuMuc.Add(noiCai);
            }
            // bản chép tay: đặt trong BaoCao\ hoặc cạnh thư mục của phần mềm này
            thuMuc.Add(Path.Combine(Application.StartupPath, "BaoCao"));
            thuMuc.Add(Path.Combine(Application.StartupPath, @"..\CMS-AIS_KhaiThac"));
            return thuMuc.Select(t => Path.GetFullPath(Path.Combine(t, tenFile))).FirstOrDefault(File.Exists);
        }
        #endregion

        #region Help

        private void miHelp_Click(object sender, EventArgs e)
        {
        }

        private void miSupportOnline_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("TeamViewerQS_vi.exe"))
            {
                System.Diagnostics.Process.Start("TeamViewerQS_vi.exe");
            }
        }

        #region about
        private void miAbout_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }
        #endregion
        #endregion

        #endregion

        #region Các menu chính

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Reset();

            CollapseMenu();
        }

        private void icbHeThong_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuHeThong);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;

                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void icbDuLieu_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuDuLieu);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;

                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }

        private void icbTroGiup_Click(object sender, EventArgs e)
        {
            Reset();
            showSubMenu(panelSubMenuTroGiup);
            ActivateMenuButton(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            //Button
            if (sender != null)
            {
                DefaultColorForPrevButton();
                //Button
                currentBtn = (IconButton)sender;

                //icon current child form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = currentBtn.IconColor;

                labelTitleChildForm.Text = currentBtn.Tag.ToString();
            }
        }
        #endregion

        #region Menu con trong mục Hệ thống
        private void icbHT_Roles_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            using (frmRoleManagement frm = new frmRoleManagement())
                frm.ShowDialog(this);
        }

        private void icbHT_QuantriNguoiDung_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            using (frmAccountManagement frm = new frmAccountManagement())
                frm.ShowDialog(this);
        }

        private void icbHT_DoiMatKhau_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmChangePassword frm = new frmChangePassword();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                SilverSeaMessageBox.Show(StaticPool.language != "en-US" ? "Đã đổi mật khẩu thành công." : "Password changed successfully.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Configuration.logger.Information("Change Password");
            }
        }

        private void icbHT_TuyChon_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            tblOption frm = new tblOption();
            frm.ShowDialog(this);

            AppState.configs.ptdt_a = (double)(AppState.configs.nguongScoreCaoNhat * 100 - AppState.configs.nguongScoreThapNhat * 100) / (100 - 50);
            AppState.configs.ptdt_b = AppState.configs.nguongScoreThapNhat * 100 - AppState.configs.ptdt_a * 50;
            AppState.configs.diemDoiChieuGH = (AppState.configs.nguongChonTrackbarDoiChieu * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            if (AppState.configs.nguongChonTrackbarDoiChieu2 > 0)
            {
                AppState.configs.diemDoiChieuGH2 = (AppState.configs.nguongChonTrackbarDoiChieu2 * AppState.configs.ptdt_a + AppState.configs.ptdt_b) * 0.01;
            }

            DatLaiLayoutGiaoDien();
            ApDungLuoiCameraNeuDoi();
        }

        private void icbCamSetting_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            MoThietLapHeThong();
        }
        #endregion

        #region Menu con trong mục Dữ liệu
        private void icbDL_DuLieuHeThong_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDuLieuHeThong frm = new frmDuLieuHeThong();
            frm.ShowDialog(this);

            if (frm.isCoThayDoi)
            {
                //load lại lịch mở cửa
                AppState.configs.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
        }

        private void icbDL_DSDiemGS_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachDiemGS frm = new frmDanhSachDiemGS();

            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.LoadDiemGS();
            }
        }

        private void icbDL_DSKhuonMatCB_Click(object sender, EventArgs e)
        {
            AppState.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = true;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTin();
            }

            AppState.configs.isTamDungXuLyDoMoDSKhuonMatCanhBao = false;
        }

        private void icbDL_NguoiNhanCB_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            using (var frm = new STM_AnNinh.Forms.Setup.frmNotifyRecipients()) frm.ShowDialog(this);
        }

        private void miNguoiNhanCB_Click(object sender, EventArgs e)
        {
            using (var frm = new STM_AnNinh.Forms.Setup.frmNotifyRecipients()) frm.ShowDialog(this);
        }

        private void icbDL_DSBienSoCB_Click(object sender, EventArgs e)        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTin();
                AppState.configs.LoadVehicle();
            }
        }
        #endregion

        #region Menu con trong mục Trợ giúp
        private void icbTG_HDSD_Click(object sender, EventArgs e)
        {
        }

        private void icbTG_HoTroOnline_Click(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("TeamViewerQS_vi.exe"))
            {
                System.Diagnostics.Process.Start("TeamViewerQS_vi.exe");
            }
        }

        private void icbTG_GioiThieu_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        #endregion

        private void icbDangNhap_Click(object sender, EventArgs e)
        {
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_MenuActive);

            AppState.configs.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AppState.configs.currentUser);

                Configuration.logger.Information("Login: " + AppState.configs.currentUser.Name);
                lblUserName.Text = (StaticPool.language != "en-US" ? "Xin chào: " : "Welcome: ") + AppState.configs.currentUser.Name;
                lblUserName.ForeColor = Color.LightGreen;

                iconCurrentChildForm.IconChar = IconChar.UserLarge;
                iconCurrentChildForm.IconColor = Color.White;
                labelTitleChildForm.Text = "Login :" + AppState.configs.currentUser.Name;

                btnMenu_Click(null, null);
            }
        }

        private void icbDangXuat_Click(object sender, EventArgs e)
        {
            Reset();
            hideSubMenu();
            ActivateMenuButtonBottom(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            AppState.configs.LoadUsers();
            Login(null);

            Configuration.logger.Information("Logout: " + AppState.configs.currentUser.Name);
            lblUserName.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
            AppState.configs.currentUser = null;
            lblUserName.ForeColor = Color.Red;

            iconCurrentChildForm.IconChar = IconChar.UserLarge;
            iconCurrentChildForm.IconColor = Color.Red;
            labelTitleChildForm.Text = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
        }

        private void icbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void labelCanhBao_DoubleClick(object sender, EventArgs e)
        {
        }

        private void backgroundWorkerReloadDatabase_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            tsTrangThaiES.Text = "ES " + trangthaiES_Server;
        }

        private void flpDSKhuonMat_Paint(object sender, PaintEventArgs e)
        {
        }

        private void icbTG_NgonNgu_Click(object sender, EventArgs e)
        {
            string selectedLanguage = "vi"; // Hoặc "en" tùy thuộc vào lựa chọn
            if (icbTG_NgonNgu.Tag.ToString() == "English")
            {
                selectedLanguage = "en-US";
            }
            else if (icbTG_NgonNgu.Tag.ToString() == "Tiếng việt")
            {
                selectedLanguage = "vi";
            }
            frmMessage frm = new frmMessage();
            if (selectedLanguage == "vi")
            {
                if (MessageBox.Show("Do you want to change language to Vietnamese?", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                frm.Message = "Phần mềm sẽ được khởi động lại!";
            }
            else
            {
                if (MessageBox.Show("Bạn có muốn chuyển ngôn ngữ sang Tiếng Anh?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                frm.Message = "Software will be restarted!";
            }
            StaticPool.language = selectedLanguage;
            Properties.Settings.Default.AppLanguage = selectedLanguage;
            Properties.Settings.Default.Save();

            ChangeLanguage(selectedLanguage);

            frm.CountTimeToExit = 10;
            frm.ShowDialog(this);

            StaticPool.isRestartAppByError = true;
            Application.Restart();
        }
        public void ChangeLanguage(string cultureCode)
        {
            CultureInfo culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}
