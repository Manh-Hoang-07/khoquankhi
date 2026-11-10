using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_CanhBao
{
    public partial class frmTuKyThuat : Form
    {
        public frmTuKyThuat()
        {
            InitializeComponent();
        }

        // id
        private TuKyThuatObject tukyThuat = new TuKyThuatObject();
        public TuKyThuatObject TuKyThuat
        {
            get { return tukyThuat; }
            set { tukyThuat = value; }
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            numMaTu.Value = tukyThuat.MaTu;
            txtViTri.Text = tukyThuat.ViTri;  
            
            txtIPAdam.Text = tukyThuat.IPIOAdam;
            txtTenBaoDong1.Text = tukyThuat.TenBoBaoDong1;
            cbxInputIO1.SelectedIndex = tukyThuat.InputIOBaoDong1;
            txtTenBaoDong2.Text = tukyThuat.TenBoBaoDong2;
            cbxInputIO2.SelectedIndex = tukyThuat.InputIOBaoDong2;
            txtTenBaoDong3.Text = tukyThuat.TenBoBaoDong3;
            cbxInputIO3.SelectedIndex = tukyThuat.InputIOBaoDong3;
            txtTenBaoDong4.Text = tukyThuat.TenBoBaoDong4;
            cbxInputIO4.SelectedIndex = tukyThuat.InputIOBaoDong4;
            txtTenBaoDong5.Text = tukyThuat.TenBoBaoDong5;
            cbxInputIO5.SelectedIndex = tukyThuat.InputIOBaoDong5;

            txtIPCam1.Text = tukyThuat.IPCam1;
            txtTenCam1.Text = tukyThuat.TenCam1;
            txtIPCam2.Text = tukyThuat.IPCam2;
            txtTenCam2.Text = tukyThuat.TenCam2;
            txtIPCam3.Text = tukyThuat.IPCam3;
            txtTenCam3.Text = tukyThuat.TenCam3;
            txtIPCam4.Text = tukyThuat.IPCam4;
            txtTenCam4.Text = tukyThuat.TenCam4;
            txtIPCam5.Text = tukyThuat.IPCam5;
            txtTenCam5.Text = tukyThuat.TenCam5;
            txtIPCam6.Text = tukyThuat.IPCam6;
            txtTenCam6.Text = tukyThuat.TenCam6;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            tukyThuat.MaTu = (int)numMaTu.Value;
            tukyThuat.ViTri = txtViTri.Text;

            tukyThuat.IPIOAdam = txtIPAdam.Text;

            tukyThuat.TenBoBaoDong1 = txtTenBaoDong1.Text;
            tukyThuat.InputIOBaoDong1 = cbxInputIO1.SelectedIndex;
            tukyThuat.TenBoBaoDong2 = txtTenBaoDong2.Text;
            tukyThuat.InputIOBaoDong2 = cbxInputIO2.SelectedIndex;
            tukyThuat.TenBoBaoDong3 = txtTenBaoDong3.Text;
            tukyThuat.InputIOBaoDong3 = cbxInputIO3.SelectedIndex;
            tukyThuat.TenBoBaoDong4 = txtTenBaoDong4.Text;
            tukyThuat.InputIOBaoDong4 = cbxInputIO4.SelectedIndex;
            tukyThuat.TenBoBaoDong5 = txtTenBaoDong5.Text;
            tukyThuat.InputIOBaoDong5 = cbxInputIO5.SelectedIndex;

            tukyThuat.IPCam1 = txtIPCam1.Text;
            tukyThuat.TenCam1 = txtTenCam1.Text;
            tukyThuat.IPCam2 = txtIPCam2.Text;
            tukyThuat.TenCam2 = txtTenCam2.Text;
            tukyThuat.IPCam3 = txtIPCam3.Text;
            tukyThuat.TenCam3 = txtTenCam3.Text;
            tukyThuat.IPCam4 = txtIPCam4.Text;
            tukyThuat.TenCam4 = txtTenCam4.Text;
            tukyThuat.IPCam5 = txtIPCam5.Text;
            tukyThuat.TenCam5 = txtTenCam5.Text;
            tukyThuat.IPCam6 = txtIPCam6.Text;
            tukyThuat.TenCam6 = txtTenCam6.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
