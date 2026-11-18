using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.Video.Tools;
using SilverSea.Untilities;

//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
using Newtonsoft.Json;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace STM_AnNinh
{
    public partial class frmDanhSachNguoiCB : Form
    {
        private string printTitle1 = "";
        private string printTitle2 = "";

        public bool isCoThayDoi = false;

        #region constructor
        public frmDanhSachNguoiCB()
        {
            InitializeComponent();
            
            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

        }

        #endregion

        #region form load
        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;
        bool isHienBaoCaoKhiMoLen = false;
        public string fileAnhBoSungNhanh = "";
        public List<string> listFileAnhBoSungNhanh = new List<string>();
        public NhanVien nhanVien = new NhanVien();
        public bool isChonNhanVien = false;
        private void frmRegisterMonthlyTickets_Load(object sender, EventArgs e)
        {
            cbxCuaDuocMo.SelectedIndex = 0;
            btnAdd.Enabled = btnImportFromExcels.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");
            btnEdit.Enabled = btnDoiTenNhom.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True");
            btnDelete.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Xoa=True");

            panelTacVu.Enabled = true;

            pageRows = MainForm.configs.soBanGhiPhanTrang;

            dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            cbxPhongBan.Items.Add(StaticPool.language != "en-US" ? "TẤT CẢ" : "---ALL---");
            if (MainForm.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
                {
                    if (MainForm.configs.dsPhongBan[i] != "")
                        cbxPhongBan.Items.Add(MainForm.configs.dsPhongBan[i]);
                }
            }

            cbxNhom.Items.Add(StaticPool.language != "en-US" ? "TẤT CẢ" : "---ALL---");
            if (MainForm.configs.dsNhom.Count > 0)
            {

                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
                }
            }
            cbxNhom.SelectedIndex = 0;

            if (MainForm.configs.soBanGhiPhanTrang >= 10000000)
            {
                toolStripPaging.Visible = false;
                dataGridView.Height = 896;
                cbxPhongBan.SelectedIndex = 1;

            }
            else cbxPhongBan.SelectedIndex = 0;

            cbxChucVu.Items.Add(StaticPool.language != "en-US" ? "TẤT CẢ" : "---ALL---");
            if (MainForm.configs.dsChucVu.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsChucVu.Count; i++)
                {
                    if (MainForm.configs.dsChucVu[i] != "")
                        cbxChucVu.Items.Add(MainForm.configs.dsChucVu[i]);
                }
            }
            cbxChucVu.SelectedIndex = 0;

            cbxTrangThai.SelectedIndex = 0;

            if (isChonNhanVien)
            {
                panelTacVu.Visible = false;
                lblChonMatThe.Visible = true;
                lblChonMatThe.Text = StaticPool.language != "en-US" ? "KÍCH ĐÚP ĐỂ CHỌN ĐỐI TƯỢNG" : "DOUBLE CLICK TO SELECT FACE";
            }

            isHienBaoCaoKhiMoLen = true;

            //if (!MainForm.configs.localReport)
            //{
            //    panelTacVu.Enabled = false;
            //}
            btnFind_Click(null, null);

        }
        #endregion


        #region add
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
            {
                frmChiTietNguoiCB frm = new frmChiTietNguoiCB();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (MainForm.configs.AddNhanVien(frm.ThongTinNhanVien))
                    {
                        hienNhanVienMoiThem(frm.ThongTinNhanVien);
                        isCoThayDoi = true;
                    }
                }
            }
        }
        #endregion

        #region edit
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    if (dataGridView.RowCount > 0)
                    {
                        NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(dataGridView.CurrentRow.Cells["IDColumn"].Value.ToString()));
                        if (nhanVien != null)
                        {
                            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                            frm.ThongTinNhanVien = nhanVien;
                            frm.listFileAnhBoSungNhanh = listFileAnhBoSungNhanh;
                            frm.fileAnhBoSungNhanh = fileAnhBoSungNhanh;

                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                if (MainForm.configs.EditNhanVien(frm.ThongTinNhanVien))
                                {
                                    hienNhanVienSua(frm.ThongTinNhanVien, dataGridView.CurrentRow);
                                    isCoThayDoi = true;
                                }
                            }
                        }
                        else
                            MessageBox.Show("a");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Xoa=True"))
            {
                if (dataGridView.RowCount > 0)
                {
                    string thongBao = StaticPool.language != "en-US" ? "Bạn có chắc xoá thông tin này?" : "Are you sure to delete this face?";
                    if (dataGridView.SelectedRows.Count > 1)
                        thongBao = StaticPool.language != "en-US" ? "Bạn có chắc xoá thông tin của " + dataGridView.SelectedRows.Count + " đối tượng này?" : "Are you sure to delete these " + dataGridView.SelectedRows.Count + " faces?";
                    frmQuestion frmQ = new frmQuestion();
                    frmQ.Message = thongBao;
                    if (frmQ.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(row.Cells["IDColumn"].Value.ToString()));
                    
                            if (nhanVien != null)
                            {
                                if (MainForm.configs.DeleteNhanVien(nhanVien))
                                {
                                    dataGridView.Rows.RemoveAt(row.Index);
                                    picAnhKM.Image = null;
                                    isCoThayDoi = true;
                                    //frmQuestion frm2 = new frmQuestion();
                                    //frm2.Message = "Có xóa ảnh đăng ký tương ứng không?";
                                    //if(frm2.ShowDialog() == DialogResult.OK)
                                    //{
                                    //    try
                                    //    {
                                    //        if (File.Exists(nhanVien.FileAnhKhuonMatChinh))
                                    //            File.Delete(nhanVien.FileAnhKhuonMatChinh);
                                    //        if (File.Exists(nhanVien.FileAnhKhuonMatChinh + "KM.jpg"))
                                    //            File.Delete(nhanVien.FileAnhKhuonMatChinh + "KM.jpg");
                                    //        if (File.Exists(nhanVien.FileAnhKhuonMatChinh + "DacDiem"))
                                    //            File.Delete(nhanVien.FileAnhKhuonMatChinh + "DacDiem");

                                    //        if (nhanVien.ThongTinKhuonMat.Count > 0)
                                    //        {
                                    //            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                                    //            {
                                    //                if (File.Exists(nhanVien.ThongTinKhuonMat[i].fileAnh))
                                    //                    File.Delete(nhanVien.ThongTinKhuonMat[i].fileAnh);
                                    //                if (File.Exists(nhanVien.ThongTinKhuonMat[i].fileAnh + "KM.jpg"))
                                    //                    File.Delete(nhanVien.ThongTinKhuonMat[i].fileAnh + "KM.jpg");
                                    //                if (File.Exists(nhanVien.ThongTinKhuonMat[i].fileAnh + "DacDiem"))
                                    //                    File.Delete(nhanVien.ThongTinKhuonMat[i].fileAnh + "DacDiem");
                                    //            }
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        //MessageBox.Show(ex.ToString());
                                    //    }                                      
                                        
                                    //}    
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region close
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region data grid view event

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (isChonNhanVien)
                {
                    int idTheVip = Convert.ToInt32(dataGridView.CurrentRow.Cells["IDColumn"].Value.ToString());
                    nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idTheVip);
                    if (nhanVien != null)
                        this.DialogResult = DialogResult.OK;
                }
                else
                    btnEdit_Click(null, null);
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                UpdateStatus();
            }
        }
        #endregion

        #region update status
        private void UpdateStatus()
        {
            btnAdd.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");
            btnImportFromExcels.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True");

            if (dataGridView.RowCount > 0)
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True");
                btnDelete.Enabled = MainForm.configs.currentUser.QuanLyNhanVien.Contains("Xoa=True");
                btnExcel.Enabled = true;
                if (dataGridView.CurrentRow != null)
                {
                    string path = "";
                    //if (MainForm.configs.localReport)
                    //{
                        path = dataGridView.CurrentRow.Cells["FileAnhChinhColumn"].Value.ToString();
                    //}
                    //else
                    //{
                    //    path = MainForm.configs.ConvertPathImageToNetworkLink(dataGridView.CurrentRow.Cells["FileAnhChinhColumn"].Value.ToString(), MainForm.configs.ipMayChuLuuAnh);
                    //}
                    MainForm.configs.LoadAnh(path, picAnhKM, Configuration.IPMayChu);
                }
                else
                    picAnhKM.Image = null;
            }
            else
            {
                btnEdit.Enabled = btnDoiTenNhom.Enabled = false;
                btnDelete.Enabled = false;
                btnExcel.Enabled = false;
                picAnhKM.Image = null;
            }
        }
        #endregion

        //#region if a key press
        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    const int WM_KEYDOWN = 0x100;
        //    const int WM_SYSKEYDOWN = 0x104;

        //    if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
        //    {
        //        switch (keyData)
        //        {
        //            case Keys.End:
        //                if (MainForm.configs.currentUser.QuanLyTheCanBo.Contains("Xoa=True"))
        //                    btnDelete_Click(null, null);
        //                break;
        //        }
        //    }

        //    return base.ProcessCmdKey(ref msg, keyData);
        //}
        //#endregion

        #region import from excels
        private void btnImportFromExcels_Click(object sender, EventArgs e)
        {
            ////frmImportDSNV frm = new frmImportDSNV();
            //frmImportSiteData frm = new frmImportSiteData();
            ////frm.isDSNhanVien = true;
            //frm.ShowDialog();
            //btnFind_Click(null, null);
            //isCoThayDoi = true;
        }
        #endregion

        #region export to excels
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                ExportDGV.PrintTitle = lblTieuDe.Text;
                ExportDGV.PrintTitleDetail1 = printTitle1;
                ExportDGV.PrintTitleDetail2 = printTitle2;
                ExportDGV.CompanyName = MainForm.configs.companyName;
                ExportDGV.CompanyAddress = MainForm.configs.companyAddress;
                ExportDGV.IsLanscape = true;
                ExportDGV.FastExport = false;
                ExportDGV.HeaderHeight = 30;
                ExportDGV.DisplayPrintOption = true;
                ExportDGV.PrintDateTime = false;
                ExportDGV.PrintNotice = false;
                ExportDGV.FitToPageWidth = false;
                ExportDGV.Export(dataGridView);
            }
        }
        #endregion

        #region print preview
        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                PrintDGV.PrintTitle = StaticPool.language != "en-US" ? "DANH SÁCH QUẢN LÝ ĐỐI TƯỢNG" : "WATCHLIST";
                PrintDGV.PrintTitleDetail1 = printTitle1;
                PrintDGV.PrintTitleDetail2 = printTitle2;
                PrintDGV.CompanyAddress = MainForm.configs.companyAddressReport;
                PrintDGV.CompanyName = MainForm.configs.companyNameReport;
                PrintDGV.IsLandscape = true;
                PrintDGV.FitToPageWidth = true;
                PrintDGV.HeaderHeight = 50;
                PrintDGV.DisplayPrintOption = true;
                PrintDGV.PrintDateTime = true;
                PrintDGV.PrintNotice = true;
                PrintDGV.Print(dataGridView);
            }
        }
        #endregion

        #region form closing
        private void frmRegisterMonthlyTickets_FormClosing(object sender, FormClosingEventArgs e)
        {
            //btnUpdateLane_Click(null, null);
        }
        #endregion


        private int tongsoBanGhi = 0;
        private bool isStopTaiDuLieu = false;
        private string currentCommand = "";
        private Dictionary<string, object> currentParams = new Dictionary<string, object>();
        private DataTable currentDataTable = new DataTable();
        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {           
                if (isHienBaoCaoKhiMoLen)
                {
                    dataGridView.Rows.Clear();
                    picAnhKM.Image = null;
                    currentDataTable.Clear();
                    string commandDK = "";
                    var prm = new Dictionary<string, object>();
                    #region commandDK
                    if (cbxChucVu.SelectedIndex > 0)
                    {
                        commandDK += " and position = @p10"; prm["p10"] = cbxChucVu.Text;
                    }
                    if (cbxPhongBan.SelectedIndex > 0)
                    {
                        commandDK += " and department = @p11"; prm["p11"] = cbxPhongBan.Text;
                    }
                    if (cbxNhom.SelectedIndex > 0)
                    {
                        commandDK += " and group_name = @p12"; prm["p12"] = cbxNhom.Text;
                    }

                    if (txtHoTen.Text != "")
                    {
                        commandDK += " and full_name ilike @p1"; prm["p1"] = "%" + txtHoTen.Text + "%";
                    }
                    if (txtNamSinh.Text != "")
                    {
                        commandDK += " and birth_year ilike @p2"; prm["p2"] = "%" + txtNamSinh.Text + "%";
                    }
                    if (txtBietDanh.Text != "")
                    {
                        commandDK += " and alias ilike @p3"; prm["p3"] = "%" + txtBietDanh.Text + "%";
                    }
                    if (txtVuViec.Text != "")
                    {
                        commandDK += " and case_name ilike @p4"; prm["p4"] = "%" + txtVuViec.Text + "%";
                    }
                    if (txtDonViCanCanhBao.Text != "")
                    {
                        commandDK += " and alert_unit ilike @p5"; prm["p5"] = "%" + txtDonViCanCanhBao.Text + "%";
                    }
                    if (txtGhiChu.Text != "")
                    {
                        commandDK += " and note ilike @p6"; prm["p6"] = "%" + txtGhiChu.Text + "%";
                    }



                    if (txtDienThoai.Text != "")
                    {
                        commandDK += " and phone ilike @p7"; prm["p7"] = "%" + txtDienThoai.Text + "%";
                    }
                    if (txtMSNV.Text != "")
                    {
                        commandDK += " and employee_code ilike @p8"; prm["p8"] = "%" + txtMSNV.Text + "%";
                    }

                    if (cbxTrangThai.SelectedIndex > 0)
                    {
                        if (cbxTrangThai.SelectedIndex == 1)//bình thường
                            commandDK += " and is_locked = '0'";
                        else if (cbxTrangThai.SelectedIndex == 2)//bị khoá
                            commandDK += " and is_locked = '1'";
                    }

                    if (txtDiaChi.Text != "")
                    {
                        commandDK += " and address ilike @p9"; prm["p9"] = "%" + txtDiaChi.Text + "%";
                    }

                    
                    #endregion

                    currentCommand = "select * from tbl_employees where ID >= 0 " + commandDK + " order by ID";
                    currentParams = prm;

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    currentDataTable = new DataTable();

                    //lay gia tri cua tong;
                    object ob = MainForm.configs.GetValue("Select count(ID) from tbl_employees where ID >= 0 " + commandDK + "", prm);
                    if (ob != null)
                    {
                        tongsoBanGhi = Convert.ToInt32(ob.ToString());
                    }

                    if (tongsoBanGhi > 0)
                    {
                        toolStripPaging.Enabled = true;
                        pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        isStopTaiDuLieu = false;
                        //if (!taiDuLieuTuSQL_Worker.IsBusy)
                        //    taiDuLieuTuSQL_Worker.RunWorkerAsync();
                        //timerTaiDuLieu.Start();

                        currentDataTable = MainForm.configs.GetTable(currentCommand, currentParams);

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        MainForm.configs.SetControlPropertyValue(lblNumberRecord, "Text", tongsoBanGhi.ToString("n0"));

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (dataGridView.RowCount == 0)
                        {
                            currentPage = 1;
                            refreshPagination();
                            rebindGridForPageChange();
                        }
                        picLoading.Visible = false;
                    }

                    lblNumberRecord.Text = tongsoBanGhi.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void hienNhanVienMoiThem(NhanVien nhanVien)
        {
            try
            {

                string trangThai = "";
                if (nhanVien.IsKhoaNhanVien)
                    trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";

                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                if (nhanVien.GioiTinh == 0)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                }
                else if (nhanVien.GioiTinh == 1)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                }
                else if (nhanVien.GioiTinh == 2)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                }

                string lichMoCuaString = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                if (nhanVien.IDLichMoCua == -1)
                    lichMoCuaString = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                else
                {
                    LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                    {
                        lichMoCuaString = lichMoCua.TenLich;
                    }
                }

                dataGridView.Rows.Add(dataGridView.RowCount + 1, nhanVien.ID, nhanVien.HoTen, nhanVien.BienSo, nhanVien.NamSinh, nhanVien.BietDanh, nhanVien.VuViec, nhanVien.DonViCanCanhBao, nhanVien.DienThoai, nhanVien.MaSoNhanVien, gioiTinh, nhanVien.ChucVu, nhanVien.PhongBan, lichMoCuaString, nhanVien.DiaChi, trangThai, nhanVien.ADAcount, nhanVien.GhiChu, nhanVien.FileAnhKhuonMatChinh, nhanVien.Nhom);

                if (trangThai != "")
                    dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;

                dataGridView.CurrentCell = dataGridView[0, dataGridView.RowCount - 1];
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void hienNhanVienSua(NhanVien nhanVien, DataGridViewRow row)
        {
            try
            {
                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                if (nhanVien.GioiTinh == 0)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                }
                else if (nhanVien.GioiTinh == 1)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                }
                else if (nhanVien.GioiTinh == 2)
                {
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                }

                row.Cells["HoTenColumn"].Value = nhanVien.HoTen;
                row.Cells["BienSoColumn"].Value = nhanVien.BienSo;
                row.Cells["DienThoaiColumn"].Value = nhanVien.DienThoai;
                row.Cells["MaSoNhanVienColumn"].Value = nhanVien.MaSoNhanVien;
                row.Cells["GioiTinhColumn"].Value = gioiTinh;
                row.Cells["ChucVuColumn"].Value = nhanVien.ChucVu;
                row.Cells["PhongBanColumn"].Value = nhanVien.PhongBan;
                row.Cells["DiaChiColumn"].Value = nhanVien.DiaChi;
                row.Cells["NhomColumn"].Value = nhanVien.Nhom;
                row.Cells["NamSinhColumn"].Value = nhanVien.NamSinh;
                row.Cells["BietDanhColumn"].Value = nhanVien.BietDanh;
                row.Cells["VuViecColumn"].Value = nhanVien.VuViec;
                row.Cells["DonViCanCanhBaoColumn"].Value = nhanVien.DonViCanCanhBao;

                if (nhanVien.IsKhoaNhanVien)
                {
                    row.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                }
                else
                {
                    row.Cells["TrangThaiColumn"].Value = "";
                }
                row.Cells["ADAcountColumn"].Value = nhanVien.ADAcount;
                row.Cells["GhiChuColumn"].Value = nhanVien.GhiChu;
                row.Cells["FileAnhChinhColumn"].Value = nhanVien.FileAnhKhuonMatChinh;

                if (nhanVien.IsKhoaNhanVien)
                    row.DefaultCellStyle.BackColor = Color.DarkGray;

                if (nhanVien.IDLichMoCua == -1)
                    row.Cells["LichMoCuaColumn"].Value = StaticPool.language != "en-US" ? "Lịch chung" : "Common";
                else
                {
                    LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                    if (lichMoCua != null)
                    {
                        row.Cells["LichMoCuaColumn"].Value = lichMoCua.TenLich;
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void cbxPhongBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFind_Click(null, null);
        }

        private void cbxChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFind_Click(null, null);

        }

        private void rebindGridForPageChange()
        {
            try
            {
                dataGridView.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= currentDataTable.Rows.Count)
                        break;

                    DataRow dtr = currentDataTable.Rows[i];
                    string trangThai = "";
                    if (Convert.ToBoolean(dtr["is_locked"].ToString()))
                        trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                    string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    if (Convert.ToInt16(dtr["gender"].ToString()) == 0)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                    }
                    else if(Convert.ToInt16(dtr["gender"].ToString()) == 1)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    }
                    else if (Convert.ToInt16(dtr["gender"].ToString()) == 2)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                    }

                    string lichMoCuaString = "Lịch chung";
                    if (dtr["door_schedule_id"].ToString() != "-1")
                    {
                        LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(Convert.ToInt32(dtr["door_schedule_id"].ToString()));
                        if (lichMoCua != null)
                            lichMoCuaString = lichMoCua.TenLich;
                    }
                    string namSinh = dtr["birth_year"].ToString();
                    string bietDanh = dtr["alias"].ToString();
                    string vuViec = dtr["case_name"].ToString();
                    string donViCanCanhBao = dtr["alert_unit"].ToString();
                    string tenNhom = dtr["group_name"].ToString();
                    dataGridView.Rows.Add((i+1).ToString(), dtr["id"].ToString(), dtr["full_name"].ToString(), dtr["plate_number"].ToString(), namSinh, bietDanh, vuViec, donViCanCanhBao, dtr["phone"].ToString(), dtr["employee_code"].ToString(), gioiTinh, dtr["position"].ToString(), dtr["department"].ToString(), lichMoCuaString, dtr["address"].ToString(), trangThai, dtr["ad_account"].ToString(), dtr["note"].ToString(), dtr["main_face_image_file"].ToString(), tenNhom);

                    if (Convert.ToBoolean(dtr["is_locked"].ToString()))
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.DarkGray;

                }
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        //Method that handles the pagination button clicks
        private void ToolStripButtonClick(object sender, EventArgs e)
        {
            try
            {
                picLoading.Visible = true;

                ToolStripButton ToolStripButton = ((ToolStripButton)sender);

                //Determining the current page
                if (ToolStripButton == btnBackward)
                    currentPage--;
                else if (ToolStripButton == btnForward)
                    currentPage++;
                else if (ToolStripButton == btnLast)
                    currentPage = pagesCount;
                else if (ToolStripButton == btnFirst)
                    currentPage = 1;
                else
                    currentPage = Convert.ToInt32(ToolStripButton.Text, CultureInfo.InvariantCulture);

                if (currentPage < 1)
                    currentPage = 1;
                else if (currentPage > pagesCount)
                    currentPage = pagesCount;

                //Rebind the Datagridview with the data.
                rebindGridForPageChange();

                //Change the pagiantions buttons according to page number
                refreshPagination();

                picLoading.Visible = false;

            }
            catch (Exception) { }
        }

        private void refreshPagination()
        {
            ToolStripButton[] items = new ToolStripButton[] { toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5 };

            //pageStartIndex contains the first button number of pagination.
            int pageStartIndex = 1;

            if (pagesCount > 5 && currentPage > 2)
                pageStartIndex = currentPage - 2;

            if (pagesCount > 5 && currentPage > pagesCount - 2)
                pageStartIndex = pagesCount - 4;

            for (int i = pageStartIndex; i < pageStartIndex + 5; i++)
            {
                if (i > pagesCount)
                {
                    items[i - pageStartIndex].Visible = false;
                }
                else
                {
                    items[i - pageStartIndex].Visible = true;

                    //Changing the page numbers
                    items[i - pageStartIndex].Text = i.ToString(CultureInfo.InvariantCulture);
                }
            }

            //Enabling or Disalbing pagination first, last, previous , next buttons
            if (currentPage == 1)
                btnBackward.Enabled = btnFirst.Enabled = false;
            else
                btnBackward.Enabled = btnFirst.Enabled = true;

            if (currentPage == pagesCount)
                btnForward.Enabled = btnLast.Enabled = false;
            else
                btnForward.Enabled = btnLast.Enabled = true;

            for (int i = 0; i < toolStripPaging.Items.Count; i++)
            {
                if (toolStripPaging.Items[i].Text == currentPage.ToString())
                    toolStripPaging.Items[i].BackColor = Color.Green;
                else
                    toolStripPaging.Items[i].BackColor = Color.White;

            }
        }

        private void timerTaiDuLieu_Tick(object sender, EventArgs e)
        {
            //try
            //{
            //    if (isStopTaiDuLieu)
            //    {
            //        taiDuLieuTuSQL_Worker.CancelAsync();
            //        dataGridView.Rows.Clear();
            //        currentDataTable = new DataTable();
            //        picLoading.Visible = false;
            //    }
            //    else
            //    {
            //        if (currentDataTable.Rows.Count < tongsoBanGhi)
            //        {
            //            picLoading.Visible = true;
            //            if (!taiDuLieuTuSQL_Worker.IsBusy)
            //                taiDuLieuTuSQL_Worker.RunWorkerAsync();
            //        }
            //        else
            //        {
            //            picLoading.Visible = false;
            //            timerTaiDuLieu.Stop();
            //        }

            //        if (dataGridView.RowCount == 0 && currentDataTable.Rows.Count >= MainForm.configs.soBanGhiPhanTrang)
            //        {
            //            currentPage = 1;
            //            refreshPagination();
            //            rebindGridForPageChange();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void taiDuLieuTuSQL_Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (!worker.CancellationPending)
                {
                    if (currentCommand != "")
                    {
                        Configuration.logger.Information(currentCommand);
                        currentDataTable = MainForm.configs.GetTable(currentCommand, currentParams);      

                        if (currentDataTable == null)
                            currentDataTable = new DataTable();

                        tongsoBanGhi = currentDataTable.Rows.Count;
                        if (tongsoBanGhi > 0)
                        {
                            pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                        }
                        MainForm.configs.SetControlPropertyValue(lblNumberRecord, "Text", tongsoBanGhi.ToString("n0"));
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void taiDuLieuTuSQL_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                tongsoBanGhi = currentDataTable.Rows.Count;
                if (dataGridView.RowCount == 0)
                {
                    currentPage = 1;
                    refreshPagination();
                    rebindGridForPageChange();
                }
                picLoading.Visible = false;

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void lblTieuDe_DoubleClick(object sender, EventArgs e)
        {
            //button1.Visible = true;
            if(MainForm.configs.ipMayTinh == Configuration.IPMayChu)
                btnDongBoElastic.Visible = !btnDongBoElastic.Visible;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;

            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnFind_Click(null, null);
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnKhoaNhanVien_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    string tieuDe = (StaticPool.language != "en-US" ? "MỞ/KHOÁ THÔNG TIN " : "LOCK/UNLOCK ") + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = StaticPool.language != "en-US" ? "MỞ/KHOÁ THÔNG TIN HÀNG LOẠT" : "LOCK/UNLOCK ALL";
                    }

                    int soNhanVienThayDoi = 0;
                    frmMoKhoaNhanVien frm = new frmMoKhoaNhanVien();
                    frm.DatTieuDe = tieuDe;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));

                            //#region lấy các giá trị cũ đưa vào LOG
                            //Int64 id_NhanVien_Cu = nhanVien.ID;
                            //bool isKhoaNhanvien_Cu = nhanVien.IsKhoaNhanVien;
                            //string tenNhanVien_Cu = nhanVien.HoTen;
                            //#endregion


                            nhanVien.IsKhoaNhanVien = frm.IsKhoaNhanVien;
                            if (MainForm.configs.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IsKhoaNhanVien)
                                {
                                    dtr.DefaultCellStyle.BackColor = Color.DarkGray;
                                    dtr.Cells["TrangThaiColumn"].Value = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                                }
                                else
                                {
                                    dtr.DefaultCellStyle.BackColor = Color.White;
                                    dtr.Cells["TrangThaiColumn"].Value = "";
                                }
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;
                        //MainForm.configs.UpdateCapNhapThongTin();

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = StaticPool.language != "en-US" ? "BẠN VỪA THAY ĐỔI TRẠNG THÁI CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG." : "YOU HAVE CHANGED THE STATUS FOR " + soNhanVienThayDoi.ToString("n0") + " OBJECTS.";
                            frmM.ShowDialog();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnGioiHanMoCua_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    string tieuDe = StaticPool.language != "en-US" ? "GIỚI HẠN MỞ CỬA ĐỐI TƯỢNG " : "Opening Limit of " + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = StaticPool.language != "en-US" ? "GIỚI HẠN MỞ CỬA ĐỐI TƯỢNG HÀNG LOẠT" : "Opening Time Limit for All Objects";
                    }

                    int soNhanVienThayDoi = 0;
                    frmChonCamMoCua frm = new frmChonCamMoCua();
                    frm.HienTatCaCamera = true;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));
                           
                            if (frm.IsTatCaCamera)
                            {
                                nhanVien.IsGioiHanMoCua = false;
                                nhanVien.ListIndexCameraMoCua = "";
                            }
                            else
                            {
                                nhanVien.ListIndexCameraMoCua = frm.ListIndexCameraMoCua;
                                nhanVien.IsGioiHanMoCua = true;                                
                            }

                            if (MainForm.configs.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IsKhoaNhanVien)
                                    dtr.DefaultCellStyle.BackColor = Color.DarkGray;
                                else
                                    dtr.DefaultCellStyle.BackColor = Color.White;
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;
                        //MainForm.configs.UpdateCapNhapThongTin();

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = StaticPool.language != "en-US" ? "BẠN VỪA GIỚI HẠN MỞ CỬA CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG." : "YOU HAVE JUST LIMITED THE OPEN DOOR TO " + soNhanVienThayDoi.ToString("n0") + " OBJECTS.";
                            frmM.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnChonLichMoCua_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    frmChonLichMoCua frm = new frmChonLichMoCua();

                    string tieuDe = "CHỌN LỊCH MỞ CỬA ĐỐI TƯỢNG " + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = "CHỌN LỊCH MỞ CỬA ĐỐI TƯỢNG HÀNG LOẠT";
                    }
                    else
                    {
                        if (dataGridView.CurrentRow.Cells["LichMoCuaColumn"].Value.ToString() != "Lịch chung")
                        {
                            LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByTenLich(dataGridView.CurrentRow.Cells["LichMoCuaColumn"].Value.ToString());
                            if (lichMoCua != null)
                                frm.IDLichMoCua = lichMoCua.ID;
                        }
                    }
                    int soNhanVienThayDoi = 0;
                   
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));

                            nhanVien.IDLichMoCua = frm.IDLichMoCua;

                            if (MainForm.configs.EditNhanVien(nhanVien))
                            {
                                if (nhanVien.IDLichMoCua == -1)
                                    dtr.Cells["LichMoCuaColumn"].Value = "Lịch chung";
                                else
                                {
                                    LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(nhanVien.IDLichMoCua);
                                    if (lichMoCua != null)
                                    {
                                        dtr.Cells["LichMoCuaColumn"].Value = lichMoCua.TenLich;
                                    }
                                }
                            }
                            soNhanVienThayDoi++;
                        }
                        isCoThayDoi = true;

                        if (soNhanVienThayDoi > 1)
                        {
                            frmMessage frmM = new frmMessage();
                            frmM.Message = "BẠN VỪA LỊCH MỞ CỬA CHO " + soNhanVienThayDoi.ToString("n0") + " ĐỐI TƯỢNG.";
                            frmM.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void label4_DoubleClick(object sender, EventArgs e)
        {
            btnCopyAnhDangKyC.Visible = !btnCopyAnhDangKyC.Visible;
            btnCopyAnhDangKyE.Visible = !btnCopyAnhDangKyE.Visible;
        }

        private void btnCopyAnhDangKy_Click(object sender, EventArgs e)
        {
            copyAnh("C");
        }

        private void btnCopyAnhDangKyE_Click(object sender, EventArgs e)
        {
            copyAnh("E");
        }

        private void copyAnh(string tenOCung)
        {
            try
            {
                if (MainForm.configs.currentUser.CauHinhHeThong)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn muốn copy ảnh đăng ký sang ổ " + tenOCung + " của các đối tượng vừa chọn" : "Do you want to copy the registration image to drive " + tenOCung + " of the objects you just selected";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //for (int i = 0; i < MainForm.configs.nhanViens.Count; i++)
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            Int64 idNhanVien = Convert.ToInt64(dtr.Cells["IDColumn"].Value.ToString());
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                            if (nhanVien != null)
                            {
                                for (int j = 0; j < nhanVien.ThongTinKhuonMat.Count; j++)
                                {
                                    string fileGoc = nhanVien.ThongTinKhuonMat[j].fileAnh;
                                    if (fileGoc != "")
                                    {
                                        string fileMoi = tenOCung + fileGoc.Substring(1);

                                        //D:\DuLieuAnh\AnhDangKy\2019_Thang_07\19_07_2019\KM_14_44_29_PM_KhuonMat.jpg
                                        if (!fileMoi.Contains("AnhDangKy"))
                                        {
                                            int indexThang = fileMoi.IndexOf("_Thang_");
                                            fileMoi = fileMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileMoi.Substring(indexThang - 5);
                                            //MessageBox.Show(fileMoi);
                                        }
                                        //tạo thư mục
                                        Directory.CreateDirectory(Path.GetDirectoryName(fileMoi));

                                        if (File.Exists(fileGoc))
                                            File.Copy(fileGoc, fileMoi, true);
                                        if (File.Exists(fileGoc + "KM.jpg"))
                                            File.Copy(fileGoc + "KM.jpg", fileMoi + "KM.jpg", true);
                                        if (File.Exists(fileGoc + "DacDiem"))
                                            File.Copy(fileGoc + "DacDiem", fileMoi + "DacDiem", true);

                                        nhanVien.ThongTinKhuonMat[j].fileAnh = fileMoi;
                                    }
                                }

                                string fileAnhKMChinhMoi = tenOCung + nhanVien.FileAnhKhuonMatChinh.Substring(1);
                                if (fileAnhKMChinhMoi != "" && !fileAnhKMChinhMoi.Contains("AnhDangKy"))
                                {
                                    int indexThang = fileAnhKMChinhMoi.IndexOf("_Thang_");
                                    fileAnhKMChinhMoi = fileAnhKMChinhMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileAnhKMChinhMoi.Substring(indexThang - 5);
                                }
                                //MessageBox.Show("chinh: " + fileAnhKMChinhMoi);
                                string stringUpdate = JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Formatting.Indented);
                                MainForm.configs.ExecuteCommand("update tbl_employees set face_info_json = @info, main_face_image_file = @file where id = @id", new { info = stringUpdate, file = fileAnhKMChinhMoi, id = nhanVien.ID });
                            }
                        }
                        frmMessage frmM = new frmMessage();
                        frmM.Message = StaticPool.language != "en-US" ? "Đã xong" : "Done";
                        frmM.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {

                using (var fbd = new FolderBrowserDialog())
                {
                    DialogResult result = fbd.ShowDialog();

                    if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                    {
                        //MessageBox.Show(fbd.SelectedPath);
                        string folderChonLuu = fbd.SelectedPath;

                        if (MainForm.configs.currentUser.CauHinhHeThong)
                        {
                            frmQuestion frm = new frmQuestion();
                            frm.Message = StaticPool.language != "en-US" ? "Bạn muốn copy ảnh đăng ký của các đối tượng vừa chọn" : "Do you want to copy the registration images of the objects you just selected?";
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                //for (int i = 0; i < MainForm.configs.nhanViens.Count; i++)
                                foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                                {
                                    string soThuTu = dtr.Cells["SttColumn"].Value.ToString();
                                    Int64 idNhanVien = Convert.ToInt64(dtr.Cells["IDColumn"].Value.ToString());
                                    NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                                    if (nhanVien != null)
                                    {
                                        for (int j = 0; j < nhanVien.ThongTinKhuonMat.Count; j++)
                                        {
                                            string fileGoc = nhanVien.ThongTinKhuonMat[j].fileAnh;
                                            if (fileGoc != "")
                                            {
                                                string fileMoi = folderChonLuu + "\\" + soThuTu + "\\" + (j+1).ToString() + ".jpg";

                                                ////D:\DuLieuAnh\AnhDangKy\2019_Thang_07\19_07_2019\KM_14_44_29_PM_KhuonMat.jpg
                                                //if (!fileMoi.Contains("AnhDangKy"))
                                                //{
                                                //    int indexThang = fileMoi.IndexOf("_Thang_");
                                                //    fileMoi = fileMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileMoi.Substring(indexThang - 5);
                                                //    //MessageBox.Show(fileMoi);
                                                //}
                                                //tạo thư mục
                                                Directory.CreateDirectory(Path.GetDirectoryName(fileMoi));

                                                if (File.Exists(fileGoc))
                                                    File.Copy(fileGoc, fileMoi, true);
                                                //if (File.Exists(fileGoc + "KM.jpg"))
                                                //    File.Copy(fileGoc + "KM.jpg", fileMoi + "KM.jpg", true);
                                                //if (File.Exists(fileGoc + "DacDiem"))
                                                //    File.Copy(fileGoc + "DacDiem", fileMoi + "DacDiem", true);

                                                nhanVien.ThongTinKhuonMat[j].fileAnh = fileMoi;
                                            }
                                        }

                                        //string fileAnhKMChinhMoi = tenOCung + nhanVien.FileAnhKhuonMatChinh.Substring(1);
                                        //if (fileAnhKMChinhMoi != "" && !fileAnhKMChinhMoi.Contains("AnhDangKy"))
                                        //{
                                        //    int indexThang = fileAnhKMChinhMoi.IndexOf("_Thang_");
                                        //    fileAnhKMChinhMoi = fileAnhKMChinhMoi.Substring(0, indexThang - 4) + "AnhDangKy" + fileAnhKMChinhMoi.Substring(indexThang - 5);
                                        //}
                                        ////MessageBox.Show("chinh: " + fileAnhKMChinhMoi);
                                        //string stringUpdate = JsonConvert.SerializeObject(nhanVien.ThongTinKhuonMat, Formatting.Indented);
                                        //MainForm.configs.ExecuteCommand("update tblNhanVien set ThongTinKhuonMat = N'" + stringUpdate + "', FileAnhKhuonMatChinh = N'" + fileAnhKMChinhMoi + "' where ID = " + nhanVien.ID + "");
                                    }
                                }
                                frmMessage frmM = new frmMessage();
                                frmM.Message = StaticPool.language != "en-US" ? "Đã xong" : "Done";
                                frmM.ShowDialog();
                            }
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDongBoElastic_Click(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm2 = new frmQuestion();
                frm2.Message = StaticPool.language != "en-US" ? "Chức năng này chỉ chạy đúng trên máy xử lý AI Khuôn Mặt, các máy Client sẽ gây ra lỗi ?" : "This function only runs properly on AI Face processing machines, Client machines will cause errors";
                if (frm2.ShowDialog() == DialogResult.OK)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đồng bộ dữ liệu vào database ElasticSearch ?" : "Do you want to synchronize data into the ElasticSearch database?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        picLoading.Visible = true;
                        //xoa bang tbldoituong trong elastic
                        if (MainForm.configs.XoaAllFaceDangKyElastic())
                        {
                            Task.Run(() => DongBoDuLieuDoiTuongVaoElastic());
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void DongBoDuLieuDoiTuongVaoElastic()
        {
            try
            {
                int countNhanVien = 0;
                int countFileAnh = 0;
                string command = "select ID, full_name, face_info_json from tbl_employees";
                DataTable dt = MainForm.configs.GetTable(command);
                if(dt != null && dt.Rows.Count > 0)
                {
                    countNhanVien = dt.Rows.Count;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        string iddoituong = dtr["id"].ToString();
                        string tendoituong = dtr["full_name"].ToString();
                        string thongtinkhuonmat = dtr["face_info_json"].ToString();
                        if(thongtinkhuonmat != "")
                        {
                            List<JsonAnhKhuonMat> listTTKMs = JsonConvert.DeserializeObject<List<JsonAnhKhuonMat>>(thongtinkhuonmat);
                            for (int i = 0; i < listTTKMs.Count; i++)
                            {
                                string fileanh = listTTKMs[i].fileAnh;
                                if (fileanh != "" && File.Exists(fileanh + "DacDiemAI"))
                                {
                                    Configuration.logger.Information("Dongbo ES: " + fileanh + "DacDiemAI");
                                    countFileAnh++;
                                    MainForm.configs.ThemDuLieuDoiTuongVaoElastic(fileanh, iddoituong, tendoituong);
                                }
                            }
                        }
                    }         
                }
                MainForm.configs.SetControlPropertyValue(picLoading, "Visible", false);
                MainForm.configs.SetControlPropertyValue(lblTieuDe, "Text", StaticPool.language != "en-US" ? "Quản lý danh sách đối tượng (đồng bộ " : "Done: " + countNhanVien.ToString() + StaticPool.language != "en-US" ? " đối tượng và " : "objects and " + countFileAnh.ToString() + StaticPool.language != "en-US" ? " file ảnh)" : " face images)");

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnDoiTenNhom_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                {
                    string tieuDe = StaticPool.language != "en-US" ? "ĐỔI TÊN NHÓM CỦA " : "CHANGE GROUP NAME: " + dataGridView.CurrentRow.Cells["HoTenColumn"].Value.ToString();
                    string tenNhomCu = dataGridView.CurrentRow.Cells["NhomColumn"].Value.ToString();
                    if (dataGridView.SelectedRows.Count > 1)
                    {
                        tieuDe = StaticPool.language != "en-US" ? "ĐỔI TÊN NHÓM HÀNG LOẠT" : "CHANGE ALL GROUP NAMES";
                        tenNhomCu = "";
                    }

                    frmDoiTenNhom frm = new frmDoiTenNhom();
                    frm.DatTieuDe = tieuDe;
                    frm.TenNhomCu = tenNhomCu;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        foreach (DataGridViewRow dtr in dataGridView.SelectedRows)
                        {
                            NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(Convert.ToInt32(dtr.Cells["IDColumn"].Value.ToString()));

                            if (nhanVien != null)
                            {
                                nhanVien.Nhom = frm.TenNhomMoi;
                                MainForm.configs.EditNhanVien(nhanVien);
                                dtr.Cells["NhomColumn"].Value = frm.TenNhomMoi;
                            }
                        }

                        frmMessage frmM = new frmMessage();
                        frmM.Message = StaticPool.language != "en-US" ? "Đã xong" : "Done";
                        frmM.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}