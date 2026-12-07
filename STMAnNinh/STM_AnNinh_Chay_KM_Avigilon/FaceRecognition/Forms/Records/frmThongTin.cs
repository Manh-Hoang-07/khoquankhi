using System;
using System.Windows.Forms;

namespace STM_AnNinh.Forms.Records
{
    public partial class frmThongTin : Form
    {
        private string thongTin = "";
        private int thongTinSoTien = 0;

        public frmThongTin()
        {
            InitializeComponent();
        }

        public string TieuDe
        {
            set { lblTieuDe.Text = value; }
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
