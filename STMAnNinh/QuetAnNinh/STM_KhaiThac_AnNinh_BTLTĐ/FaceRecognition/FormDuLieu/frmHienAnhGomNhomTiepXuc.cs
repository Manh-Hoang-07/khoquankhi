using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using SilverSea.Databases;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmHienAnhGomNhomTiepXuc : Form
    {
        public frmHienAnhGomNhomTiepXuc()
        {
            InitializeComponent();
        }

        private string tenCam;
        public string TenCam
        {
            get { return tenCam; }
            set { tenCam = value; }
        }
        private DateTime faceDateTime = DateTime.Now;
        public DateTime FaceDateTime
        {
            get { return faceDateTime; }
            set { faceDateTime = value; }
        }
        private string fileAnh = "";
        public string FileAnh
        {
            get { return fileAnh; }
            set { fileAnh = value; }
        }
        private List<string> listFileAnhs = new List<string>();
        public List<string> ListFileAnhs
        {
            get { return listFileAnhs; }
            set { listFileAnhs = value; }
        }

        List<string> listFileAnh = new List<string>();
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                //panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh();
                //faceInfoPanel.TenCam = tenCam;
                //faceInfoPanel.FaceDateTime = faceDateTime;
                //faceInfoPanel.FaceImageFile = fileAnh + "KM.jpg";
                //faceInfoPanel.fileAnh = fileAnh;
                ////faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;
                //faceInfoPanel.ThongTin = tenCam + " - " + faceDateTime.ToString("HH:mm:ss");
                ////faceInfoPanel.listChiTietJsons = FaceInfoPanel_RED.listChiTietJsons;
                //faceInfoPanel.IDEvent = -1;

                //flpTiepXucGan.Controls.Add(faceInfoPanel);

                //if(listFileAnhs.Count > 0)
                //{
                //    for (int i = 0; i < listFileAnhs.Count; i++)
                //    {
                //        panelKhuonMat1Anh faceInfoPanel_ = new panelKhuonMat1Anh();
                //        faceInfoPanel_.TenCam = tenCam;
                //        faceInfoPanel_.FaceDateTime = faceDateTime;
                //        faceInfoPanel_.FaceImageFile = listFileAnhs[i] + "KM.jpg";
                //        faceInfoPanel_.fileAnh = listFileAnhs[i];
                //        //faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;
                //        faceInfoPanel_.ThongTin = tenCam + " - " + faceDateTime.ToString("HH:mm:ss");
                //        //faceInfoPanel.listChiTietJsons = FaceInfoPanel_RED.listChiTietJsons;
                //        faceInfoPanel_.IDEvent = -1;

                //        flpTiepXucGan.Controls.Add(faceInfoPanel_);
                //    }
                //}    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }


    }
}
