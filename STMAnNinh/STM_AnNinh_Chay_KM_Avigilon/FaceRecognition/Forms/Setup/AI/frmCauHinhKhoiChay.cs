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
    public partial class frmCauHinhKhoiChay : Form
    {
        public frmCauHinhKhoiChay()
        {
            InitializeComponent();

        }
        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        private List<Point> polyVungChay = new List<Point>();
        public List<Point> PolyVungChay
        {
            get { return polyVungChay; }
            set { polyVungChay = value; }
        }

        public int TimerKhoiChay
        {
            get { return (int)numTimerKhoiChay.Value; }
            set { numTimerKhoiChay.Value = value; }
        }
        public int TGKhoaGiua2CBKhoiChayLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBKhoiChay.Value; }
            set { numTGKhoaGiua2LanCBKhoiChay.Value = value; }
        }        
        
        public bool ChiaNhoKhungHinh
        {
            get { return chkChiaNhoKhungHinh.Checked; }
            set { chkChiaNhoKhungHinh.Checked = value; }
        }        
        
        public bool ReCheck
        {
            get { return chkRecheck.Checked; }
            set { chkRecheck.Checked = value; }
        }

        public bool GioiHan
        {
            get { return chkGioiHan.Checked; }
            set { chkGioiHan.Checked = value; }
        }        

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            if (chkGioiHan.Checked)
            {
                btnDNVungCam.Visible = true;
            }
            else
            {
                btnDNVungCam.Visible = false;
            }
        }

        private void btnDNVungCam_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentCamera != null)
                {
                    frmVungHienThiGiamSat frm = new frmVungHienThiGiamSat();
                    frm.CurrentCamera = currentCamera;
                    frm.polyGioiHan = polyVungChay;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        polyVungChay = frm.polyGioiHan;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void chkGioiHan_CheckedChanged(object sender, EventArgs e)
        {
            btnDNVungCam.Visible = chkGioiHan.Checked;
            if (currentCamera != null)
            {
                currentCamera.DisplayMotionPolygon = chkGioiHan.Checked;
            }
            btnOK.Enabled = true;
        }
    }
}
