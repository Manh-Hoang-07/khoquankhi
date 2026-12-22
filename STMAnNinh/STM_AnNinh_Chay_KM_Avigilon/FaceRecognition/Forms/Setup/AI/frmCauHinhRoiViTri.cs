using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Forms.Setup.Devices;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Setup.AI
{
    public partial class frmCauHinhRoiViTri : Form
    {
        public frmCauHinhRoiViTri()
        {
            InitializeComponent();
        }
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        private List<Point> polyVungCam = new List<Point>();
        public List<Point> PolyVungCam
        {
            get { return polyVungCam; }
            set { polyVungCam = value; }
        }

        public int TimerVungCam
        {
            get { return (int)numTimerVungCam.Value; }
            set { numTimerVungCam.Value = value; }
        }
        public int TGKhoaGiua2CBLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBDanhNhau.Value; }
            set { numTGKhoaGiua2LanCBDanhNhau.Value = value; }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }
        
        private void btnDNVungCam_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCamera != null)
                {
                    frmVungHienThiGiamSat frm = new frmVungHienThiGiamSat();
                    frm.CurrentCamera = currentCamera;
                    frm.polyGioiHan = polyVungCam;

                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        polyVungCam = frm.polyGioiHan;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void frmCauHinhVungCam_Load(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                chkDisplayMotionPolygon.Checked = currentCamera.DisplayMotionPolygon;
            }

        }

        private void chkDisplayMotionPolygon_CheckedChanged(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                currentCamera.DisplayMotionPolygon = chkDisplayMotionPolygon.Checked;
            }
        }


        
    }
}
