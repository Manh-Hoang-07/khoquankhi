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
    public partial class frmCauHinhVungCam : Form
    {
        public frmCauHinhVungCam()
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

        public int ThuatToanVungCam
        {
            get { return cbxThuatToanVungCam.SelectedIndex; }
            set { cbxThuatToanVungCam.SelectedIndex = value; }
        }
        public int TimerVungCam
        {
            get { return (int)numTimerVungCam.Value; }
            set { numTimerVungCam.Value = value; }
        }
        public int TGKhoaGiua2CBVungCamLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBVungCam.Value; }
            set { numTGKhoaGiua2LanCBVungCam.Value = value; }
        }

        public TimeSpan From { get; set; }
        public TimeSpan To { get; set; }

        private void btnOK_Click(object sender, EventArgs e)
        {
            From = dtpTimeFrom.Value.TimeOfDay;
            To = dtpTimeTo.Value.TimeOfDay;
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
            dtpTimeFrom.Value = DateTime.Now.Date.Add(From);
            dtpTimeTo.Value = DateTime.Now.Date.Add(To);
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
