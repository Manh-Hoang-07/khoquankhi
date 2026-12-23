using STM_AnNinh.Core.Ui;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SilverSea.Video.Tools;
using System.IO;
using FontAwesome.Sharp;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Employees;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Controls.Common;
using STM_AnNinh.Controls.Panels;
using STM_AnNinh.Forms.Records.Sites;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Employees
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
        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();

        public frmChiTietNguoiCB()
        {
            InitializeComponent();
            dataGridViewKM.EnableDoubleBuffer();   // cuộn bảng cho mượt

            bool en = StaticPool.language == "en-US";
            AppTheme.SetActionIcon(colEdit, IconChar.PenToSquare, AppTheme.EditIcon, en ? "Edit image" : "Sửa ảnh");
            AppTheme.SetActionIcon(colDelete, IconChar.TrashCan, AppTheme.DeleteIcon, en ? "Delete image" : "Xóa ảnh");
            Text = en ? "Register face" : "Đăng ký khuôn mặt";
            AppTheme.StyleGrid(dataGridViewKM);
            dataGridViewKM.ColumnHeadersDefaultCellStyle.Font = AppTheme.BaseFont;
            AppTheme.EnableActionColumns(dataGridViewKM);
            cbxGioiTinh.Items.Add(en ? "None" : "Chưa xác định");
            cbxGioiTinh.Items.Add(en ? "Male" : "Nam");
            cbxGioiTinh.Items.Add(en ? "Female" : "Nữ");
            for (int i = 1; i <= 5; i++) cbxSoLanNhanDangThanhCong.Items.Add(i.ToString());
            cbxLichMoCua.Items.Add(en ? "Common schedule" : "Lịch chung");
            if (en)
            {
                label1.Text = "Full name"; label2.Text = "Phone"; label3.Text = "Address"; label8.Text = "Note";
                label10.Text = "Group"; label12.Text = "Year of birth"; label13.Text = "Position"; label14.Text = "ID code";
                label15.Text = "Email"; label17.Text = "Department";
            }
            label36.Text = en ? "Information" : "Thông tin";
            label29.Text = en ? "Face images" : "Ảnh khuôn mặt";
            label23.Text = en ? "Registered images" : "Ảnh đã đăng ký";
            lblFaceHint.Text = en ? "double-click a row to edit the image" : "nhấp đúp một dòng để sửa ảnh";
            label24.Text = en ? "Main image" : "Ảnh chính";
            label7.Text = en ? "Secondary image (selected row)" : "Ảnh phụ (dòng đang chọn)";
            SttColumn.HeaderText = en ? "No." : "STT";
            LoaiAnhColumn.HeaderText = en ? "Type" : "Loại ảnh";
            btnThemAnhKM.Text = en ? "Add" : "Thêm";
            btnOK.Text = en ? "Save" : "Lưu";
            btnCancel.Text = en ? "Cancel" : "Hủy";
        }
        #endregion

        public void isChiXem()
        {
            panel2.Enabled = false;
            btnCancel.Enabled = btnOK.Enabled = false;
        }

        #region form load
        private void frmRegisterMonthlyTicket_Load(object sender, EventArgs e)
        {
            try
            {
                #region hiện đơn vị, chức vụ, niên khoá
                if (AppState.configs.dsPhongBan.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsPhongBan.Count; i++)
                    {
                        if (AppState.configs.dsPhongBan[i] != "")
                            cbxPhongBan.Items.Add(AppState.configs.dsPhongBan[i]);
                    }
                    cbxPhongBan.Items.Insert(0, "");
                }
                if (AppState.configs.dsChucVu.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsChucVu.Count; i++)
                    {
                        if (AppState.configs.dsChucVu[i] != "")
                            cbxChucVu.Items.Add(AppState.configs.dsChucVu[i]);
                    }
                    cbxChucVu.Items.Insert(0, "");
                }
                if (AppState.configs.dsNhom.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                    {
                        if (AppState.configs.dsNhom[i] != "")
                            cbxNhom.Items.Add(AppState.configs.dsNhom[i]);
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
                                ImageService.LoadAnh(jsonAnhXeThang.fileAnh, picAnhDoiTuongChinh);
                                ImageService.LoadAnh(jsonAnhXeThang.fileAnh + "KM.jpg", picAnhKMChinh);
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
                                txtDSCuaDuocMo.Text += AppState.configs.cameras[Convert.ToInt16(indexCameraMoCua[i])].TextOverlay + "; ";
                            }
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmRegisterMonthlyTicket_Load", ex);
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
                for (int i = 0; i < DoorScheduleService.lichMoCuas.Count; i++)
                {
                    cbxLichMoCua.Items.Add(DoorScheduleService.lichMoCuas[i].TenLich);
                }
                if (nhanVien.IDLichMoCua == -1)
                    cbxLichMoCua.SelectedIndex = 0;
                else
                {
                    LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                        cbxLichMoCua.Text = lichMoCua.TenLich;
                }

                if (nhanVien.NguongChonTrackbarDoiChieu == -1)
                {
                    radDiemDoiChieuMacDinh.Checked = true;
                    radDiemDoiChieuRieng.Checked = false;
                    panelGioiHan.Enabled = false;

                    trackBar1.Value = AppState.configs.nguongChonTrackbarDoiChieu;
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
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmRegisterMonthlyTicket_Load", ex);
            }
        }
        #endregion

        #region hienAnh Thumbnail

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
                        faceInfo.FileAnhKM = fileAnh + "KM.jpg";
                        flpDSAnhKM.Controls.Add(faceInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienAnhThumbnail", ex);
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
                    LichMoCua lichMoCua = DoorScheduleService.lichMoCuas.GetLichMoCuaByTenLich(cbxLichMoCua.Text);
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

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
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
                ImageService.CreateImageFolder_DKXeThang();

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
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh);
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh);
                        }
                    }

                    dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, frm.JsonAnhKhuonMat.fileAnh);

                    if (loaiAnh == "")
                    {
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu);
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu);
                    }

                    HienAnhThumbnail();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnThemAnhKM_Click", ex);
            }
        }

        private void dataGridViewKM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                picAnhDoiTuongPhu.Image = null;
                picAnhKMPhu.Image = null;

                string colName = e.ColumnIndex >= 0 ? dataGridViewKM.Columns[e.ColumnIndex].Name : "";
                bool isEdit = colName == "colEdit", isDelete = colName == "colDelete";

                // Click vào tiêu đề cột / vùng trống / grid chưa có dòng thì CurrentRow = null
                if (dataGridViewKM.CurrentRow == null || e.RowIndex < 0)
                    return;

                if (dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value.ToString() == "")
                {
                    string fileAnh = dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value.ToString();
                    ImageService.LoadAnh(fileAnh, picAnhDoiTuongPhu);
                    ImageService.LoadAnh(fileAnh + "KM.jpg", picAnhKMPhu);
                }

                if (isEdit) btnSuaAnhKM_Click(null, null);
                else if (isDelete) btnXoaAnhKM_Click(null, null);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridViewKM_CellClick", ex);
            }
        }

        private void btnSuaAnhKM_Click(object sender, EventArgs e)
        {
            try
            {
                //tao folder
                ImageService.CreateImageFolder_DKXeThang();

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
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh);
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh);
                        }
                    }
                    byte[] dacdiemAnh = null;
                    ImageService.layDacDiem(frm.JsonAnhKhuonMat.fileAnh + "DacDiemAI", ref dacdiemAnh);
                    if (dacdiemAnh != null)
                        chatLuongAnh = StaticPool.language != "en-US" ? "Tốt" : "Good";

                    //cập nhật vào thông tin cũ
                    dataGridViewKM.CurrentRow.Cells["ChatLuongAnhColumn"].Value = chatLuongAnh;
                    dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value = loaiAnh;
                    dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value = frm.JsonAnhKhuonMat.fileAnh;

                    if (loaiAnh == "")
                    {
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu);
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu);
                    }

                    HienAnhThumbnail();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnSuaAnhKM_Click", ex);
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
                        ImageService.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString(), picAnhDoiTuongPhu);
                        ImageService.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString() + "KM.jpg", picAnhKMPhu);
                    }

                    HienAnhThumbnail();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXoaAnhKM_Click", ex);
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienAnhDangKyNhanh", ex);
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
                            txtDSCuaDuocMo.Text += AppState.configs.cameras[Convert.ToInt16(indexCameraMoCua[i])].TextOverlay + "; ";
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnChonCuaMo_Click", ex);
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
