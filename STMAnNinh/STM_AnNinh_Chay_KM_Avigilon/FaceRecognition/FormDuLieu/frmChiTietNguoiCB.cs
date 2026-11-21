using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using SilverSea.Video.Tools;
using System.IO;
using Newtonsoft.Json;

namespace STM_AnNinh
{
    public partial class frmChiTietNguoiCB : Form
    {
        #region property

        private NhanVien nhanVien = new NhanVien();
        public NhanVien ThongTinNhanVien
        {
            get { return nhanVien; }
            set { nhanVien = value; }
        }

        #endregion

        #region constructor
        public frmChiTietNguoiCB()
        {
            InitializeComponent();

            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

            this.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

        }
        #endregion

        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();
        public void isChiXem()
        {
            //panel1.Enabled = panel2.Enabled = panel3.Enabled = panel5.Enabled = false;
            panel2.Enabled = false;
            btnCancel.Enabled = btnOK.Enabled = false;
        }


        #region form load
        private void frmRegisterMonthlyTicket_Load(object sender, EventArgs e)
        {
            try
            {
                
                #region hiện đơn vị, chức vụ, niên khoá
                if (MainForm.configs.dsPhongBan.Count > 0)
                {
                    for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
                    {
                        if (MainForm.configs.dsPhongBan[i] != "")
                            cbxPhongBan.Items.Add(MainForm.configs.dsPhongBan[i]);
                    }
                    cbxPhongBan.Items.Insert(0, "");
                }
                if (MainForm.configs.dsChucVu.Count > 0)
                {
                    for (int i = 0; i < MainForm.configs.dsChucVu.Count; i++)
                    {
                        if (MainForm.configs.dsChucVu[i] != "")
                            cbxChucVu.Items.Add(MainForm.configs.dsChucVu[i]);
                    }
                    cbxChucVu.Items.Insert(0, "");
                    //cbxNhom.cbxChucVu = 0;
                }
                if (MainForm.configs.dsNhom.Count > 0)
                {
                    for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                    {
                        if (MainForm.configs.dsNhom[i] != "")
                            cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
                    }
                    cbxNhom.Items.Insert(0, "");
                    cbxNhom.SelectedIndex = 1;
                }
                #endregion

                txtHoTen.Text = nhanVien.HoTen; // tên chủ thuê bao
   
                txtDienThoai.Text = nhanVien.DienThoai; // số điện thoại
                txtDiaChi.Text = nhanVien.DiaChi;
                txtMSSV.Text = nhanVien.MaSoNhanVien;
                txtGhiChu.Text = nhanVien.GhiChu; // ghi chú
                if (nhanVien.ChucVu != "")
                    cbxChucVu.Text = nhanVien.ChucVu;
                if (nhanVien.PhongBan != "")
                    cbxPhongBan.Text = nhanVien.PhongBan;
                if (nhanVien.Nhom != "")
                    cbxNhom.Text = nhanVien.Nhom;

                chkKhoaNhanVien.Checked = nhanVien.IsKhoaNhanVien;
                cbxGioiTinh.SelectedIndex = nhanVien.GioiTinh;
                txtAdacount.Text = nhanVien.ADAcount;
                txtNamSinh.Text = nhanVien.NamSinh;
                txtMaDinhDanh.Text = nhanVien.BietDanh;
                //txtVuViec.Text = nhanVien.VuViec;
                txtEmail.Text = nhanVien.VuViec + "";
                txtDonViCanCanhBao.Text = nhanVien.DonViCanCanhBao;

                #region thông tin khuôn mặt
                if (nhanVien.ThongTinKhuonMat.Count > 0)
                {
                    List<JsonAnhKhuonMat> listThongTinKM = nhanVien.ThongTinKhuonMat;
                    for (int i = 0; i < listThongTinKM.Count; i++)
                    {
                        JsonAnhKhuonMat jsonAnhXeThang = listThongTinKM[i];
                        string loaiAnh = "";
           
                        if (jsonAnhXeThang.anhChinh)
                        {
                            loaiAnh = StaticPool.language != "en-US" ? "Ảnh chính" : "Main image";

                            //đổi ảnh chính mới
                            if (jsonAnhXeThang.fileAnh != "")
                            {
                                MainForm.configs.LoadAnh(jsonAnhXeThang.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                                MainForm.configs.LoadAnh(jsonAnhXeThang.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                            }
                        }

                        dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, jsonAnhXeThang.fileAnh);
                    }
                }
                #endregion

                if (fileAnhBoSungNhanh != "")
                {
                    dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, "", fileAnhBoSungNhanh);
                    picAnhDoiTuongPhu.Image = Image.FromFile(fileAnhBoSungNhanh);
                    picAnhKMPhu.Image = Image.FromFile(fileAnhBoSungNhanh + "KM.jpg");
                    dataGridViewKM.CurrentCell = dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells[0];
                }
                else if (listFileAnhBoSungNhanh.Count > 0)
                {
                    for (int i = 0; i < listFileAnhBoSungNhanh.Count; i++)
                    {
                        dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, "", listFileAnhBoSungNhanh[i]);
                        picAnhDoiTuongPhu.Image = Image.FromFile(listFileAnhBoSungNhanh[i]);
                        picAnhKMPhu.Image = Image.FromFile(listFileAnhBoSungNhanh[i] + "KM.jpg");
                    }
                    dataGridViewKM.CurrentCell = dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells[0];

                }

                if (nhanVien.IsGioiHanMoCua)
                {
                    radGioiHanCua.Checked = true;
                    radKhongGioiHanCua.Checked = false;
                    btnChonCuaMo.Enabled = true;
                    if (nhanVien.ListIndexCameraMoCua != "")
                    {
                        try
                        {
                            string[] indexCameraMoCua = nhanVien.ListIndexCameraMoCua.Split('=');
                            for (int i = 0; i < indexCameraMoCua.Length; i++)
                            {
                                txtDSCuaDuocMo.Text += MainForm.configs.cameras[Convert.ToInt16(indexCameraMoCua[i])].TextOverlay + "; ";
                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                }
                else
                {
                    radGioiHanCua.Checked = false;
                    radKhongGioiHanCua.Checked = true;
                    txtDSCuaDuocMo.Text = StaticPool.language != "en-US" ? "Tất cả" : "All";
                }

                //load thông tin lịch mở cửa
                for (int i = 0; i < MainForm.configs.lichMoCuas.Count; i++)
                {
                    cbxLichMoCua.Items.Add(MainForm.configs.lichMoCuas[i].TenLich);
                }
                if (nhanVien.IDLichMoCua == -1)
                    cbxLichMoCua.SelectedIndex = 0;
                else
                {
                    LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                        cbxLichMoCua.Text = lichMoCua.TenLich;
                }

                if (nhanVien.NguongChonTrackbarDoiChieu == -1)
                {
                    radDiemDoiChieuMacDinh.Checked = true;
                    radDiemDoiChieuRieng.Checked = false;
                    panelGioiHan.Enabled = false;

                    trackBar1.Value = MainForm.configs.nguongChonTrackbarDoiChieu;
                    lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                }
                else
                {
                    
                    radDiemDoiChieuMacDinh.Checked = false;
                    radDiemDoiChieuRieng.Checked = true;
                    panelGioiHan.Enabled = true;
                    trackBar1.Value = nhanVien.NguongChonTrackbarDoiChieu;
                    lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
                }

                cbxSoLanNhanDangThanhCong.SelectedIndex = nhanVien.SoLanNhanDangLapLai - 1;

                HienAnhThumbnail();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region hienAnh Thumbnail
        //private void HienAnhThumbnail()
        //{
        //    try
        //    {
        //        flpDSAnhKM.Controls.Clear();

        //        if(dataGridViewKM.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
        //            {
        //                string fileAnh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();
                
        //                panelKhuonMat faceInfo = new panelKhuonMat();
        //                //faceInfo.ipMayXuLy = "127.0.0.1";
        //                faceInfo.FileAnhKM = fileAnh + "KM.jpg";
        //                flpDSAnhKM.Controls.Add(faceInfo);
                        
        //            }
        //        }    
        //    }
        //    catch (Exception ex)
        //    {
        //        Configuration.logger.Error(ex.ToString());
        //    }
        //}
        private void HienAnhThumbnail()
        {
            try
            {
                flpDSAnhKM.Controls.Clear();

                if (dataGridViewKM.Rows.Count > 0)
                {
                    for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
                    {
                        string fileAnh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();

                        panelKhuonMat faceInfo = new panelKhuonMat();
                        //faceInfo.ipMayXuLy = "127.0.0.1";
                        faceInfo.FileAnhKM = fileAnh + "KM.jpg";
                        flpDSAnhKM.Controls.Add(faceInfo);

                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #endregion

        #region form closing
        private void frmRegisterMonthlyTicket_FormClosing(object sender, FormClosingEventArgs e)
        {
   
        }
        #endregion

        #region button OK click
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                nhanVien.HoTen = txtHoTen.Text; 
                nhanVien.DienThoai = txtDienThoai.Text;
                nhanVien.DiaChi = txtDiaChi.Text;
                nhanVien.MaSoNhanVien = txtMSSV.Text;
                nhanVien.ChucVu = cbxChucVu.Text;//cbxChucVu.Text;
                //nhanVien.ChucVu = txtEmail.Text;//cbxChucVu.Text;
                nhanVien.Nhom = cbxNhom.Text;

                nhanVien.PhongBan = cbxPhongBan.Text;
                nhanVien.GhiChu = txtGhiChu.Text.Trim();
                nhanVien.IsKhoaNhanVien = chkKhoaNhanVien.Checked;
                nhanVien.GioiTinh = cbxGioiTinh.SelectedIndex;
                nhanVien.ADAcount = txtAdacount.Text;

                nhanVien.NamSinh = txtNamSinh.Text;
                nhanVien.BietDanh = txtMaDinhDanh.Text;
                nhanVien.VuViec = txtEmail.Text;
                nhanVien.DonViCanCanhBao = txtDonViCanCanhBao.Text;

                string fileAnhChinh = "";
                #region thông tin khuôn mặt
                nhanVien.ThongTinKhuonMat.Clear();
                for (int i = 0; i < dataGridViewKM.RowCount; i++)
                {
                    JsonAnhKhuonMat jsonAnhXeThang = new JsonAnhKhuonMat();
                    jsonAnhXeThang.fileAnh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();

                    if (dataGridViewKM.Rows[i].Cells["LoaiAnhColumn"].Value.ToString() != "")
                    {
                        jsonAnhXeThang.anhChinh = true;
                        fileAnhChinh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();
                    }
                    else jsonAnhXeThang.anhChinh = false;

                    nhanVien.ThongTinKhuonMat.Add(jsonAnhXeThang);
                }
                #endregion
                nhanVien.IsGioiHanMoCua = radGioiHanCua.Checked;
                nhanVien.FileAnhKhuonMatChinh = fileAnhChinh;
                if (cbxLichMoCua.SelectedIndex == 0)//lịch chung
                    nhanVien.IDLichMoCua = -1;
                else
                {
                    LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByTenLich(cbxLichMoCua.Text);
                    if (lichMoCua != null)
                    {
                        nhanVien.IDLichMoCua = lichMoCua.ID;
                    }
                    else nhanVien.IDLichMoCua = -1;
                }

                if (radDiemDoiChieuMacDinh.Checked)
                    nhanVien.NguongChonTrackbarDoiChieu = -1;
                else
                {
                    nhanVien.NguongChonTrackbarDoiChieu = (int)trackBar1.Value;
                }

                nhanVien.SoLanNhanDangLapLai = cbxSoLanNhanDangThanhCong.SelectedIndex + 1;

                //MainForm.configs.UpdateCapNhapThongTin();

                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnOK_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            //UpdateState();
        }

        #region update state
        private void UpdateState()
        {
            btnOK.Enabled = txtHoTen.Text != "";
        }
        #endregion


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picOwnerImage_DoubleClick(object sender, EventArgs e)
        {
            if (picAnhDoiTuongPhu.Image != null)
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picAnhDoiTuongPhu.Image;
                frm.ShowDialog();
            }
        }

        private void btnThemAnhKM_Click(object sender, EventArgs e)
        {
            try
            {
                //tao folder
                MainForm.configs.CreateImageFolder_DKXeThang();

                frmThemAnhKhuonMat frm = new frmThemAnhKhuonMat();
                frm.IsThemMoi = true;
                frm.tienTo = "KM_";
                frm.idTheThang = nhanVien.ID;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string loaiAnh = "";           
                    if (frm.JsonAnhKhuonMat.anhChinh || dataGridViewKM.RowCount == 0)
                    {
                        loaiAnh = StaticPool.language != "en-US" ? "Ảnh chính" : "Main image";
                        //chuyển tất cả ảnh chính cũ thành ảnh thường
                        for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
                        {
                            dataGridViewKM.Rows[i].Cells["LoaiAnhColumn"].Value = "";
                        }
                        //đổi ảnh chính mới
                        if (frm.JsonAnhKhuonMat.fileAnh != "")
                        {
                            MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                            MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                        }
                    }
  
                    dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, frm.JsonAnhKhuonMat.fileAnh);

                    if (loaiAnh == "")
                    {
                        MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                        MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
                    }

                    HienAnhThumbnail();

                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridViewKM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                picAnhDoiTuongPhu.Image = null;
                picAnhKMPhu.Image = null;

                // Click vào tiêu đề cột / vùng trống / grid chưa có dòng thì CurrentRow = null
                if (dataGridViewKM.CurrentRow == null || e.RowIndex < 0)
                    return;

                if (dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value.ToString() == "")
                {
                    string fileAnh = dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value.ToString();
                    MainForm.configs.LoadAnh(fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                    MainForm.configs.LoadAnh(fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSuaAnhKM_Click(object sender, EventArgs e)
        {
            try
            {
                //tao folder
                MainForm.configs.CreateImageFolder_DKXeThang();

                JsonAnhKhuonMat jsonAnhXeThang = new JsonAnhKhuonMat();
                jsonAnhXeThang.fileAnh = dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value.ToString();

                if (dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value.ToString() != "")
                    jsonAnhXeThang.anhChinh = true;
                else jsonAnhXeThang.anhChinh = false;

                frmThemAnhKhuonMat frm = new frmThemAnhKhuonMat();
                frm.tienTo = "KM_";
                frm.JsonAnhKhuonMat = jsonAnhXeThang;
                frm.IsThemMoi = false;
                frm.idTheThang = nhanVien.ID;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string loaiAnh = "";
                    string chatLuongAnh = "";
                    if (frm.JsonAnhKhuonMat.anhChinh)
                    {
                        loaiAnh = StaticPool.language != "en-US" ? "Ảnh chính" : "Main image";
                        //chuyển tất cả ảnh chính cũ thành ảnh thường
                        for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
                        {
                            dataGridViewKM.Rows[i].Cells["LoaiAnhColumn"].Value = "";
                        }
                        //đổi ảnh chính mới
                        if (frm.JsonAnhKhuonMat.fileAnh != "" && File.Exists(frm.JsonAnhKhuonMat.fileAnh))
                        {
                            MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                            MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                        }
                    }
                    byte[] dacdiemAnh = null;
                    MainForm.configs.layDacDiem(frm.JsonAnhKhuonMat.fileAnh + "DacDiemAI", ref dacdiemAnh);
                    if (dacdiemAnh != null)
                        chatLuongAnh = StaticPool.language != "en-US" ? "Tốt" : "Good";


                    //cập nhật vào thông tin cũ
                    //dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, loaiAnh, chatLuongAnh, frm.JsonAnhXeThang.fileAnh);
                    dataGridViewKM.CurrentRow.Cells["ChatLuongAnhColumn"].Value = chatLuongAnh;
                    dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value = loaiAnh;
                    dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value = frm.JsonAnhKhuonMat.fileAnh;

                    if (loaiAnh == "")
                    {
                        MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                        MainForm.configs.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
                    }

                    HienAnhThumbnail();

                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnXoaAnhKM_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn có muốn xoá thông tin khuôn mặt ?" : "Do you want to delete face information?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dataGridViewKM.Rows.RemoveAt(dataGridViewKM.CurrentRow.Index);
                    if (dataGridViewKM.RowCount > 0)
                    {
                        MainForm.configs.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString(), picAnhDoiTuongPhu, Configuration.IPMayChu);
                        MainForm.configs.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString() + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
                    }

                    HienAnhThumbnail();

                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        public void hienAnhDangKyNhanh(string fileAnh)
        {
            try
            {
                dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, StaticPool.language != "en-US" ? "Ảnh chính" : "Main image", fileAnh);
                picAnhDoiTuongChinh.Image = Image.FromFile(fileAnh);
                picAnhKMChinh.Image = Image.FromFile(fileAnh + "KM.jpg");
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnChonCuaMo_Click(object sender, EventArgs e)
        {
            frmChonCamMoCua frm = new frmChonCamMoCua();
            frm.ListIndexCameraMoCua = nhanVien.ListIndexCameraMoCua;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtDSCuaDuocMo.Text = "";
                nhanVien.ListIndexCameraMoCua = frm.ListIndexCameraMoCua;
                if (nhanVien.ListIndexCameraMoCua != "")
                {
                    try
                    {
                        string[] indexCameraMoCua = nhanVien.ListIndexCameraMoCua.Split('=');
                        for (int i = 0; i < indexCameraMoCua.Length; i++)
                        {
                            txtDSCuaDuocMo.Text += MainForm.configs.cameras[Convert.ToInt16(indexCameraMoCua[i])].TextOverlay + "; ";
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
            }
        }

        private void radGioiHanCua_CheckedChanged(object sender, EventArgs e)
        {
            btnChonCuaMo.Enabled = radGioiHanCua.Checked;

            if (radGioiHanCua.Checked)
            {
                if (txtDSCuaDuocMo.Text == (StaticPool.language != "en-US" ? "Tất cả" : "All"))
                    txtDSCuaDuocMo.Text = "";
            }
        }

        private void label22_DoubleClick(object sender, EventArgs e)
        {
            //try
            //{
            //    for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
            //    {
            //        string fileAnh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();
            //        string fileAnh2 = "c:\\anh\\" + DateTime.Now.ToString("HH_mm_ss_tttt") + ".jpg";
            //        File.Copy(fileAnh, fileAnh2);
            //        System.Threading.Thread.Sleep(1000);
            //    }
            //    MessageBox.Show("ok");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void radDiemDoiChieuMacDinh_CheckedChanged(object sender, EventArgs e)
        {
            panelGioiHan.Enabled = radDiemDoiChieuRieng.Checked;
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            trackBar1.Value = 8;
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}