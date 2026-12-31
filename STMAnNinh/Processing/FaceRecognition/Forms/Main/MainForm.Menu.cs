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
using System.Threading.Tasks;
using System.Linq;
using System.Drawing.Imaging;
using System.Threading;
using SilverSea.Video.Tools;
using VexTile.ClipperLib;
using System.Timers;
using Serilog.Core;
using System.ServiceProcess;
using System.Runtime.InteropServices;
using CefSharp.DevTools.SystemInfo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using FontAwesome.Sharp;
using System.Security.AccessControl;
using System.Globalization;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Admin;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Models.Users;
using STM_AnNinh.Controls.Dialogs;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Core.Stores;
using STM_AnNinh.Forms.Records.Sites;
using STM_AnNinh.Forms.Setup.General;
using STM_AnNinh.Forms.Setup.Devices;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;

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
                AppLog.Add(LogType.Error, LogModule.UI, "Mở form cấu hình hệ thống lỗi", ex);
                MessageBox.Show("Không mở được form cấu hình hệ thống:\r\n" + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void miBackup_Click(object sender, EventArgs e)
        {
            OpenBackup();
        }

        private void icbHT_Backup_Click(object sender, EventArgs e)
        {
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            OpenBackup();
        }

        private void OpenBackup()
        {
            if (DatabaseBootstrap.Current == null || !AccessManager.Can("system.backup")) return;
            using (var frm = new frmBackup())
                frm.ShowDialog(this);
        }

        private void timerBackupWarning_Tick(object sender, EventArgs e)
        {
            string warning = STM_AnNinh.Core.Backup.BackupScheduler.Warning;
            tsBackupWarning.Visible = warning.Length > 0;
            tsBackupWarning.Text = warning.Length > 90 ? warning.Substring(0, 90) + "..." : warning;
            tsBackupWarning.ToolTipText = warning;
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

        // Camera vẫn chạy trong lúc mở form; form chỉ ghi connections.json khi bấm Lưu.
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
                AppLog.Add(LogType.Info, LogModule.UI, "Đã lưu cấu hình CSDL (không đổi kết nối)");
                MessageBox.Show(this, "Đã lưu cấu hình.\nThông số nhận dạng và ElasticSearch áp dụng đầy đủ sau khi khởi động lại phần mềm.",
                    "Cấu hình CSDL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AppLog.Add(LogType.Info, LogModule.UI, "Đã đổi kết nối CSDL / máy xử lý", data: new { host = moi.Host, port = moi.Port, database = moi.Database, machineId = moi.MachineId });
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
                AppLog.Add(LogType.Error, LogModule.UI, "Mở danh mục máy xử lý lỗi", ex);
                MessageBox.Show(this, "Không mở được danh mục máy xử lý:\r\n" + UserError.Text(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                AppLog.Add(LogType.Info, LogModule.UI, "Change Password");
            }
        }
        #endregion

        #region login click
        private void miLogin_Click(object sender, EventArgs e)
        {
            AccessManager.LoadUsers();
            frmLogin frm = new frmLogin();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Login(AccessManager.currentUser);

                AppLog.Add(LogType.Info, LogModule.UI, "Login", data: new { currentUserName = AccessManager.currentUser.Name });
            }
        }
        #endregion

        #region login
        // Hiện/ẩn chức năng theo quyền (đã đăng nhập thì cho bấm được, không có quyền thì ẩn hẳn)
        readonly System.Collections.Generic.HashSet<Control> hiddenMenuItems = new();

        void SetMenuItemVisible(Control c, bool visible)
        {
            if (visible) hiddenMenuItems.Remove(c);
            else hiddenMenuItems.Add(c);
            c.Visible = visible;
        }

        void ShowIf(Control c, bool visible) { c.Enabled = true; SetMenuItemVisible(c, visible); }
        static void ShowIf(ToolStripItem c, bool visible) { c.Enabled = true; c.Visible = visible; }

        // Visible phụ thuộc vào panel cha. Dùng trạng thái từng mục khi panel đang ẩn.
        void FitSubMenu(Panel panel)
        {
            int h = 0;
            foreach (Control c in panel.Controls)
                if (!hiddenMenuItems.Contains(c)) h += c.Height;
            panel.Height = h;
        }
        private void Login(User user)
        {
            UpdateHeaderAccount(user);
            foreach (var cam in ucCameras)
                cam?.UpdateTileButtons(user != null);
            if (user != null)
            {
                // Chức năng không có quyền thì ẩn hẳn (không chỉ làm mờ). Menu theo tính năng
                // (khuôn mặt / biển số) vẫn ẩn nếu tính năng đó đang tắt trong cấu hình.
                bool so = user.Has("system.option"), sc = user.Has("system.connection"), nm = user.Has("notify.manage");
                bool um = user.Has("user.manage"), rm = user.Has("role.manage"), mm = user.Has("machine.manage"), cam = user.Has("camera.manage"), emp = user.Has("employee.view");
                bool sd = user.Has("system_data.manage");   // Dữ liệu hệ thống
                bool km = StaticPool.isCoKhuonMat, bs = StaticPool.isCoBienSo;

                // He thong
                icbHeThong.Enabled = true;
                ShowIf(icbHT_QuantriNguoiDung, um);
                ShowIf(icbHT_Roles, rm);
                icbHT_DoiMatKhau.Enabled = true;
                ShowIf(icbCamSetting, cam);
                ShowIf(icbHT_TuyChon, so);
                ShowIf(icbHT_MayXuLy, mm);
                ShowIf(icbHT_KetNoiCSDL, sc);
                ShowIf(icbHT_Backup, user.Has("system.backup"));
                bool lg = user.Has("system_log.view");   // nhật ký hoạt động
                ShowIf(icbHT_NhatKy, lg);

                // Du lieu
                ShowIf(icbDuLieu, emp || sd);
                ShowIf(icbDL_DuLieuHeThong, sd);
                ShowIf(icbDL_DSDiemGS, emp);
                ShowIf(icbDL_DSKhuonMatCB, emp && km);
                ShowIf(icbDL_DSBienSoCB, emp && bs);
                ShowIf(icbDL_NguoiNhanCB, emp && nm);

                FitSubMenu(panelSubMenuHeThong);
                FitSubMenu(panelSubMenuDuLieu);

                // He thong
                ShowIf(miOperator, um);
                ShowIf(miConfiguration, cam);
                ShowIf(miOption, so);
                ShowIf(miMayXuLy, mm);
                ShowIf(miKetNoiCSDL, sc);
                ShowIf(miBackup, user.Has("system.backup"));
                ShowIf(miHT_NhatKy, lg);
                miChangePassword.Enabled = true;
                miLogin.Enabled = false;
                miLogout.Enabled = true;

                // Du lieu
                ShowIf(msData, emp || sd);
                ShowIf(miDuLieuHeThong, sd);
                ShowIf(miNguoiNhanCB, emp && nm);   // cung dieu kien voi nut sidebar icbDL_NguoiNhanCB
                ShowIf(miDSKhuonMatCanhBao, emp && km);
                ShowIf(miDSBienSoCanhBao, emp && bs);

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
                icbHT_Backup.Enabled = false;
                icbHT_NhatKy.Enabled = false;

                // Du lieu
                icbDuLieu.Enabled = false;
                icbDL_DuLieuHeThong.Enabled = false;
                icbDL_DSDiemGS.Enabled = false;
                icbDL_DSKhuonMatCB.Enabled = false;
                icbDL_DSBienSoCB.Enabled = false;
                icbDL_NguoiNhanCB.Enabled = false;

                msData.Enabled = false;
                ApplyReportPermissions(null);

                miOperator.Enabled = false;
                miHT_NhatKy.Enabled = false;
                miChangePassword.Enabled = false;
                miLogin.Enabled = true;
                miLogout.Enabled = false;
                miConfiguration.Enabled = false;
                miOption.Enabled = false;
                miMayXuLy.Enabled = false;
                miKetNoiCSDL.Enabled = false;
                miBackup.Enabled = false;

            }
        }
        #endregion

        #region logout click
        private void miLogout_Click(object sender, EventArgs e)
        {
            AccessManager.LoadUsers();
            Login(null);

            ActivityLog.Record("auth", "auth.logout", "Đăng xuất");
            AppLog.Add(LogType.Info, LogModule.UI, "Logout", data: new { currentUserName = AccessManager.currentUser.Name });

            AccessManager.currentUser = null;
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
                DoorScheduleService.LoadLichMoCuas();

                AppState.configs.UpdateCapNhapThongTin();
            }
        }

        private void miDSKhuonMatCanhBao_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView)) return;
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.ShowDialog(this);
        }

        private void miDSBienSoCanhBao_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView)) return;
            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                VehicleService.LoadVehicle();
            }
        }
        #endregion

        #region BaoCao
        private void icbBaoCao_Click(object sender, EventArgs e)
        {
            ToggleReportMenu(sender);
        }

        #endregion

        #region Help

        private void miHelp_Click(object sender, EventArgs e)
        {
            OpenUserGuide();
        }

        private void OpenUserGuide()
        {
            using (var help = new STM_AnNinh.Forms.Help.HelpForm())
            {
                help.ShowDialog(this);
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
            // chỉ ẩn/hiện, giữ nguyên mục đang chọn và menu con đang mở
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
            FitSubMenu(panelSubMenuTroGiup);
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
                AppLog.Add(LogType.Info, LogModule.UI, "Change Password");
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
                DoorScheduleService.LoadLichMoCuas();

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
                MonitorPointService.LoadDiemGS();
            }
        }

        private void icbDL_DSKhuonMatCB_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView)) return;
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
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView) || !PermissionGuard.Demand(PermissionGuard.NotifyManage)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);
            using (var frm = new STM_AnNinh.Forms.Setup.Notifications.frmNotifyRecipients()) frm.ShowDialog(this);
        }

        private void miNguoiNhanCB_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView) || !PermissionGuard.Demand(PermissionGuard.NotifyManage)) return;
            using (var frm = new STM_AnNinh.Forms.Setup.Notifications.frmNotifyRecipients()) frm.ShowDialog(this);
        }

        private void icbDL_DSBienSoCB_Click(object sender, EventArgs e)        {
            if (!PermissionGuard.Demand(PermissionGuard.EmployeeView)) return;
            ActivateSubMenuButton(sender, StaticPool.SilverSeaColors.Color_SubMenuActive);

            frmDanhSachXeCB frm = new frmDanhSachXeCB();
            frm.ShowDialog(this);
            if (frm.isCoThayDoi)
            {
                AppState.configs.UpdateCapNhapThongTin();
                VehicleService.LoadVehicle();
            }
        }
        #endregion

        #region Menu con trong mục Trợ giúp
        private void icbTG_HDSD_Click(object sender, EventArgs e)
        {
            OpenUserGuide();
        }

        private void icbTG_GioiThieu_Click(object sender, EventArgs e)
        {
            frmAbout frm = new frmAbout();
            frm.ShowDialog();
        }

        #endregion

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

        private void ApplyLanguageChange(string selectedLanguage)
        {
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
            try
            {
                Properties.Settings.Default.AppLanguage = selectedLanguage;
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được ngôn ngữ", ex);
                MessageBox.Show(StaticPool.language == "en-US"
                    ? "Could not save the language setting."
                    : "Không lưu được thiết lập ngôn ngữ.", "CMS-AIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StaticPool.language = selectedLanguage;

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
