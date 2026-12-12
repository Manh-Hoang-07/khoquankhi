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
    public partial class frmCauHinhNga : Form
    {
        public frmCauHinhNga()
        {
            InitializeComponent();

        }

        public int TimerNga
        {
            get { return (int)numTimerNga.Value; }
            set { numTimerNga.Value = value; }
        }
        public int ThuatToanNga
        {
            get { return cbxThuatToanNga.SelectedIndex; }
            set { cbxThuatToanNga.SelectedIndex = value; }
        }
        public int TGKhoaGiua2CBNgaLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBNga.Value; }
            set { numTGKhoaGiua2LanCBNga.Value = value; }
        }        

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }

        
    }
}
