using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Services;

namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    public partial class frmChonCamMoCua : Form
    {
        public frmChonCamMoCua()
        {
            InitializeComponent();
            Lang.Apply(this);
        }
        public bool HienTatCaCamera
        {
            set { chkTatCa.Visible = value; }
        }
        public bool IsTatCaCamera
        {
            get { return chkTatCa.Checked; }
        }
        private string listIndexCameraMoCua = "";
        public string ListIndexCameraMoCua
        {
            get { return listIndexCameraMoCua; }
            set { listIndexCameraMoCua = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            string[] tenCamera = MonitorPointService.LoadTenCameraMoCua();
            chkCam1.Text = tenCamera[0];
            chkCam2.Text = tenCamera[1];
            chkCam3.Text = tenCamera[2];
            chkCam4.Text = tenCamera[3];
            chkCam5.Text = tenCamera[4];
            chkCam6.Text = tenCamera[5];
            chkCam7.Text = tenCamera[6];
            chkCam8.Text = tenCamera[7];
            
            if (listIndexCameraMoCua != "")
            {
                chkCam1.Checked = listIndexCameraMoCua.Contains("0");
                chkCam2.Checked = listIndexCameraMoCua.Contains("1");
                chkCam3.Checked = listIndexCameraMoCua.Contains("2");
                chkCam4.Checked = listIndexCameraMoCua.Contains("3");
                chkCam5.Checked = listIndexCameraMoCua.Contains("4");
                chkCam6.Checked = listIndexCameraMoCua.Contains("5");
                chkCam7.Checked = listIndexCameraMoCua.Contains("6");
                chkCam8.Checked = listIndexCameraMoCua.Contains("7");
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            listIndexCameraMoCua = "";
            if (chkCam1.Checked)
                listIndexCameraMoCua += "0=";
            if (chkCam2.Checked)
                listIndexCameraMoCua += "1=";
            if (chkCam3.Checked)
                listIndexCameraMoCua += "2=";
            if (chkCam4.Checked)
                listIndexCameraMoCua += "3=";
            if (chkCam5.Checked)
                listIndexCameraMoCua += "4=";
            if (chkCam6.Checked)
                listIndexCameraMoCua += "5=";
            if (chkCam7.Checked)
                listIndexCameraMoCua += "6=";
            if (chkCam8.Checked)
                listIndexCameraMoCua += "7=";

            //bỏ ký tự = cuối cùng
            if (listIndexCameraMoCua != "" && listIndexCameraMoCua[listIndexCameraMoCua.Length - 1] == '=')
            {
                listIndexCameraMoCua = listIndexCameraMoCua.Substring(0, listIndexCameraMoCua.Length - 1);
            }
        }        
    }
}
