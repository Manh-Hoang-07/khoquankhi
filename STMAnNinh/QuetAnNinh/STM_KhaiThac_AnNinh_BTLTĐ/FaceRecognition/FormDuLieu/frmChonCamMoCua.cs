using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmChonCamMoCua : Form
    {
        public frmChonCamMoCua()
        {
            InitializeComponent();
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
            //chkCam1.Enabled = MainForm.configs.isSuDungCams[0];
            chkCam1.Text = MainForm.configs.cameras[0].TextOverlay;

            //chkCam2.Enabled = MainForm.configs.isSuDungCams[1];
            chkCam2.Text = MainForm.configs.cameras[1].TextOverlay;

            //chkCam3.Enabled = MainForm.configs.isSuDungCams[2];
            chkCam3.Text = MainForm.configs.cameras[2].TextOverlay;

            //chkCam4.Enabled = MainForm.configs.isSuDungCams[3];
            chkCam4.Text = MainForm.configs.cameras[3].TextOverlay;

            //chkCam5.Enabled = MainForm.configs.isSuDungCams[4];
            chkCam5.Text = MainForm.configs.cameras[4].TextOverlay;

            //chkCam6.Enabled = MainForm.configs.isSuDungCams[5];
            chkCam6.Text = MainForm.configs.cameras[5].TextOverlay;

            //chkCam7.Enabled = MainForm.configs.isSuDungCams[6];
            chkCam7.Text = MainForm.configs.cameras[6].TextOverlay;

            //chkCam8.Enabled = MainForm.configs.isSuDungCams[7];
            chkCam8.Text = MainForm.configs.cameras[7].TextOverlay;
            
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
