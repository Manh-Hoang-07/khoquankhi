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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Sites;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Forms.Employees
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
            dataGridViewKM.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);
            if (StaticPool.language == "en-US")
            {
                Text = "Person information";
                lblSectionInfo.Text = "Person details";
                label1.Text = "Full name";
                label15.Text = "Case";
                label16.Text = "Unit to alert";
                label8.Text = "Note";
                label12.Text = "Year of birth";
                label14.Text = "Alias";
                label3.Text = "Address";
                label18.Text = "Group";
                lblSectionFace.Text = "Face images";
                lblFaceHint.Text = "double-click a row to edit the image";
                label24.Text = "Main image";
                label7.Text = "Other image (selected row)";
                label23.Text = "Registered images";
                SttColumn.HeaderText = "No";
                LoaiAnhColumn.HeaderText = "Type";
                FileAnhColumn.HeaderText = "Face image file";
                btnThemAnhKM.Text = "Add";
                btnSuaAnhKM.Text = "Edit";
                btnXoaAnhKM.Text = "Delete";
                btnOK.Text = "Save";
                btnCancel.Text = "Cancel";
            }
        }
        #endregion

        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();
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
                }
                if (AppState.configs.dsChucVu.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsChucVu.Count; i++)
                    {
                        if (AppState.configs.dsChucVu[i] != "")
                            cbxChucVu.Items.Add(AppState.configs.dsChucVu[i]);
                    }
                }
                if (AppState.configs.dsNhom.Count > 0)
                {
                    for (int i = 0; i < AppState.configs.dsNhom.Count; i++)
                    {
                        if (AppState.configs.dsNhom[i] != "")
                            cbxNhom.Items.Add(AppState.configs.dsNhom[i]);
                    }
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
                txtBietDanh.Text = nhanVien.BietDanh;
                txtVuViec.Text = nhanVien.VuViec;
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
                                ImageService.LoadAnh(jsonAnhXeThang.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                                ImageService.LoadAnh(jsonAnhXeThang.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                            }
                        }

                        dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, jsonAnhXeThang.fileAnh);
                    }
                }
                #endregion

                if (fileAnhBoSungNhanh != "")
                {
                    dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, "", fileAnhBoSungNhanh);
                    ImageHelper.SetImage(picAnhDoiTuongPhu, ImageHelper.LoadNoLock(fileAnhBoSungNhanh));
                    ImageHelper.SetImage(picAnhKMPhu, ImageHelper.LoadNoLock(fileAnhBoSungNhanh + "KM.jpg"));
                    dataGridViewKM.CurrentCell = dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells[0];
                }
                else if (listFileAnhBoSungNhanh.Count > 0)
                {
                    for (int i = 0; i < listFileAnhBoSungNhanh.Count; i++)
                    {
                        dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, "", listFileAnhBoSungNhanh[i]);
                        ImageHelper.SetImage(picAnhDoiTuongPhu, ImageHelper.LoadNoLock(listFileAnhBoSungNhanh[i]));
                        ImageHelper.SetImage(picAnhKMPhu, ImageHelper.LoadNoLock(listFileAnhBoSungNhanh[i] + "KM.jpg"));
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
                            string[] tenCamera = MonitorPointService.LoadTenCameraMoCua();
                            for (int i = 0; i < indexCameraMoCua.Length; i++)
                            {
                                txtDSCuaDuocMo.Text += tenCamera[Convert.ToInt16(indexCameraMoCua[i])] + "; ";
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
                flpDSAnhKM.Controls.ClearAndDispose();

                if(dataGridViewKM.Rows.Count > 0)
                {
                    for (int i = 0; i < dataGridViewKM.Rows.Count; i++)
                    {
                        string fileAnh = dataGridViewKM.Rows[i].Cells["FileAnhColumn"].Value.ToString();
                
                        panelKhuonMat faceInfo = new panelKhuonMat();
                        faceInfo.ipMayXuLy = Configuration.IPMayChu;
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
                nhanVien.ChucVu = cbxChucVu.Text;
                nhanVien.Nhom = cbxNhom.Text;

                nhanVien.PhongBan = cbxPhongBan.Text;
                nhanVien.GhiChu = txtGhiChu.Text;
                nhanVien.IsKhoaNhanVien = chkKhoaNhanVien.Checked;
                nhanVien.GioiTinh = cbxGioiTinh.SelectedIndex;
                nhanVien.ADAcount = txtAdacount.Text;

                nhanVien.NamSinh = txtNamSinh.Text;
                nhanVien.BietDanh = txtBietDanh.Text;
                nhanVien.VuViec = txtVuViec.Text;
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
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                        }
                    }
  
                    dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, loaiAnh, frm.JsonAnhKhuonMat.fileAnh);

                    if (loaiAnh == "")
                    {
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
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

                if (dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value.ToString() == "")
                {
                    string fileAnh = dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value.ToString();
                    ImageService.LoadAnh(fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                    ImageService.LoadAnh(fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
                }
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
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongChinh, Configuration.IPMayChu);
                            ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMChinh, Configuration.IPMayChu);
                        }
                    }
                    byte[] dacdiemAnh = null;
                    ImageService.layDacDiem(frm.JsonAnhKhuonMat.fileAnh + "DacDiemAI", ref dacdiemAnh);
                    if (dacdiemAnh != null)
                        chatLuongAnh = StaticPool.language != "en-US" ? "Tốt" : "Good";


                    dataGridViewKM.CurrentRow.Cells["ChatLuongAnhColumn"].Value = chatLuongAnh;
                    dataGridViewKM.CurrentRow.Cells["LoaiAnhColumn"].Value = loaiAnh;
                    dataGridViewKM.CurrentRow.Cells["FileAnhColumn"].Value = frm.JsonAnhKhuonMat.fileAnh;

                    if (loaiAnh == "")
                    {
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh, picAnhDoiTuongPhu, Configuration.IPMayChu);
                        ImageService.LoadAnh(frm.JsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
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
                        ImageService.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString(), picAnhDoiTuongPhu, Configuration.IPMayChu);
                        ImageService.LoadAnh(dataGridViewKM.Rows[dataGridViewKM.RowCount - 1].Cells["FileAnhColumn"].Value.ToString() + "KM.jpg", picAnhKMPhu, Configuration.IPMayChu);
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
                dataGridViewKM.Rows.Add(dataGridViewKM.RowCount + 1, StaticPool.language != "en-US" ? "Ảnh chính" : "Main image", "Tốt", fileAnh);
                ImageHelper.SetImage(picAnhDoiTuongChinh, ImageHelper.LoadNoLock(fileAnh));
                ImageHelper.SetImage(picAnhKMChinh, ImageHelper.LoadNoLock(fileAnh + "KM.jpg"));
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
                        string[] tenCamera = MonitorPointService.LoadTenCameraMoCua();
                        for (int i = 0; i < indexCameraMoCua.Length; i++)
                        {
                            txtDSCuaDuocMo.Text += tenCamera[Convert.ToInt16(indexCameraMoCua[i])] + "; ";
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
                if (txtDSCuaDuocMo.Text == "Tất cả")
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