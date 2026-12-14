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
using System.Runtime.InteropServices;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Forms.Employees
{
    public partial class frmChonAnhKhuonMat : Form
    {
        public frmChonAnhKhuonMat()
        {
            InitializeComponent();
        }

        private int indexAnhKM = 0;
        public int IndexAnhKM
        {
            get { return indexAnhKM; }
            set { indexAnhKM = value; }
        }

        private List<Bitmap> listAnhKM = new List<Bitmap>();
        public List<Bitmap> ListAnhKM
        {
            get { return listAnhKM; }
            set { listAnhKM = value; }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                if (listAnhKM.Count > 0)
                    picAnhKM1.Image = listAnhKM[0];
                if (listAnhKM.Count > 1)
                    picAnhKM2.Image = listAnhKM[1];
                if (listAnhKM.Count > 2)
                    picAnhKM3.Image = listAnhKM[2];
                if (listAnhKM.Count > 3)
                    picAnhKM4.Image = listAnhKM[3];
                if (listAnhKM.Count > 4)
                    picAnhKM5.Image = listAnhKM[4];
                if (listAnhKM.Count > 5)
                    picAnhKM6.Image = listAnhKM[5];
            }
            catch(Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmEditPlateNumber_Load", ex);
            }
        }

        private void picAnhKM1_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 0;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM2_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 1;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM3_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 2;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM4_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 3;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM5_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 4;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM6_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 5;
            this.DialogResult = DialogResult.OK;
        }

        
    }
}
