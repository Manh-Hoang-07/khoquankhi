using System;
using System.Collections.Generic;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;
using STM_KhaiThac_AnNinh.Core.Security;

namespace STM_KhaiThac_AnNinh.Forms.Setup.General
{
    /// <summary>
    /// Menu Chia sẻ dữ liệu: cấu hình gửi sự kiện nhận dạng sang VMS của mọi máy xử lý.
    /// Phần mềm xử lý (CMS-AIS) là nơi gửi và tự đọc lại cấu hình này sau vài giây.
    /// </summary>
    public partial class frmChiaSeDuLieu : Form
    {
        public frmChiaSeDuLieu()
        {
            InitializeComponent();
            Lang.Apply(this);
        }

        private void frmChiaSeDuLieu_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            ucVmsShare.LoadData(AppState.configs.db, null, AppState.configs.GetVmsDb, EnabledTypes());
            btnSave.Enabled = ucVmsShare.Loaded && PermissionGuard.Has(PermissionGuard.SystemOption);
        }

        // loại sự kiện của các tính năng đang bật (configFile\features.json, và tùy chọn khẩu trang / kính).
        // Vũ khí, ngã, rời vị trí không có trong tính năng của phần mềm này nên không hiện; lựa chọn đặt ở phần mềm xử lý được giữ nguyên.
        private static List<string> EnabledTypes()
        {
            var types = new List<string>();
            if (StaticPool.isCoKhuonMat) types.Add("khuon_mat");
            if (StaticPool.isCoKhuonMat && AppState.configs.isFaceKhauTrangKinhRau) types.Add("khautrang_kinhram");
            if (StaticPool.isCoBienSo) types.Add("bien_so");
            if (ReportSource.FireSmoke.Enabled) types.Add("khoi_chay");
            if (ReportSource.Crowd.Enabled) types.Add("dam_dong");
            if (ReportSource.RestrictedArea.Enabled) types.Add("vung_cam");
            return types;
        }

        private void frmChiaSeDuLieu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing && e.CloseReason != CloseReason.None || !btnSave.Enabled || !ucVmsShare.HasChanges) return;
            DialogResult answer = MessageBox.Show(this, Lang.T("Có thay đổi chưa lưu. Lưu trước khi đóng?"), Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            e.Cancel = answer == DialogResult.Cancel || answer == DialogResult.Yes && !SaveConfig();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveConfig())
                MessageBox.Show(this, Lang.T("Đã lưu. Phần mềm xử lý áp dụng cấu hình mới sau khoảng 10 giây."), Lang.T("Thông báo"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool SaveConfig()
        {
            if (!PermissionGuard.Demand(PermissionGuard.SystemOption) || !ucVmsShare.ValidateInput()) return false;
            try
            {
                bool settingsChanged;
                int cameras = ucVmsShare.SaveChanges(out settingsChanged);
                if (settingsChanged || cameras > 0)
                    ActivityLog.Record("config", "vms_share.update", "Cập nhật cấu hình chia sẻ dữ liệu VMS", permission: PermissionGuard.SystemOption, detail: new { settingsChanged, changedCameras = cameras });
                return true;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không lưu được cấu hình chia sẻ VMS", ex);
                MessageBox.Show(this, UserError.Text(ex), Lang.T("Lỗi"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
