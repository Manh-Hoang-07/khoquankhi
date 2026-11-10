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
using STM_AnNinh.ObjectClass;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using Microsoft.Office.Core;
using System.Drawing.Imaging;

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
            if (MainForm.configs.oemInfo.Contains("Quantum"))
            {
                btnSyncGeveme.Visible = true;
            }
            else btnSyncGeveme.Visible = false;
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
            frmImportDataDSNhanVien frm = new frmImportDataDSNhanVien();
            //frm.isDSNhanVien = true;
            frm.ShowDialog();
            btnFind_Click(null, null);
            isCoThayDoi = true;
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
                    #region commandDK
                    if (cbxChucVu.SelectedIndex > 0)
                    {
                        commandDK += " and ChucVu = N'" + cbxChucVu.Text + "'";
                    }
                    if (cbxPhongBan.SelectedIndex > 0)
                    {
                        commandDK += " and PhongBan = N'" + cbxPhongBan.Text + "'";
                    }
                    if (cbxNhom.SelectedIndex > 0)
                    {
                        commandDK += " and Nhom = N'" + cbxNhom.Text + "'";
                    }

                    if (txtHoTen.Text != "")
                    {
                        commandDK += " and HoTen like N'%" + txtHoTen.Text + "%'";
                    }
                    if (txtNamSinh.Text != "")
                    {
                        commandDK += " and NamSinh like N'%" + txtNamSinh.Text + "%'";
                    }
                    if (txtBietDanh.Text != "")
                    {
                        commandDK += " and BietDanh like N'%" + txtBietDanh.Text + "%'";
                    }
                    if (txtVuViec.Text != "")
                    {
                        commandDK += " and VuViec like N'%" + txtVuViec.Text + "%'";
                    }
                    if (txtDonViCanCanhBao.Text != "")
                    {
                        commandDK += " and DonViCanCanhBao like N'%" + txtDonViCanCanhBao.Text + "%'";
                    }
                    if (txtGhiChu.Text != "")
                    {
                        commandDK += " and GhiChu like N'%" + txtGhiChu.Text + "%'";
                    }



                    if (txtDienThoai.Text != "")
                    {
                        commandDK += " and DienThoai like N'%" + txtDienThoai.Text + "%'";
                    }
                    if (txtMSNV.Text != "")
                    {
                        commandDK += " and MaSoNhanVien like N'%" + txtMSNV.Text + "%'";
                    }

                    if (cbxTrangThai.SelectedIndex > 0)
                    {
                        if (cbxTrangThai.SelectedIndex == 1)//bình thường
                            commandDK += " and IsKhoaNhanVien = '0'";
                        else if (cbxTrangThai.SelectedIndex == 2)//bị khoá
                            commandDK += " and IsKhoaNhanVien = '1'";
                    }

                    if (txtDiaChi.Text != "")
                    {
                        commandDK += " and DiaChi like '%" + txtDiaChi.Text + "%'";
                    }

                    
                    #endregion

                    currentCommand = "select * from tblNhanVien where ID >= 0 " + commandDK + " order by ID";

                    isStopTaiDuLieu = true;
                    tongsoBanGhi = 0;
                    toolStripPaging.Enabled = false;
                    currentDataTable = new DataTable();

                    //lay gia tri cua tong;
                    object ob = MainForm.configs.GetValue("Select count(ID) from tblNhanVien where ID >= 0 " + commandDK + "");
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

                        currentDataTable = MainForm.configs.GetTable(currentCommand);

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
                    if (Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString()))
                        trangThai = StaticPool.language != "en-US" ? "Bị khoá" : "Locked";
                    string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    if (Convert.ToInt16(dtr["GioiTinh"].ToString()) == 0)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Chưa xác định" : "None";
                    }
                    else if(Convert.ToInt16(dtr["GioiTinh"].ToString()) == 1)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                    }
                    else if (Convert.ToInt16(dtr["GioiTinh"].ToString()) == 2)
                    {
                        gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                    }

                    string lichMoCuaString = "Lịch chung";
                    if (dtr["IDLichMoCua"].ToString() != "-1")
                    {
                        LichMoCua lichMoCua = MainForm.configs.lichMoCuas.GetLichMoCuaByID(Convert.ToInt32(dtr["IDLichMoCua"].ToString()));
                        if (lichMoCua != null)
                            lichMoCuaString = lichMoCua.TenLich;
                    }
                    string namSinh = dtr["NamSinh"].ToString();
                    string bietDanh = dtr["BietDanh"].ToString();
                    string vuViec = dtr["VuViec"].ToString();
                    string donViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                    string tenNhom = dtr["Nhom"].ToString();
                    dataGridView.Rows.Add((i+1).ToString(), dtr["ID"].ToString(), dtr["HoTen"].ToString(), dtr["BienSo"].ToString(), namSinh, bietDanh, vuViec, donViCanCanhBao, dtr["DienThoai"].ToString(), dtr["MaSoNhanVien"].ToString(), gioiTinh, dtr["ChucVu"].ToString(), dtr["PhongBan"].ToString(), lichMoCuaString, dtr["DiaChi"].ToString(), trangThai, dtr["ADAcount"].ToString(), dtr["GhiChu"].ToString(), dtr["FileAnhKhuonMatChinh"].ToString(), tenNhom);

                    if (Convert.ToBoolean(dtr["IsKhoaNhanVien"].ToString()))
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
                        currentDataTable = MainForm.configs.GetTable(currentCommand);      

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
                                MainForm.configs.ExecuteCommand("update tblNhanVien set ThongTinKhuonMat = N'" + stringUpdate + "', FileAnhKhuonMatChinh = N'" + fileAnhKMChinhMoi + "' where ID = " + nhanVien.ID + "");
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
                string command = "select ID, HoTen, ThongTinKhuonMat from tblNhanVien";
                DataTable dt = MainForm.configs.GetTable(command);
                if(dt != null && dt.Rows.Count > 0)
                {
                    countNhanVien = dt.Rows.Count;
                    foreach (DataRow dtr in dt.Rows)
                    {
                        string iddoituong = dtr["ID"].ToString();
                        string tendoituong = dtr["HoTen"].ToString();
                        string thongtinkhuonmat = dtr["ThongTinKhuonMat"].ToString();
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

        private void btnSyncGeveme_Click(object sender, EventArgs e)
        {
            if (!workerSyncGeveme.IsBusy)
            {
                picLoading.Visible = true;
                workerSyncGeveme.RunWorkerAsync();
            }
        }


        private void TrichXuatDacTrung(string fileAnh, ref string fileAnhMoi)
        {
            try
            {
                fileAnhMoi = "";
                #region su dung Post
                string diaChi = "http://" + Configuration.IPMayChu + ":" + MainForm.configs.apiFacePort.ToString();
                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangKhuonMatAI0",
                    Method = RestSharp.Method.POST
                };
                //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                //request.RequestFormat = DataFormat.Json;

                ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                ttRequet.input_img_path = fileAnh;
                ttRequet.output_img_path = fileAnh;
                ttRequet.faceAI_mode = 0;
                ttRequet.save_database = 0;
                ttRequet.key = Configuration.KeyAIFaceMayChu;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    List<Bitmap> listAnhDoiTuongCrops = new List<Bitmap>();
                    List<string> listFileVectors = new List<string>();

                    //MessageBox.Show(response.Content);
                    List<ObjectResponseAIFace> ob = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
                    if (ob.Count > 0)
                    {
                        fileAnhMoi = ob[0].face_img_path;
                    }

                }

                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void workerSyncGeveme_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (!workerSyncGeveme.CancellationPending)
                {
                    GevemeAPI geveme = new GevemeAPI();
                    var lstAttendance = geveme.GetListAttendance();
                    if (lstAttendance != null && lstAttendance.Count > 0)
                    {
                        int tong = lstAttendance.Count;
                        int rowCompleteCount = 0;
                        int rowPlateCompleteCount = 0;
                        int stt = 0;
                        foreach (var item in lstAttendance)
                        {
                            stt++;
                            string maDinhDanh = "";
                            string hoTenNhanVien = item.name;
                            string namSinh = "";

                            int gioiTinh = 0;

                            string dienThoai = item.cell_phone;
                            string diaChi = item.email;
                            string maSoNhanVien = item.email;
                            //string chucVu = item.;
                            string donVi = item.company;
                            string ghiChu = item.attendee_no.ToString();
                            string adaAccount = "";
                            string bienSo = item.vehicle_plate_no.Trim().Replace(" ", "").Replace("-", "").Replace(".", "");
                            string vehicle_color = item.vehicle_color.Trim();
                            string vehicle_brand = item.vehicle_brand.Trim();
                            string nhom = item.ticket_name + "";
                            try
                            {
                                NhanVien nhanVien = null;
                                if (!string.IsNullOrEmpty(maSoNhanVien))
                                {
                                    nhanVien = MainForm.configs.nhanViens.GetNhanVienByMSNV(maSoNhanVien);
                                }
                                
                                bool isInsert = false;
                                if (nhanVien == null)
                                {
                                    nhanVien = new NhanVien();
                                    isInsert = true;
                                }
                                nhanVien.MaDinhDanh = maDinhDanh;
                                nhanVien.HoTen = hoTenNhanVien;
                                nhanVien.NamSinh = namSinh;
                                nhanVien.GioiTinh = gioiTinh;
                                nhanVien.DiaChi = diaChi;
                                nhanVien.DienThoai = dienThoai;
                                nhanVien.MaSoNhanVien = maSoNhanVien;
                                nhanVien.ChucVu = "";
                                nhanVien.PhongBan = "";
                                nhanVien.DonVi = donVi;
                                nhanVien.GhiChu = ghiChu;
                                nhanVien.DienThoai = dienThoai;
                                nhanVien.ADAcount = adaAccount;
                                nhanVien.BienSo = bienSo;
                                nhanVien.BietDanh = "";
                                nhanVien.VuViec = "";
                                nhanVien.Nhom = nhom;
                                nhanVien.VuViec = "";
                                nhanVien.NgayPhatLenhTruyTim = DateTime.Now;
                                nhanVien.DonViTruyTim = "";
                                nhanVien.LyDoTruyTim = "";
                                nhanVien.DonViCanCanhBao = "";

                                Bitmap AnhThe = null;
                                if (item.profile_pic != null)
                                {
                                    AnhThe = (Bitmap)item.profile_pic;
                                }

                                #region lưu đường dẫn và file ảnh về máy chủ
                                string folder = MainForm.configs.CreateImageFolder_DKXeThang();
                                if (!Directory.Exists(folder))
                                    Directory.CreateDirectory(folder);

                                string pathFileAnh = folder + "\\DKHL_" + stt.ToString() + "_" + MainForm.configs.ServerTimeNow.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                                string pathFileAnh_phu = folder + "\\DKHL_" + stt.ToString() + "_" + MainForm.configs.ServerTimeNow.ToString("HH_mm_ss_tttt") + "_phu_KhuonMat.jpg";

                                string fileAnhMoi = "";

                                JsonAnhKhuonMat jsonAnhThe = new JsonAnhKhuonMat();
                                //luu anh Khuon mat
                                if (AnhThe != null)
                                {
                                    using (var clone = new Bitmap(AnhThe))
                                    {
                                        clone.Save(pathFileAnh, ImageFormat.Jpeg);
                                    }
                                    using (var clone = new Bitmap(AnhThe))
                                    {
                                        clone.Save(pathFileAnh + "0.jpg", ImageFormat.Jpeg);
                                    }
                                    //AnhThe.Save(pathFileAnh, ImageFormat.Jpeg);
                                    //AnhThe.Save(pathFileAnh + "0.jpg", ImageFormat.Jpeg);

                                    //trich xuat dac trung
                                    TrichXuatDacTrung(pathFileAnh, ref fileAnhMoi);

                                    nhanVien.FileAnhKhuonMatChinh = fileAnhMoi;
                                }
                                jsonAnhThe.fileAnh = fileAnhMoi;
                                jsonAnhThe.anhChinh = true;

                                nhanVien.ThongTinKhuonMat.Add(jsonAnhThe);

                                #endregion
                                //nhanVien.GioiHanDiemDoiChieu = 40;

                                if (fileAnhMoi != "")
                                {
                                    rowCompleteCount++;

                                    if (isInsert)
                                    {
                                        MainForm.configs.AddNhanVien(nhanVien);
                                    }
                                    else
                                    {
                                        MainForm.configs.EditNhanVien(nhanVien);
                                    }
                                    System.Threading.Thread.Sleep(1);
                                }
                            }
                            catch (Exception exx)
                            {
                                Console.WriteLine(exx.ToString());
                                StaticPool.SaveToLogFile(exx.ToString());
                            }

                            if (string.IsNullOrEmpty(bienSo))
                            {
                                continue;
                            }
                            try
                            {
                                Vehicle vehicle = MainForm.configs.vehicles.GetVehicleByPlateNumber(bienSo);
                                bool isInsert = false;
                                if (vehicle == null)
                                {
                                    isInsert = true;
                                    vehicle = new Vehicle();
                                }
                                vehicle.PlateNumber = bienSo;
                                vehicle.VehicleColor = vehicle_color;
                                vehicle.VehicleBrand = vehicle_brand;
                                vehicle.OwnerName = hoTenNhanVien;
                                vehicle.OwnerGroup = nhom;
                                if (isInsert)
                                {
                                    if (MainForm.configs.AddVehicle(vehicle))
                                    {
                                        rowPlateCompleteCount++;
                                    } 
                                }
                                else
                                {
                                    if (MainForm.configs.EditVehicle(vehicle, bienSo, "", vehicle_color, vehicle_brand, "", "", "", "", hoTenNhanVien, DateTime.Now, 0, "", "", "", "", "", "", "", DateTime.Now, "", "", "", 0, "", 0, "", 0, ""))
                                    {
                                        rowPlateCompleteCount++;
                                    }
                                }
                            }
                            catch (Exception exx)
                            {
                                Console.WriteLine(exx.ToString());
                                StaticPool.SaveToLogFile(exx.ToString());
                            }
                        }

                        Console.WriteLine("Number Face Sync: " + rowCompleteCount.ToString() + "/" + tong.ToString());
                        Console.WriteLine("Number PlateNumber Sync: " + rowCompleteCount.ToString() + "/" + tong.ToString());

                    }
                }
            }
            catch (Exception ex)
            {
                StaticPool.SaveToLogFile(ex.ToString());
            }
        }

        private void workerSyncGeveme_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            picLoading.Visible = false;
            isCoThayDoi = true;
            btnFind_Click(null, null);
        }
    }
}