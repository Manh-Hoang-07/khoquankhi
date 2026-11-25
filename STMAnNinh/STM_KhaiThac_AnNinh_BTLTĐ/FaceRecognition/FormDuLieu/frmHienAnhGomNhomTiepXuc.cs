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
                ////faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;
                ////faceInfoPanel.listChiTietJsons = FaceInfoPanel_RED.listChiTietJsons;



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }


    }
}
