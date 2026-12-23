using STM_AnNinh.Core.Ui;
using System;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Records.Alerts
{
    public partial class frmXacNhanXuLyCanhBao : Form
    {
        // ghi chu
        private string lydo = "";

        public frmXacNhanXuLyCanhBao()
        {
            InitializeComponent();
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt
            if (ReportText.En)
            {
                Text = "Process alert";
                LyDoColumn.HeaderText = "Processing note";
                btnOK.Text = "OK";
                btnCancel.Text = "Cancel";
            }
        }
        public string LyDo
        {
            get { return lydo; }
            set { lydo = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            foreach (var ghiChu in AppState.configs.dsGhiChuXuLyCanhBao)
                dataGridView1.Rows.Add(dataGridView1.RowCount + 1, ghiChu);
            dataGridView1.Rows.Add(dataGridView1.RowCount + 1, StaticPool.language != "en-US" ? "Bỏ qua" : "Skip");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                    lydo = dataGridView1.CurrentRow.Cells["LyDoColumn"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnOK_Click(null, null);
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
                    case Keys.Enter:
                        if (btnCancel.Focused) break;   // Enter trên nút Hủy bỏ là hủy
                        btnOK_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
