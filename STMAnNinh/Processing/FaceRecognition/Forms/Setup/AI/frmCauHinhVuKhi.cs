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

namespace STM_AnNinh.Forms.Setup.AI
{
    public partial class frmCauHinhVuKhi : Form
    {
        public frmCauHinhVuKhi()
        {
            InitializeComponent();
        }

        public int ThuatToanVuKhi
        {
            get { return cbxThuatToanVuKhi.SelectedIndex; }
            set { cbxThuatToanVuKhi.SelectedIndex = value; }
        }
        public int TimerVuKhi
        {
            get { return (int)numTimerVuKhi.Value; }
            set { numTimerVuKhi.Value = value; }
        }
        public int TGKhoaGiua2CBVuKhiLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBVuKhi.Value; }
            set { numTGKhoaGiua2LanCBVuKhi.Value = value; }
        }        

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }

        
    }
}
