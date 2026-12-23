using STM_KhaiThac_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Forms.Records.Alerts
{
    public partial class frmXacNhanXuLyCanhBao : Form
    {
        public frmXacNhanXuLyCanhBao()
        {
            InitializeComponent();
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
        }
        // ghi chu
        private string lydo = "";
        public string LyDo
        {
            get { return lydo; }
            set { lydo = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            if (AppState.configs.dsGhiChuXuLyCanhBao.Count > 0)
            {
                for (int i = 0; i < AppState.configs.dsGhiChuXuLyCanhBao.Count; i++)
                {
                    dataGridView1.Rows.Add(dataGridView1.RowCount + 1, AppState.configs.dsGhiChuXuLyCanhBao[i]);
                }
            }
            dataGridView1.Rows.Add(dataGridView1.RowCount + 1, StaticPool.language != "en-US" ? "Bỏ qua" : "Skip");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if(dataGridView1.CurrentRow != null)
                    lydo = dataGridView1.CurrentRow.Cells["LyDoColumn"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }

            
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnOK_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnOK_Click(null, null);
        }
    }
}
