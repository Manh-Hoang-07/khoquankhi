using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;

namespace STM_CanhBao
{
    public partial class frmOption : Form
    {
        public frmOption()
        {
            InitializeComponent();
        }

        private void frmTimerChange_Load(object sender, EventArgs e)
        {                        
            chkDaySuKienLenMQTT.Checked = MainForm.configs.isDaySuKienLenMQTT;
            chkKhoiDongLai.Checked = MainForm.configs.isKhoiDongLai;
            txtIPServerMQ.Text = MainForm.configs.ipMQTTServer;
            numPortServerMQ.Value = MainForm.configs.portMQTTServer;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            MainForm.configs.isDaySuKienLenMQTT = chkDaySuKienLenMQTT.Checked;
            MainForm.configs.isKhoiDongLai = chkKhoiDongLai.Checked;
            MainForm.configs.ipMQTTServer = txtIPServerMQ.Text;
            MainForm.configs.portMQTTServer = (int)numPortServerMQ.Value;

            MainForm.configs.SaveAppSettingFile();
            this.Close();
        }

    }
}
