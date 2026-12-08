using System;
using System.Windows.Forms;
using STM_CanhBao.Core;
using STM_CanhBao.Models.Domain;

namespace STM_CanhBao.Forms.Setup
{
    /// <summary>Form thêm mới / sửa một bộ IO (tên, IP, loại nhập tự do, số kênh). Lưu ngay khi bấm Đồng ý; lỗi hiện ngay trong form.</summary>
    public partial class frmBoIOEdit : Form
    {
        readonly IoModuleObject module;   // null = thêm mới

        public frmBoIOEdit(IoModuleObject m)
        {
            InitializeComponent();
            module = m;
            if (m == null)
            {
                lblTieuDe.Text = "THÊM BỘ IO";
                txtLoai.Text = "Adam-6060";
            }
            else
            {
                lblTieuDe.Text = "SỬA BỘ IO";
                txtTen.Text = m.Name;
                txtIP.Text = m.IP;
                txtLoai.Text = m.ModuleType;
                numKenh.Value = Math.Min(Math.Max(m.ChannelCount, (int)numKenh.Minimum), (int)numKenh.Maximum);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            var m = new IoModuleObject
            {
                ID = module != null ? module.ID : -1,
                Name = txtTen.Text.Trim(),
                IP = ip,
                Port = module != null ? module.Port : 502,
                ModuleType = txtLoai.Text.Trim(),
                ChannelCount = (int)numKenh.Value
            };
            if (m.Name == "") m.Name = ip == "" ? "" : "Bộ IO " + ip;

            string loi = AppState.configs.SaveIoModule(m);
            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
