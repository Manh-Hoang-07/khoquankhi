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
    public partial class frmCauHinhDanhNhau : Form
    {
        public frmCauHinhDanhNhau()
        {
            InitializeComponent();
        }

        public int TimerDanhNhau
        {
            get { return (int)numTimerDanhNhau.Value; }
            set { numTimerDanhNhau.Value = value; }
        }
        public int TGKhoaGiua2CBDanhNhauLienTiep
        {
            get { return (int)numTGKhoaGiua2LanCBDanhNhau.Value; }
            set { numTGKhoaGiua2LanCBDanhNhau.Value = value; }
        }
        //public int TGNghiSauKhiCoDanhNhau
        //{
        //    get { return (int)numTGNghiSauKhiCoDanhNhau.Value; }
        //    set { numTGNghiSauKhiCoDanhNhau.Value = value; }
        //}
        public int ThuatToanDanhNhau
        {
            get { return cbxThuatToanDanhNhau.SelectedIndex; }
            set { cbxThuatToanDanhNhau.SelectedIndex = value; }
        }
        public int WidthAnhDanhNhauResize
        {
            get { return (int)numWidthAnhDanhNhau.Value; }
            set { numWidthAnhDanhNhau.Value = value; }
        }
        public int HeightAnhDanhNhauResize
        {
            get { return (int)numHeightAnhDanhNhau.Value; }
            set { numHeightAnhDanhNhau.Value = value; }
        }
        public int GHSoLanCanhBaoDanhNhau
        {
            get { return (int)numGHSoLanCanhBaoDanhNhau.Value; }
            set { numGHSoLanCanhBaoDanhNhau.Value = value; }
        }
        public string DoTinCayDanhNhau
        {
            get { return txtDoTinCayDanhNhau.Text; }
            set { txtDoTinCayDanhNhau.Text = value; }
        }
        public bool IsResizeAnhDanhNhau
        {
            get { return chkResizeAnhDanhNhau.Checked; }
            set { chkResizeAnhDanhNhau.Checked = value; }
        }
        public bool IsKiemTraPhuongTienTrongKhungCanhDanhNhau
        {
            get { return chkKiemTraPhuongTienTrongKhungCanhDN.Checked; }
            set { chkKiemTraPhuongTienTrongKhungCanhDN.Checked = value; }
        }
        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }

        
    }
}
