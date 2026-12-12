using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.Untilities;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Forms.Setup.General
{
    public partial class frmOption : Form
    {
        public frmOption()
        {
            InitializeComponent();
        }

        private void frmTimerChange_Load(object sender, EventArgs e)
        {                        
            chkDaySuKienLenMQTT.Checked = AppState.configs.isDaySuKienLenMQTT;
            chkKhoiDongLai.Checked = AppState.configs.isKhoiDongLai;
            txtIPServerMQ.Text = AppState.configs.ipMQTTServer;
            numPortServerMQ.Value = AppState.configs.portMQTTServer;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            AppState.configs.isDaySuKienLenMQTT = chkDaySuKienLenMQTT.Checked;
            AppState.configs.isKhoiDongLai = chkKhoiDongLai.Checked;
            AppState.configs.ipMQTTServer = txtIPServerMQ.Text;
            AppState.configs.portMQTTServer = (int)numPortServerMQ.Value;

            AppState.configs.SaveAppSettingFile();
            this.Close();
        }

    }
}
