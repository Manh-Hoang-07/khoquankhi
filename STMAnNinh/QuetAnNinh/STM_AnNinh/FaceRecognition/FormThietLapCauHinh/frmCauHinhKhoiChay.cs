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

namespace STM_AnNinh
{
    public partial class frmCauHinhKhoiChay : Form
    {
        public frmCauHinhKhoiChay()
        {
            InitializeComponent();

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

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            


        }

        
    }
}
