using System;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;

namespace STM_AnNinh.Forms.DuLieu
{
    public partial class frmXacNhanXuLyCanhBao : Form
    {
        // ghi chu
        private string lydo = "";

        public frmXacNhanXuLyCanhBao()
        {
            InitializeComponent();
        }
        public string LyDo
        {
            get { return lydo; }
            set { lydo = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            if (DungChung.configs.dsGhiChuXuLyCanhBao.Count > 0)
            {
                for (int i = 0; i < DungChung.configs.dsGhiChuXuLyCanhBao.Count; i++)
                {
                    dataGridView1.Rows.Add(dataGridView1.RowCount + 1, DungChung.configs.dsGhiChuXuLyCanhBao[i]);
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
                Configuration.logger.Error(ex.ToString());
            }

            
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
