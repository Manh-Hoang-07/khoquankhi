using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Records.Sites
{
    public partial class frmChiTietDiemGS : Form
    {
        #region Properties
        private DiemGS diemGiamSat = new DiemGS();
        public DiemGS DiemGiamSat { get { return diemGiamSat; } set { diemGiamSat = value ?? new DiemGS(); } }

        private bool onlyDisplayInform = false;
        public bool OnlyDisplayInform { get { return onlyDisplayInform; } set { onlyDisplayInform = value; } }

        #endregion

        public frmChiTietDiemGS()
        {
            InitializeComponent();
            bool en = StaticPool.language == "en-US";
            // thứ tự mục = giá trị TrangThaiSuDung (0 chưa xác định, 1 sử dụng, 2 không sử dụng)
            cbxTrangThaiSuDung.Items.Add(en ? "Undefined" : "Chưa xác định");
            cbxTrangThaiSuDung.Items.Add(en ? "In use" : "Sử dụng");
            cbxTrangThaiSuDung.Items.Add(en ? "Not in use" : "Không sử dụng");

            if (en)
            {
                Text = "Monitoring location details";
                lblSectionGeneral.Text = "General";
                lblSectionLocation.Text = "Location and connection";
                lblSectionMap.Text = "Map";
                label1.Text = "Location code";
                label2.Text = "Location name";
                label3.Text = "Description";
                label4.Text = "Direction code";
                label7.Text = "Direction";
                label6.Text = "Managing unit";
                label5.Text = "Note";
                label8.Text = "Province / City";
                label9.Text = "District";
                label10.Text = "Ward / Commune";
                label11.Text = "Road";
                label12.Text = "Operating unit";
                label13.Text = "Location IP";
                label14.Text = "VMS IP";
                label15.Text = "Processor IP";
                label16.Text = "Status";
                label17.Text = "Longitude";
                label18.Text = "Latitude";
                label19.Text = "Image folder";
                btnBrowsePicture.Text = "Choose image";
                btbChonToaDo.Text = "Pick location";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }

        private void frmChiTietDiemGS_Load(object sender, EventArgs e)
        {
            #region load gia tri vao cac control
            txtMaSoDiemGS.Text = diemGiamSat.MaSoDiemGS.ToString();
            txtTenDiemGS.Text = diemGiamSat.TenDiemGS.ToString();
            txtMoTaDiemGS.Text = diemGiamSat.MoTaDiemGS.ToString();
            txtMaSoHuongGS.Text = diemGiamSat.MaSoHuongGS.ToString();
            txtMoTaHuongGS.Text = diemGiamSat.MoTaHuongGS.ToString();
            txtDonViQuanLy.Text = diemGiamSat.DonViQuanLy.ToString();
            txtGhiChu.Text = diemGiamSat.GhiChu.ToString();
            txtTenTinhThanh.Text = diemGiamSat.TenTinhThanh.ToString();
            txtTenQuanHuyen.Text = diemGiamSat.TenQuanHuyen.ToString();
            txtTenPhuongXa.Text = diemGiamSat.TenPhuongXa.ToString();
            txtTenTuyenDuong.Text = diemGiamSat.TenTuyenDuong.ToString();
            txtDonViKhaiThac.Text = diemGiamSat.DonViKhaiThac.ToString();
            txtIPDiemGS.Text = diemGiamSat.IPDiemGiamSat.ToString();
            txtIPMayVMS.Text = diemGiamSat.IPMayVMS.ToString();
            txtIPMayXuLy.Text = AppState.configs.ipMayTinh;

            if (diemGiamSat.AnhBanDo != null)
            {
                picAnhBanDo.Image = diemGiamSat.AnhBanDo;
            }
            txtKinhDo.Text = diemGiamSat.KinhDo.ToString();
            txtViDo.Text =diemGiamSat.ViDo.ToString();
            txtThuMucDuLieuAnh.Text =diemGiamSat.ThuMucLuuAnh.ToString();
            cbxTrangThaiSuDung.SelectedIndex =diemGiamSat.TrangThaiSuDung;

            #endregion

            #region Trường hợp form chỉ để hiển thị thông tin thì chặn không xóa sửa
            if (onlyDisplayInform)
            {

                txtMaSoDiemGS.ReadOnly = true;
                txtTenDiemGS.ReadOnly = true;
                txtMoTaDiemGS.ReadOnly = true;
                txtMaSoHuongGS.ReadOnly = true;
                txtMoTaHuongGS.ReadOnly = true;
                txtDonViQuanLy.ReadOnly = true;
                txtGhiChu.ReadOnly = true;
                txtTenTinhThanh.ReadOnly = true;
                txtTenQuanHuyen.ReadOnly = true;
                txtTenPhuongXa.ReadOnly = true;
                txtTenTuyenDuong.ReadOnly = true;
                txtDonViKhaiThac.ReadOnly = true;
                txtIPDiemGS.ReadOnly = true;
                txtIPMayVMS.ReadOnly = true;
                txtIPMayXuLy.ReadOnly = true;
                txtKinhDo.ReadOnly = true;
                txtViDo.ReadOnly = true;
                txtThuMucDuLieuAnh.ReadOnly = true;
                cbxTrangThaiSuDung.Enabled = false;

                btnBrowsePicture.Visible = false;
                btnChonThuMucDuLieuAnh.Visible = false;
            }
            #endregion
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DiemGiamSat.MaSoDiemGS = Convert.ToInt32(txtMaSoDiemGS.Text.Trim());
            this.DiemGiamSat.TenDiemGS = txtTenDiemGS.Text.Trim();
            this.DiemGiamSat.MoTaDiemGS = txtMoTaDiemGS.Text.Trim();
            this.DiemGiamSat.MaSoHuongGS = Convert.ToInt32(txtMaSoHuongGS.Text.Trim());
            this.DiemGiamSat.MoTaHuongGS= txtMoTaHuongGS.Text.Trim();
            this.DiemGiamSat.DonViQuanLy= txtDonViQuanLy.Text.Trim();
            this.DiemGiamSat.GhiChu = txtGhiChu.Text.Trim();
            this.DiemGiamSat.TenTinhThanh = txtTenTinhThanh.Text.Trim();
            this.DiemGiamSat.TenQuanHuyen = txtTenQuanHuyen.Text.Trim();
            this.DiemGiamSat.TenPhuongXa = txtTenPhuongXa.Text.Trim();
            this.DiemGiamSat.TenTuyenDuong = txtTenTuyenDuong.Text.Trim();
            this.DiemGiamSat.DonViKhaiThac = txtDonViKhaiThac.Text.Trim();
            this.DiemGiamSat.IPDiemGiamSat = txtIPDiemGS.Text.Trim();
            this.DiemGiamSat.IPMayVMS = txtIPMayVMS.Text.Trim();
            this.DiemGiamSat.IPMayXuLy = AppState.configs.ipMayTinh;
            if (picAnhBanDo.Image != null)
            {
                this.DiemGiamSat.AnhBanDo = picAnhBanDo.Image;
            }
            this.DiemGiamSat.KinhDo = Convert.ToDouble(txtKinhDo.Text.Trim());
            this.DiemGiamSat.ViDo = Convert.ToDouble(txtViDo.Text.Trim());
            this.DiemGiamSat.ThuMucLuuAnh = txtThuMucDuLieuAnh.Text.Trim();
            this.DiemGiamSat.TrangThaiSuDung = cbxTrangThaiSuDung.SelectedIndex;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBrowsePicture_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                picAnhBanDo.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void btbChonToaDo_Click(object sender, EventArgs e)
        {


            if (onlyDisplayInform)
            {
                frmChiTietDIemGS_Gmap frm = new frmChiTietDIemGS_Gmap();
                frm.KinhDo = Convert.ToDouble(txtKinhDo.Text);
                frm.ViDo = Convert.ToDouble(txtViDo.Text);
                frm.OnlyDisplayInform = true;
                frm.ShowDialog();
            }
            else
            {
                frmChiTietDIemGS_Gmap frm = new frmChiTietDIemGS_Gmap();
                frm.KinhDo = Convert.ToDouble(txtKinhDo.Text);
                frm.ViDo = Convert.ToDouble(txtViDo.Text);
                frm.OnlyDisplayInform = false;

                if (frm.ShowDialog() == DialogResult.OK)
                {

                    txtKinhDo.Text = frm.KinhDo.ToString();
                    txtViDo.Text = frm.ViDo.ToString();
                    picAnhBanDo.Image = frm.ImageGmap;
                }
            }
            

        }

        private void btnChonThuMucDuLieuAnh_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtThuMucDuLieuAnh.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void txtMoTaDiemGS_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMoTaHuongGS_TextChanged(object sender, EventArgs e)
        {

        }

        private void openFileDialog_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
