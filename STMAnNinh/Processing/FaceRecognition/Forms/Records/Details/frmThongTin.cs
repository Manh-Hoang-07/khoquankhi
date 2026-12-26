using System;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class frmThongTin : Form
    {
        private string thongTin = "";
        private int thongTinSoTien = 0;

        public frmThongTin()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                Text = "Information";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        public string TieuDe
        {
            set { lblTieuDe.Text = value; FitInput(); }
        }

        /// <summary>Ô nhập bắt đầu sau nhãn (nhãn dài không đè lên ô), giữ ô rộng tối thiểu 260px.</summary>
        void FitInput()
        {
            int left = Math.Max(140, lblTieuDe.Left + lblTieuDe.PreferredWidth + 12);
            int width = Math.Max(260, panelBody.ClientSize.Width - 16 - left);
            ClientSize = new Size(left + width + 16, ClientSize.Height);
            foreach (Control c in new Control[] { txtThongTin, numThongTin })
                c.SetBounds(left, c.Top, width, c.Height);
        }

        public string ThongTin
        {
            get { return thongTin; }
            set { thongTin = value; }
        }

        public int ThongTinSoTien
        {
            get { return thongTinSoTien; }
            set { thongTinSoTien = value; }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            txtThongTin.Text = thongTin;
            numThongTin.Value = thongTinSoTien;

            numThongTin.Visible = false;
            txtThongTin.Visible = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            thongTin = txtThongTin.Text;
            thongTinSoTien = (int)numThongTin.Value;
        }

        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    #region ENTER: edit plate number
                    case Keys.Enter: // ấn Enter chính là kích chuột vào nút đồng ý
                        btnOK_Click(null, null);

                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        break;
                    #endregion
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
