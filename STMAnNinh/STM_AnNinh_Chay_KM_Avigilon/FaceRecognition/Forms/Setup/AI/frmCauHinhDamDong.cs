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
    public partial class frmCauHinhDamDong : Form
    {
        public frmCauHinhDamDong()
        {
            InitializeComponent();

        }
        public int SoNguoiDamDong
        {
            get { return (int)numGioiHanSoNguoi.Value; }
            set { numGioiHanSoNguoi.Value = value; }
        }
        public int ThuatToanDamDong
        {
            get { return cbxThuatToanDamDong.SelectedIndex; }
            set { cbxThuatToanDamDong.SelectedIndex = value; }
        }
        public int TimerDamDong
        {
            get { return (int)numTimerDamDong.Value; }
            set { numTimerDamDong.Value = value; }
        }
        public int TGKhoaGiua2CBDamDongLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBDamDong.Value; }
            set { numTGKhoaGiua2LanCBDamDong.Value = value; }
        }        

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
        }

        
    }
}
