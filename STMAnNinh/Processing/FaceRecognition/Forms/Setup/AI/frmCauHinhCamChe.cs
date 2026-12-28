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
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Setup.AI
{
    public partial class frmCauHinhCamChe : Form
    {
        public frmCauHinhCamChe()
        {
            InitializeComponent();


        }

        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }
        
        private Rectangle recVungKiemTraCamChe = Rectangle.Empty;
        public Rectangle RecVungKiemTraCamChe
        {
            get { return recVungKiemTraCamChe; }
            set { recVungKiemTraCamChe = value; }
        }

        public int TimerCamChe
        {
            get { return (int)numTimerCamChe.Value; }
            set { numTimerCamChe.Value = value; }
        }
        public int TGKhoaGiua2CBCamCheLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBCamChe.Value; }
            set { numTGKhoaGiua2LanCBCamChe.Value = value; }
        }
        public int PhanTramDongMauCamChe
        {
            get { return (int)numCamCheDongMau.Value; }
            set { numCamCheDongMau.Value = value; }
        }
        public int SoFrameHinhLienTiepXacNhanBiChe
        {
            get { return cbxSoFrameHinhLienTiepXacNhanBiChe.SelectedIndex; }
            set { cbxSoFrameHinhLienTiepXacNhanBiChe.SelectedIndex = value; }
        }
        public int SoFrameHinhLienTiepXacNhanKoChe
        {
            get { return cbxSoFrameHinhLienTiepXacNhanKoChe.SelectedIndex; }
            set { cbxSoFrameHinhLienTiepXacNhanKoChe.SelectedIndex = value; }
        }
        public int NguongRedCamChe
        {
            get { return (int)numCamCheNguongRed.Value; }
            set { numCamCheNguongRed.Value = value; }
        }
        public DateTime dtpTimeFromCamChe
        {
            get { return dtpCamCheTimeFrom.Value; }
            set { dtpCamCheTimeFrom.Value = value; }
        }
        public DateTime dtpTimeToCamChe
        {
            get { return dtpCamCheTimeTo.Value; }
            set { dtpCamCheTimeTo.Value = value; }
        }
        public bool IsVungKiemTraCamChe
        {
            get { return chkVungKiemTraCamChe.Checked; }
            set { 
                chkVungKiemTraCamChe.Checked = btnVungKiemTra.Visible = value; 
            }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }

        private void btnVungKiemTra_Click(object sender, EventArgs e)
        {
            if (currentCamera != null)
            {
                Bitmap currentVideoFrame = currentCamera.GetCurrentVideoFrame();
                if (currentCamera.Description != "" && currentCamera.Description.Contains("http"))
                    currentVideoFrame = ImageService.DownloadImage(currentCamera.Description, currentCamera.Login, currentCamera.Password);

                if (currentVideoFrame != null)
                {
                    MotionRegionsForm form = new MotionRegionsForm();
                    form.VideoFrame = currentVideoFrame;
                    List<Rectangle> rectangles = new List<Rectangle>();
                    if (!recVungKiemTraCamChe.IsEmpty)
                    {
                        rectangles.Add(recVungKiemTraCamChe);
                        form.MotionRectangles = rectangles.ToArray();
                    }

                    // show the dialog
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        Rectangle[] rects = form.MotionRectangles;

                        if (rects.Length == 0)
                            recVungKiemTraCamChe = Rectangle.Empty;
                        else
                        {
                            recVungKiemTraCamChe = rects[0];
                            if (rects.Length > 1)
                            {
                                frmMessage frmM = new frmMessage();
                                frmM.Message = "Chỉ lấy 1 vùng giới hạn";
                                frmM.ShowDialog();
                            }
                        }


                    }
                }
            }
        }

        private void chkVungKiemTraCamChe_CheckedChanged(object sender, EventArgs e)
        {
            btnVungKiemTra.Visible = chkVungKiemTraCamChe.Checked;
        }

        
    }
}
