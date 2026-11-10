using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using Newtonsoft.Json;
using SilverSea.Untilities;
using Nest;
using System.Diagnostics;
using OfficeOpenXml;
using System.Threading;
using Microsoft.Win32;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using SilverSea.VXVideoPlayer;
using Advantech.Common;

//using Microsoft.Office.Interop.Excel;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBCBienSo : Form
    {
        string fileAnhBienSo = "";
        string fileAnhPhuongTien = "";
        string fileAnhToanCanh = "";
        string fileAnhToanCanhVeHinh = "";

        private string printTitle1 = "";
        private string printTitle2 = "";
        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;
        string commandDK = "";

        int chonLoaiXe = 0;
        string biensotimkiem = "";
        List<string> biensotimkiem_Tinh = new List<string>();
        string biensotimkiem_CoKyTuChu = "";//tìm bằng willcard khi gõ đẩy đủ biển số không hiện kết quả, chuyển sang search bằng match_phrase_prefix

        int sapxep = 0;

        string xacNhanXoa = "false";
        string chonLoaiXeTimKiem = "";
        string chonLoaiXeOto = ""; //car/truck/bus
        string[] chonLoaiXeTimKiem_term = new string[] { };

        string isDoiChieuThanhCong = "";
        string isDungDinhDangBS = "";
        string chonMauBienTimKiem = "";
        string chonMauXeTimKiem = "";
        string tencamtimkiem = "";

        List<ListDateTimeTimKiemTheoNgay> listDateTimeTimKiemsTheoNgays = new List<ListDateTimeTimKiemTheoNgay>();

        List<HienThiDTGrid_BS> hienThiDTGrids = new List<HienThiDTGrid_BS>();
        private int tongsoBanGhi = 0;

        public frmBCBienSo()
        {
            InitializeComponent();
            
        }
  
        private void frmBaoCaoBS_Load(object sender, EventArgs e)
        {
            try
            {
                
                lblTieuDe.BackColor =
                lblDieuKienTimKiem.BackColor =
                btnCopyAnhGoc.BackColor =
                btnCopyAnh.BackColor =
                lblNgayGio.BackColor =
                StaticPool.SilverSeaColors.Color_PanelTop;

                cbxTime.Text = "Ngày";
                pageRows = MainForm.configs.soBanGhiPhanTrang;

                if (MainForm.configs.soBanGhiPhanTrang >= 10000000)
                {
                    toolStripPaging.Visible = false;
                    dataGridView.Height += 31;
                }

                //DiemGiamSatCollection diemGS_GiaoThong = new DiemGiamSatCollection();
                //MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGS_GiaoThong);
                //for (int i = 0; i < diemGS_GiaoThong.Count; i++)
                //{
                //    cbxCamera.Items.Add(diemGS_GiaoThong[i].MoTaDiemGS);
                //}
                //MainForm.configs.LoadDiemGS();

                var collectionDiemGS = MainForm.configs.LoadCamera();

                for (int i = 0; i < collectionDiemGS.Count; i++)
                {
                    cbxCamera.Items.Add(collectionDiemGS[i]);
                }

                //for (int i = 0; i < MainForm.configs.dsDiaDiem.Count; i++)
                //{
                //    cbxTinh.Items.Add(MainForm.configs.dsDiaDiem[i]);
                //}

                cbxCamera.SelectedIndex = 0;
                cbxTinh.SelectedIndex = 0;
                cbxLoaiXe.SelectedIndex = 0;
                cbxMauBien.SelectedIndex = 0;
                cbxMauXe.SelectedIndex = 0;
                cbxSapXep_BS.SelectedIndex = 0;
                cbxHienThi_BS.SelectedIndex = 0;
                dataGridView.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                {
                    hienThongTin(dataGridView.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridView_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == dataGridView.Columns["ChonColumn"].Index)
            {
                dataGridView.EndEdit();
            }
        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                {
                    hienThongTin(dataGridView.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                {
                    hienThongTin(dataGridView.CurrentRow);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #region Thòi gian
        private void cbxTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Loại bỏ tất cả các sự kiện trước đó
            RemoveAllHandlers();

            if (cbxTime.Text == "Ngày")
            {
                // Đặt khoảng thời gian mặc định là 1 tuần
                dtpDateFrom.Value = DateTime.Now.Date;
                dtpDateTo.Value = DateTime.Now.Date;

            }
            else if (cbxTime.Text == "Tuần")
            {
                // Đặt khoảng thời gian mặc định là 1 tuần
                dtpDateFrom.Value = DateTime.Now.Date;
                dtpDateTo.Value = DateTime.Now.Date.AddDays(7);

                // Gán sự kiện cho Tuần
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Week;
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Week;
            }
            else if (cbxTime.Text == "Tháng")
            {
                // Đặt khoảng thời gian mặc định theo tháng
                var now = DateTime.Now;
                dtpDateFrom.Value = new DateTime(now.Year, now.Month, 1);
                dtpDateTo.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));

                // Gán sự kiện cho Tháng
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Month;
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Month;
            }
            else if (cbxTime.Text == "Quý")
            {
                // Xác định quý hiện tại
                var now = DateTime.Now;
                int quarter = (now.Month - 1) / 3 + 1;
                dtpDateFrom.Value = new DateTime(now.Year, (quarter - 1) * 3 + 1, 1);
                dtpDateTo.Value = new DateTime(now.Year, quarter * 3, DateTime.DaysInMonth(now.Year, quarter * 3));

                // Gán sự kiện cho Quý
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Quarter;
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Quarter;
            }
            else if (cbxTime.Text == "Năm")
            {
                // Đặt khoảng thời gian mặc định theo năm
                var now = DateTime.Now;
                dtpDateFrom.Value = new DateTime(now.Year, 1, 1);
                dtpDateTo.Value = new DateTime(now.Year, 12, 31);

                // Gán sự kiện cho Năm
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Year;
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Year;
            }
        }

        private void RemoveAllHandlers()
        {
            // Loại bỏ tất cả các sự kiện đã gán trước đó
            dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Week;
            dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Week;

            dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Month;
            dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Month;

            dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Quarter;
            dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Quarter;

            dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Year;
            dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Year;
        }

        // Xử lý Tuần
        private void dtpDateFrom_ValueChanged_Week(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Tuần")
            {
                dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Week;
                dtpDateTo.Value = dtpDateFrom.Value.AddDays(7);
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Week;
            }
        }

        private void dtpDateTo_ValueChanged_Week(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Tuần")
            {
                dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Week;
                dtpDateFrom.Value = dtpDateTo.Value.AddDays(-7);
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Week;
            }
        }

        // Xử lý Tháng
        private void dtpDateFrom_ValueChanged_Month(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Tháng")
            {
                // Khi chọn một ngày trong tháng, khoảng thời gian sẽ là cả tháng
                var dateFrom = dtpDateFrom.Value;
                dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Month; // Tạm thời bỏ sự kiện để tránh lặp vô hạn
                dtpDateFrom.Value = new DateTime(dateFrom.Year, dateFrom.Month, 1); // Ngày đầu tháng
                dtpDateTo.Value = new DateTime(dateFrom.Year, dateFrom.Month, DateTime.DaysInMonth(dateFrom.Year, dateFrom.Month)); // Ngày cuối tháng
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Month; // Gắn lại sự kiện
            }
        }

        private void dtpDateTo_ValueChanged_Month(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Tháng")
            {
                // Khi chọn một ngày trong tháng, khoảng thời gian sẽ là cả tháng
                var dateTo = dtpDateTo.Value;
                dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Month; // Tạm thời bỏ sự kiện để tránh lặp vô hạn
                dtpDateTo.Value = new DateTime(dateTo.Year, dateTo.Month, DateTime.DaysInMonth(dateTo.Year, dateTo.Month)); // Ngày cuối tháng
                dtpDateFrom.Value = new DateTime(dateTo.Year, dateTo.Month, 1); // Ngày đầu tháng
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Month; // Gắn lại sự kiện
            }
        }


        // Xử lý Quý
        private void dtpDateFrom_ValueChanged_Quarter(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Quý")
            {
                var dateFrom = dtpDateFrom.Value;
                int quarter = (dateFrom.Month - 1) / 3 + 1;
                dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Quarter;
                dtpDateFrom.Value = new DateTime(dateFrom.Year, (quarter - 1) * 3 + 1, 1); // Ngày đầu quý
                dtpDateTo.Value = new DateTime(dateFrom.Year, quarter * 3, DateTime.DaysInMonth(dateFrom.Year, quarter * 3));
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Quarter;
            }
        }

        private void dtpDateTo_ValueChanged_Quarter(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Quý")
            {
                var dateTo = dtpDateTo.Value;
                int quarter = (dateTo.Month - 1) / 3 + 1;
                dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Quarter;
                dtpDateTo.Value = new DateTime(dateTo.Year, quarter * 3, DateTime.DaysInMonth(dateTo.Year, dateTo.Month)); // Ngày cuối quý
                dtpDateFrom.Value = new DateTime(dateTo.Year, (quarter - 1) * 3 + 1, 1);
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Quarter;
            }
        }

        // Xử lý Năm
        private void dtpDateFrom_ValueChanged_Year(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Năm")
            {
                var dateFrom = dtpDateFrom.Value;
                dtpDateTo.ValueChanged -= dtpDateTo_ValueChanged_Year;
                dtpDateFrom.Value = new DateTime(dateFrom.Year, 1, 1);
                dtpDateTo.Value = new DateTime(dateFrom.Year, 12, 31);
                dtpDateTo.ValueChanged += dtpDateTo_ValueChanged_Year;
            }
        }

        private void dtpDateTo_ValueChanged_Year(object sender, EventArgs e)
        {
            if (cbxTime.Text == "Năm")
            {
                var dateTo = dtpDateTo.Value;
                dtpDateFrom.ValueChanged -= dtpDateFrom_ValueChanged_Year;
                dtpDateTo.Value = new DateTime(dateTo.Year, 12, 31);
                dtpDateFrom.Value = new DateTime(dateTo.Year, 1, 1);
                dtpDateFrom.ValueChanged += dtpDateFrom_ValueChanged_Year;
            }
        }
        #endregion

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {       
                
                btnLayLaiDuLieu.Visible = false;

                resetThongTin();
                if (timkiemWorker.IsBusy)
                {
                    timkiemWorker.CancelAsync();
                }

                dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));
                
                listDateTimeTimKiemsTheoNgays.Clear();
                #region tinh toan so ngay giua dieu kien tim kiem
                bool isContinue = false;
                if (dateFrom > dateTo)
                {
                    isContinue = false;
                }
                else
                {
                    isContinue = true;
                    int soNgay = 1;

                    #region Tính số ngày cần tìm dữ liệu
                    DateTime trungGian = dateFrom;
                    while (dateTo.Date > trungGian.Date)
                    {
                        soNgay++;
                        trungGian = trungGian.AddDays(1);
                    }
                    #endregion

                    #region Tạo list danh sách các ngày cần tìm
                    if (soNgay == 1)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);
                    }
                    else if (soNgay == 2)
                    {
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }
                    else
                    {
                        //them ngay dau
                        ListDateTimeTimKiemTheoNgay listNgay2 = new ListDateTimeTimKiemTheoNgay();
                        listNgay2.dateTimeFrom = dateFrom;
                        listNgay2.dateTimeTo = new DateTime(dateFrom.Year, dateFrom.Month, dateFrom.Day, 23, 59, 59);
                        listDateTimeTimKiemsTheoNgays.Add(listNgay2);

                        for (int i = 1; i < soNgay - 1; i++)
                        {
                            ListDateTimeTimKiemTheoNgay listNgay = new ListDateTimeTimKiemTheoNgay();
                            listNgay.dateTimeFrom = new DateTime(dateFrom.AddDays(i).Year, dateFrom.AddDays(i).Month, dateFrom.AddDays(i).Day, 0, 0, 0);
                            listNgay.dateTimeTo = listNgay.dateTimeFrom.AddDays(1).AddSeconds(-1);
                            listDateTimeTimKiemsTheoNgays.Add(listNgay);
                        }

                        ListDateTimeTimKiemTheoNgay listNgay3 = new ListDateTimeTimKiemTheoNgay();
                        listNgay3.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, dateTo.Day, 0, 0, 0);
                        listNgay3.dateTimeTo = dateTo;
                        listDateTimeTimKiemsTheoNgays.Add(listNgay3);
                    }
                    ////them ngay cuoi cung
                    #endregion
                }
                #endregion

                printTitle1 = StaticPool.language != "en-US" ? "Từ " : "From " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + StaticPool.language != "en-US" ? " đến " : " to " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");

                #region Chọn theo tên cam / điểm giám sát
                if (cbxCamera.SelectedIndex > 0)
                {
                    tencamtimkiem = cbxCamera.Text;
                }
                else
                {
                    tencamtimkiem = "";
                }
                #endregion

                #region Chọn theo biển số
                bool isTimBangWildCard = true;
                if (txtBienSo.Text.Contains("-") || txtBienSo.Text.Contains("."))
                {
                    isTimBangWildCard = false;
                }
                else
                {
                    Int64 biensotimkiem_int = 0;
                    Int64.TryParse(txtBienSo.Text, out biensotimkiem_int);
                    if (biensotimkiem_int > 0)
                        isTimBangWildCard = true;
                    else
                        isTimBangWildCard = false;
                }
                if (isTimBangWildCard)
                {
                    biensotimkiem = txtBienSo.Text;
                    biensotimkiem_CoKyTuChu = "";

                    if (!biensotimkiem.Contains("?") && !biensotimkiem.Contains("*"))
                        biensotimkiem = "*" + biensotimkiem + "*";
                }
                else
                {
                    biensotimkiem = "";
                    biensotimkiem_CoKyTuChu = txtBienSo.Text;
                }

                if (cbxTinh.SelectedIndex != 0)
                {
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    biensotimkiem_Tinh = new List<string>();
                    using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo("MaTinh.xlsx")))
                    {
                        //create an instance of the the first sheet in the loaded file
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                        // Duyệt qua từng hàng, bắt đầu từ hàng 2 (bỏ qua tiêu đề)
                        int startRow = worksheet.Dimension.Start.Row + 1;
                        int endRow = worksheet.Dimension.End.Row;
                        for (int row = startRow; row <= endRow; row++)
                        {
                            // Lấy giá trị của cột thứ 3 (Cột C)
                            string column3Value = worksheet.Cells[row, 3].Text;

                            if (column3Value.IndexOf(cbxTinh.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                // Gán giá trị của cột thứ 2 (Cột B) vào List
                                biensotimkiem_Tinh.Add(worksheet.Cells[row, 2].Text);
                            }
                        }
                    }
                }
                else biensotimkiem_Tinh = new List<string>();



                #endregion

                #region Chọn hiển thị
                // Lọc biển số theo các điều kiện
                // 0-Tất cả biển số; 1-Cảnh báo; 2-Không cảnh báo; 3-Biến số lưu tạm
                switch (cbxHienThi_BS.SelectedIndex)
                {
                    case 0:
                        xacNhanXoa = "false";
                        isDoiChieuThanhCong = "";
                        isDungDinhDangBS = "true";
                        break;
                    case 1:
                        xacNhanXoa = "false";
                        isDoiChieuThanhCong = "true";
                        isDungDinhDangBS = "true";
                        break;
                    case 2:
                        xacNhanXoa = "false";
                        isDoiChieuThanhCong = "false";
                        isDungDinhDangBS = "true";
                        break;
                    case 3:
                        xacNhanXoa = "false";
                        isDoiChieuThanhCong = "";
                        isDungDinhDangBS = "false";
                        break;
                    case 4:
                        xacNhanXoa = "true";
                        isDoiChieuThanhCong = "";
                        isDungDinhDangBS = "";
                        btnLayLaiDuLieu.Visible = true;
                        break;
                    case 5:
                        xacNhanXoa = "false";
                        isDoiChieuThanhCong = "";
                        isDungDinhDangBS = "";
                        btnLayLaiDuLieu.Visible = true;
                        break;
                }

                #endregion

                #region Chọn Loại xe
                chonLoaiXeOto = "";
                chonLoaiXeTimKiem = "";
                chonLoaiXeTimKiem_term = new string[] { };

                chonLoaiXe = cbxLoaiXe.SelectedIndex;
                switch (chonLoaiXe)
                {
                    // Tất cả
                    // Xe máy    vehicleTypeByAI = 'motor'
                    // Ô tô      vehicleTypeByAI = 'car bus truck',      vehicletype = 2
                    // Xe con    vehicleTypeByAI = 'car',                vehicletype = 2
                    // Xe khách  vehicleTypeByAI = 'bus',                vehicletype = 2 
                    // Xe tải    vehicleTypeByAI = 'truck',              vehicletype = 2

                    case 0:
                        //Tat ca
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { };
                        break; 
                    case 1:
                        //xe may
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "motor" };
                        break; 
                    case 2:
                        //oto
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "car", "bus", "truck" };
                        break;
                    case 3://oto con
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "car" };
                        break;
                    case 4://oto khach
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "bus" };
                        break;
                    case 5://oto tai
                        chonLoaiXeOto = "";
                        chonLoaiXeTimKiem = "";
                        chonLoaiXeTimKiem_term = new string[] { "truck" };
                        break;
                }
                #endregion

                #region Chọn màu biển số
                //0-Tất cả, 1-Biển trắng, 2-Biển xanh, 3-Biển đỏ, 4-Biển vàng
                chonMauBienTimKiem = "";
                if (cbxMauBien.SelectedIndex == 0)
                {
                    chonMauBienTimKiem = "";
                }
                else
                {
                    chonMauBienTimKiem = (cbxMauBien.SelectedIndex - 1).ToString();
                }
                #endregion

                #region Chọn màu xe
                //0-Tất cả, 1-Đen, 2-Trắng, 3-Xám & Bạc, 4-Xanh dương, 5-Đỏ, 6-Xanh lá, 7-Xanh lơ
                //8-Nâu, 9-Nâu nhạt, 10-Đỏ rượu vang, 11-Vàng, 12-Cam, 13Tím, 14-Hồng

                //mau xe cam HIK
                //Color: 0- other color, 1- white, 2- silver, 3- gray, 4- black, 5- red, 6- deep blue, 7- blue, 8- yellow,
                //9- green, 10- brown, 11- pink, 12- purple, 13- dark gray, 14- cyan, 0xff- unrecognized color 
                //mau xe luu string (white, silver, gray...)
                int chonMauXe = cbxMauXe.SelectedIndex;
                switch (chonMauXe)
                {
                    case 0://Tat ca
                        chonMauXeTimKiem = "";
                        break; 
                    case 1:// Đen
                        chonMauXeTimKiem = "black";
                        break;
                    case 2://trang
                        chonMauXeTimKiem = "white";
                        break;
                    case 3://xam
                        chonMauXeTimKiem = "gray";
                        break;
                    case 4://Xanh nước biển
                        chonMauXeTimKiem = "blue";
                        break;
                    case 5://do
                        chonMauXeTimKiem = "red";
                        break;
                    case 6://Xanh lá cây
                        chonMauXeTimKiem = "green";
                        break;
                    case 7://Xanh lam
                        chonMauXeTimKiem = "cyan";
                        break;
                    case 8://Nau
                        chonMauXeTimKiem = "brown";
                        break;
                    case 9://Be
                        chonMauXeTimKiem = "beige";
                        break;
                    case 10://Đỏ booc-đô
                        chonMauXeTimKiem = "bordeaux";
                        break;
                    case 11://vang
                        chonMauXeTimKiem = "yellow";
                        break;
                    case 12://cam
                        chonMauXeTimKiem = "orange";
                        break;
                    case 13://tim
                        chonMauXeTimKiem = "violet";
                        break;
                    case 14://hong
                        chonMauXeTimKiem = "pink";
                        break;
                    
                }
                #endregion

                #region Chọn sắp xếp hiển thị theo thứ tự thời gian sự kiện
                // 0-Thời gian giảm dần, 1-Thời gian tăng dần
                sapxep = cbxSapXep_BS.SelectedIndex;
                #endregion

                progressBar1.Visible = picLoading.Visible = true;

                if (!timkiemWorker.IsBusy)
                    timkiemWorker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        private void timkiemWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;

                if (!worker.CancellationPending)
                {
                    Int64 tongDanhSach_TimKiem = 0;
                    Int64 tongSuKienFull = 0;

                    hienThiDTGrids = new List<HienThiDTGrid_BS>();
                    int maxRecord = 10000;
                    List<string> listMonths = new List<string>();

                    if (sapxep == 1)
                    {
                        for (int i = 0; i < listDateTimeTimKiemsTheoNgays.Count; i++)
                        {
                            DateTime dateFrom_ = listDateTimeTimKiemsTheoNgays[i].dateTimeFrom;
                            string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");
                            if (!listMonths.Contains(tenBang))
                            {
                                listMonths.Add(tenBang);
                            }
                        }
                        if (listMonths.Count > 0)
                        {
                            for (int i = 0; i < listMonths.Count; i++)
                            {
                                string tenBang = listMonths[i];
                                try
                                {
                                    CountResponse countResponse = MainForm.configs.clientES.Count<dynamic>(s => s
                                       .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");                       
                                       );
                                    if (countResponse.IsValid && countResponse.Count > 0)
                                        tongSuKienFull += countResponse.Count;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.ToString());
                                }

                                ISearchResponse<BienSoLuuES> response = null;
                                response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                                    .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");
                                    .TrackTotalHits(true)
                                    .Source(false)
                                    .From(0)
                                    .Size(maxRecord)
                                    .Query(q => q.Bool(b => b.Must(
                                                mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(biensotimkiem)),
                                                mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(biensotimkiem_CoKyTuChu)),
                                                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeOto)),
                                                mu => mu.Terms(c => c.Field(p => p.VehicleTypeByAI).Terms(chonLoaiXeTimKiem_term)),
                                                mu => mu.Match(m => m.Field(f => f.MauBien).Query(chonMauBienTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.MauXe).Query(chonMauXeTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.XacNhanXoa).Query(xacNhanXoa)),
                                                mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query(isDoiChieuThanhCong)),
                                                mu => mu.Match(m => m.Field(f => f.IsDungDinhDangBS).Query(isDungDinhDangBS)),
                                                mu => mu.QueryString(qs => qs.DefaultField(f => f.ViTri).Query(tencamtimkiem).DefaultOperator(Operator.And)),
                                                mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(dateFrom).LessThanOrEquals(dateTo).TimeZone("+07:00"))
                                                )//endMust
                                            )//endBool
                                        )//endQuerry
                                    .Sort(srt => srt.Ascending(p => p.EventDateTime))
                                    );
                                if (response.IsValid && response.Total > 0)
                                {
                                    tongDanhSach_TimKiem += response.Total;

                                    foreach (IHit<BienSoLuuES> item in response.Hits)
                                    {
                                        //    item.Id.ToString();
                                        //    item.Source.KinhDo.ToString();
                                        //    item.Source.ViDo.ToString();

                                        HienThiDTGrid_BS hienThiDTGrid = new HienThiDTGrid_BS();
                                        hienThiDTGrid.IdEvent = item.Id;
                                        hienThiDTGrid.TenTable = item.Index;

                                        //hienThiDTGrid.tenCamera = item.Source.ViTri;
                                        //hienThiDTGrid.tenDoiTuong = item.Source.PlateNumber;
                                        //hienThiDTGrid.idDoiTuong = item.Source.IDDoiTuong;

                                        bool isFound = false;  // Biến kiểm tra có khớp mã tỉnh không

                                        if (biensotimkiem_Tinh.Count > 0)
                                        {
                                            var re = MainForm.configs.clientES.Get<BienSoLuuES>(item.Id, d => d.Index(item.Index));
                                            BienSoLuuES source = re.Source;

                                            foreach (string maTinh in biensotimkiem_Tinh)
                                            {
                                                // Kiểm tra nếu phần đầu của PlateNumber khớp với mã tỉnh
                                                if (source.PlateNumber.Substring(0, 2) == maTinh)
                                                {
                                                    hienThiDTGrids.Add(hienThiDTGrid);
                                                    isFound = true;  // Đánh dấu đã tìm thấy khớp
                                                    break;  // Thoát khỏi vòng lặp vì đã tìm thấy một mã tỉnh khớp
                                                }
                                            }

                                            // Nếu không tìm thấy bất kỳ mã tỉnh nào khớp, giảm số lượng
                                            if (!isFound)
                                            {
                                                tongDanhSach_TimKiem--;
                                            }

                                        }
                                        else
                                        {
                                            hienThiDTGrids.Add(hienThiDTGrid);
                                        }

                                    }
                                }

                                int percentage = (i + 1) * 100 / listDateTimeTimKiemsTheoNgays.Count;
                                worker.ReportProgress(percentage);
                            }
                        }
                    }
                    else
                    {
                        for (int i = listDateTimeTimKiemsTheoNgays.Count - 1; i >= 0; i--)
                        {
                            DateTime dateFrom_ = listDateTimeTimKiemsTheoNgays[i].dateTimeFrom;
                            string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");
                            if (!listMonths.Contains(tenBang))
                            {
                                listMonths.Add(tenBang);
                            }
                        }
                        if (listMonths.Count > 0)
                        {
                            for (int i = 0; i < listMonths.Count; i++)
                            {
                                string tenBang = listMonths[i];
                                try
                                {
                                    CountResponse countResponse = MainForm.configs.clientES.Count<dynamic>(s => s
                                       .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");


                                       );
                                    if (countResponse.IsValid && countResponse.Count > 0)
                                        tongSuKienFull += countResponse.Count;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.ToString());
                                }

                                ISearchResponse<BienSoLuuES> response = null;

                                response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                                    .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");
                                    .TrackTotalHits(true)
                                    .Source(false)
                                    .From(0)
                                    .Size(maxRecord)
                                    .Query(q => q.Bool(b => b.Must(
                                                mu => mu.Wildcard(c => c.Field(p => p.PlateNumber).Value(biensotimkiem)),
                                                mu => mu.MatchPhrasePrefix(m => m.Field(f => f.PlateNumber).Query(biensotimkiem_CoKyTuChu)),
                                                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.VehicleTypeByAI).Query(chonLoaiXeOto)),
                                                mu => mu.Terms(c => c.Field(p => p.VehicleTypeByAI).Terms(chonLoaiXeTimKiem_term)),
                                                mu => mu.Match(m => m.Field(f => f.MauBien).Query(chonMauBienTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.MauXe).Query(chonMauXeTimKiem)),
                                                mu => mu.Match(m => m.Field(f => f.XacNhanXoa).Query(xacNhanXoa)),
                                                mu => mu.Match(m => m.Field(f => f.IsDoiChieuThanhCong).Query(isDoiChieuThanhCong)),
                                                mu => mu.Match(m => m.Field(f => f.IsDungDinhDangBS).Query(isDungDinhDangBS)),
                                                mu => mu.QueryString(qs => qs.DefaultField(f => f.ViTri).Query(tencamtimkiem).DefaultOperator(Operator.And)),
                                                mu => mu.DateRange(r => r.Field(f => f.EventDateTime).GreaterThanOrEquals(dateFrom).LessThanOrEquals(dateTo).TimeZone("+07:00"))
                                                )//endMust
                                            )//endBool
                                        )//endQuerry
                                    .Sort(srt => srt.Descending(p => p.EventDateTime))
                                    );

                                if (response.IsValid && response.Total > 0)
                                {
                                    tongDanhSach_TimKiem += response.Total;

                                    foreach (IHit<BienSoLuuES> item in response.Hits)
                                    {
                                        //    item.Id.ToString();
                                        //    item.Source.KinhDo.ToString();
                                        //    item.Source.ViDo.ToString();

                                        HienThiDTGrid_BS hienThiDTGrid = new HienThiDTGrid_BS();
                                        hienThiDTGrid.IdEvent = item.Id;
                                        //hienThiDTGrid.eventDateTime = item.Source.EventDateTime.ToString();
                                        hienThiDTGrid.TenTable = item.Index;

                                        //hienThiDTGrid.tenCamera = item.Source.ViTri;
                                        //hienThiDTGrid.tenDoiTuong = item.Source.PlateNumber;
                                        //hienThiDTGrid.idDoiTuong = item.Source.IDDoiTuong;

                                        //hienThiDTGrid.fileAnh = item.Source.VehicleImagePath;
                                        //Console.WriteLine(cbxTinh.Text);

                                        bool isFound = false;  // Biến kiểm tra có khớp mã tỉnh không

                                        if (biensotimkiem_Tinh.Count > 0)
                                        {
                                            var re = MainForm.configs.clientES.Get<BienSoLuuES>(item.Id, d => d.Index(item.Index));
                                            BienSoLuuES source = re.Source;

                                            foreach (string maTinh in biensotimkiem_Tinh)
                                            {
                                                // Kiểm tra nếu phần đầu của PlateNumber khớp với mã tỉnh
                                                if (source.PlateNumber.Substring(0, 2) == maTinh)
                                                {
                                                    hienThiDTGrids.Add(hienThiDTGrid);
                                                    isFound = true;  // Đánh dấu đã tìm thấy khớp
                                                    break;  // Thoát khỏi vòng lặp vì đã tìm thấy một mã tỉnh khớp
                                                }
                                            }

                                            // Nếu không tìm thấy bất kỳ mã tỉnh nào khớp, giảm số lượng
                                            if (!isFound)
                                            {
                                                tongDanhSach_TimKiem--;
                                            }
                                            
                                        }
                                        else
                                        {
                                            hienThiDTGrids.Add(hienThiDTGrid);
                                        }

                                    }
                                }

                                int percentage = (i + 1) * 100 / listDateTimeTimKiemsTheoNgays.Count;
                                worker.ReportProgress(percentage);
                            }
                        }
                    }

                    MainForm.configs.SetControlPropertyValue(lblTongSo, "Text", "Tổng " + tongDanhSach_TimKiem.ToString("n0") + " / " + tongSuKienFull.ToString("n0") + " sự kiện");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        private void timkiemWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBar1.Visible = picLoading.Visible = false;
            
            tongsoBanGhi = hienThiDTGrids.Count;
            if (tongsoBanGhi > 0)
            {
                toolStripPaging.Enabled = true;
                pagesCount = Convert.ToInt32(Math.Ceiling(tongsoBanGhi * 1.0 / pageRows));
                btnHienChonTracking.Enabled = btnTracking.Enabled = true;
            }
            else
            {
                btnHienChonTracking.Enabled = btnTracking.Enabled = false;
            }

            if (dataGridView.RowCount == 0)
            {
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            lblTotal.Text = StaticPool.language != "en-US" ? " Tổng số : " : "Total: "+ tongsoBanGhi.ToString("n0") + StaticPool.language != "en-US" ? " bản ghi" : " events";
            dataGridView1_CellClick(null, null);

        }

        private int currentPage = 1;
        int pagesCount = 1;
        int pageRows = 10;

        private void rebindGridForPageChange()
        {
            try
            {
                dataGridView.Rows.Clear();
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= hienThiDTGrids.Count)
                        break;
                    HienThiDTGrid_BS dtr = hienThiDTGrids[i];

                    //string stt = (dataGridView.RowCount + 1).ToString("N0");
                    string idEvent = dtr.IdEvent;
                    string bangEvent = dtr.TenTable;

                    var response = MainForm.configs.clientES.Get<BienSoLuuES>(idEvent, d => d.Index(bangEvent));
                    BienSoLuuES source = response.Source;

                    string stt = (i + 1).ToString("n0");

                    DateTime eventDateTime = source.EventDateTime;
                    string ngay = eventDateTime.ToString("dd/MM/yyyy");
                    //string gio = eventDateTime.ToString("HH:mm:ss ffff");
                    string gio = eventDateTime.ToString("HH:mm:ss");


                    string plateNumber = source.PlateNumber;

                    string viTri = source.ViTri;

                    string maSoDiemGS = source.MaSoDiemGS.ToString();
                    string maSoHuongGS = source.MaSoHuongGS.ToString();
                    string camID = source.CamID.ToString();

                    string vehicleTypeByAI = source.VehicleTypeByAI;
                    if (vehicleTypeByAI == "motor")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Xe máy" : "Motorbike";
                    }
                    else if (vehicleTypeByAI == "car")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô con" : "Car";
                    }
                    else if (vehicleTypeByAI == "truck")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô tải" : "Truck";
                    }
                    else if (vehicleTypeByAI == "bus")
                    {
                        vehicleTypeByAI = StaticPool.language != "en-US" ? "Ô tô buýt" : "Bus";
                    }

                    int vehicleType = source.VehicleType;

                    string maubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                    if (source.MauBien == 0)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển trắng" : "White";
                    }
                    else if (source.MauBien == 1)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển xanh" : "Blue";
                    }
                    else if (source.MauBien == 2)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển đỏ" : "Red";
                    }
                    else if (source.MauBien == 3)
                    {
                        maubien = StaticPool.language != "en-US" ? "Biển vàng" : "Yellow";
                    }

                    string mauXeTA = source.MauXe;
                    string tenmauxe = mauXeTA;
                    if (mauXeTA == "black" && StaticPool.language != "en-US")//Đen
                    {
                        tenmauxe = "Đen";
                    }
                    else if (mauXeTA == "white" && StaticPool.language != "en-US")//trang
                    {
                        tenmauxe = "trắng";
                    }
                    else if (mauXeTA == "gray" && StaticPool.language != "en-US")//xam
                    {
                        tenmauxe = "xám";
                    }
                    else if (mauXeTA == "grey_silver" && StaticPool.language != "en-US")//xam
                    {
                        tenmauxe = "xám bạc";
                    }
                    else if (mauXeTA == "blue" && StaticPool.language != "en-US")//Xanh nước biển
                    {
                        tenmauxe = "xanh nước biển";
                    }
                    else if (mauXeTA == "red" && StaticPool.language != "en-US")//do
                    {
                        tenmauxe = "đỏ";
                    }
                    else if (mauXeTA == "green" && StaticPool.language != "en-US")//Xanh lá cây
                    {
                        tenmauxe = "xanh lá cây";
                    }
                    else if (mauXeTA == "cyan" && StaticPool.language != "en-US")//Xanh lam
                    {
                        tenmauxe = "xanh lam";
                    }
                    else if (mauXeTA == "brown" && StaticPool.language != "en-US")//Nau
                    {
                        tenmauxe = "nâu";
                    }
                    else if (mauXeTA == "beige" && StaticPool.language != "en-US")//Be
                    {
                        tenmauxe = "be";
                    }
                    else if (mauXeTA == "bordeaux" && StaticPool.language != "en-US")//Đỏ booc-đô
                    {
                        tenmauxe = "đỏ bordeaux";
                    }
                    else if (mauXeTA == "yellow" && StaticPool.language != "en-US")//vang
                    {
                        tenmauxe = "vàng";

                    }
                    else if (mauXeTA == "orange" && StaticPool.language != "en-US")//cam
                    {
                        tenmauxe = "cam";

                    }
                    else if ((mauXeTA == "purple" || mauXeTA == "violet") && StaticPool.language != "en-US")//tim
                    {
                        tenmauxe = "tím";

                    }
                    else if (mauXeTA=="pink" && StaticPool.language != "en-US")//hong
                    {
                        tenmauxe = "hồng";
                    }

                    string dauXeDuoiXe = source.DauXeDuoiXe;

                    string logoXe = source.LogoXe.ToString();
                    string tocDoXe = source.TocDoXe.ToString();

                    string pathImageBienSo = source.PathImageBienSo;
                    string pathImagePhuongTien = source.PathImagePhuongTien;
                    string pathImageToanCanh = source.PathImageToanCanh;
                    string pathImageToanCanhVeHinh = source.PathImageToanCanhVeHinh;
                    

                    if (!MainForm.configs.localReport)
                    {
                        pathImageBienSo = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageBienSo,source.IPMay);
                        pathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImagePhuongTien, source.IPMay);
                        pathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageToanCanh, source.IPMay);
                        pathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageToanCanhVeHinh, source.IPMay);
                    }


                    string recBienSo = source.RecBienSo;
                    string recPhuongTien = source.RecPhuongTien;
                    string recGioiHan = source.RecGioiHan;

                    string isDungDinhDangBS = source.IsDungDinhDangBS.ToString();

                    string xacNhanXoa = source.XacNhanXoa.ToString();
                    string lyDoBoBienSo = source.LyDoBoBienSo;
                    string isDoiChieuThanhCong = source.IsDoiChieuThanhCong.ToString();

                    string idDoiTuong = source.IDDoiTuong.ToString();
                    string hoTenDoiTuong = source.HoTenDoiTuong;
                    string diaChiDoiTuong = source.DiaChiDoiTuong;
                    string ghiChuDoiTuong = source.GhiChuDoiTuong;
                    string canBoLienHe = source.CanBoLienHe;
                    string chucVu = source.ChucVu;
                    string donVi = source.DonVi;
                    string dienThoai = source.DienThoai;
                    string namSinhDoiTuong = source.NamSinhDoiTuong;
                    string bietDanhDoiTuong = source.BietDanhDoiTuong;
                    string vuViec = source.VuViec;

                  
                    string kinhDo = source.KinhDo.ToString();
                    string viDo = source.ViDo.ToString();
                    string ipMay = source.IPMay;

                    string confidence = source.Confidence.ToString();
                    string confidence_bs_format = source.Confidence_bs_format.ToString();
                    string confidence_mau_xe = source.Confidence_mau_xe.ToString();
                    string confidence_loai_xe = source.Confidence_loai_xe.ToString();
                    string confidence_dau_duoi = source.Confidence_dau_duoi.ToString();

                    string recognizeTime = source.RecognizeTime.ToString(); ;
                    string reCheckAIBB = source.ReCheckAIBB.ToString(); ;

                    string base64StringImgBienSo = source.Base64StringImgBienSo;
                    string base64StringImgPhuongTien = source.Base64StringImgPhuongTien;



                    //ID, IDEvent, Table, Chon, Date,Time,PlateNumber, Camera, 
                    //MaSoDIemGS, MaSoHuongGS, CamID, 
                    //VehicleTypeByAI, VehicleType, MauBien, MauXe, DauDuoi, Logo, TocDo,
                    //PathImageBienSo, PathImagePhuongTien, PathImageToanCanh, PathImageToanCanhVeHinhColum;
                    //RecBienSo, RecPhuongTien, RecGioiHan;
                    //DungDinhDangBS, XacNhanXoa, LyDoBoBienSo, DoiChieuThanhCong,
                    //IdDoiTuong, HoTenDoiTuong, DiaChiDoiTuong, GhiChuDoiTuong, CanBoLienHe, ChucVu, DonVi, DienThoai, NamSinhDoiTuong, BietDanhDoiTuong, VuViec,
                    //KinhDo, ViDo, IpMay,
                    //Confidence, ConfidenceBsFormat, ConfidenceLoaiXe, ConfidenceMauXe, ConfidenceDauDuoi, RecognizeTime, ReCheckAIBB, 
                    //Base64StringImgBienSo, Base64StringImgPhuongTien
                dataGridView.Rows.Add(
                    stt, false, ngay, gio, plateNumber, viTri,
                    vehicleTypeByAI, vehicleType, maubien, tenmauxe,
                    idEvent, bangEvent,
                    maSoDiemGS, maSoHuongGS, camID,
                    dauXeDuoiXe, logoXe, tocDoXe,
                    pathImageBienSo, pathImagePhuongTien, pathImageToanCanh, pathImageToanCanhVeHinh,
                    recBienSo, recPhuongTien, recGioiHan,
                    isDungDinhDangBS, xacNhanXoa, lyDoBoBienSo, isDoiChieuThanhCong,
                    idDoiTuong, hoTenDoiTuong, diaChiDoiTuong, ghiChuDoiTuong, canBoLienHe, chucVu, donVi, dienThoai, namSinhDoiTuong, bietDanhDoiTuong, vuViec,
                    kinhDo, viDo, ipMay,
                    confidence, confidence_bs_format, confidence_loai_xe,confidence_mau_xe, confidence_dau_duoi, recognizeTime, reCheckAIBB, 
                    base64StringImgBienSo, base64StringImgPhuongTien

                    );
                    if (dtr.IDDoiTuong > 0)
                    {
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.Gray;
                    }
                    if (xacNhanXoa == "True")
                    {
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.BackColor = Color.Gray;
                    }
                    if (isDoiChieuThanhCong == "True")
                    {
                        dataGridView.Rows[dataGridView.RowCount - 1].DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
                //UpdateStatus();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Console.WriteLine(ex);
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void toolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                progressBar1.Visible = picLoading.Visible = true;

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

                progressBar1.Visible = picLoading.Visible = false;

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

        DateTime EventDateTime_current = DateTime.Now;
        int MaSoDiemGS_current = 0;
        public void hienThongTin(DataGridViewRow row)
        {
            try
            {

                panelXemAnh.Visible = false;

                //btnVideo.Visible = false;
                string bienso = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();
                string fileAnhBienSoTimKiem = dataGridView.CurrentRow.Cells["PathImageToanCanhVeHinhColum"].Value.ToString();
                string idEvent = dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString();
                string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();

                lblChiTietBS.Text = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();

                ISearchResponse<BienSoLuuES> response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                    .Index(bangEvent) //or specify index via settings.DefaultIndex("mytweetindex");
                    .Size(1)
                    .Query(q => q
                        .Bool(b => b
                            .Must(mu => mu
                                .Match(m => m
                                    .Field(f => f.PlateNumber)
                                    .Query(bienso)
                                ), mu => mu
                                .Match(m => m
                                    .Field(f => f.PathImageToanCanhVeHinh)
                                    .Query(fileAnhBienSoTimKiem)
                                )
                            )

                        )
                    )
                );

                if (response.IsValid)
                {

                    //st.Start();
                    //BienSoLuuES bienSoLuuES = (BienSoLuuES)response. .Source;

                    foreach (IHit<BienSoLuuES> item in response.Hits)
                    {
                        HienThiDTGrid_BS hienThiDTGrid = new HienThiDTGrid_BS();
                        hienThiDTGrid.IdEvent = item.Id;
                        hienThiDTGrid.TenTable = item.Index;

                        hienThiDTGrid.EventDateTime = item.Source.EventDateTime;

                        EventDateTime_current = item.Source.EventDateTime;
                        MaSoDiemGS_current = item.Source.MaSoDiemGS;

                        hienThiDTGrid.ViTri = item.Source.ViTri;
                        hienThiDTGrid.PlateNumber = item.Source.PlateNumber;
                        hienThiDTGrid.IDDoiTuong = item.Source.IDDoiTuong;

                        hienThiDTGrid.PathImageToanCanh = item.Source.PathImageBienSo;

                        hienThiDTGrids.Add(hienThiDTGrid);

                        if (item.Source.IsDoiChieuThanhCong)
                            lblChiTietBS.BackColor = Color.Red;
                        else
                            lblChiTietBS.BackColor = Color.FromArgb(255, 128, 0);

                        DateTime dtTime = item.Source.EventDateTime;
                        string bienSo = item.Source.PlateNumber;
                        lblNgayGio.Text = bienSo + " " + dtTime.ToString("dd/MM/yyyy HH:mm:ss");

                        //evuviecTracking.EventDateTime = dtTime;
                        //evuviecTracking.PlateNumber = bienSo;
                        //evuviecTracking.ViTri = item.Source.ViTri;
                        //evuviecTracking.KinhDo = item.Source.KinhDo.ToString();
                        //evuviecTracking.ViDo = item.Source.ViDo.ToString();
                        //evuviecTracking.VehicleImagePath = item.Source.VehicleImagePath;
                        //evuviecTracking.IPMayXuLy = item.Source.IPMay;
                        //evuviecTracking.MaSoDiemGS = item.Source.MaSoDiemGS;

                        //0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                        lblChiTietMauBien.BackColor = Color.Transparent;
                        string maubien = "Biển trắng";
                        if (item.Source.MauBien == 0)
                        {
                            maubien = "Biển trắng";
                            lblChiTietMauBien.BackColor = Color.White;
                        }
                        else if (item.Source.MauBien == 1)
                        {
                            maubien = "Biển xanh";
                            lblChiTietMauBien.BackColor = Color.Blue;
                        }
                        else if (item.Source.MauBien == 2)
                        {
                            maubien = "Biển đỏ";
                            lblChiTietMauBien.BackColor = Color.Green;
                        }
                        else if (item.Source.MauBien == 3)
                        {
                            maubien = "Biển vàng";
                            lblChiTietMauBien.BackColor = Color.Yellow;
                        }


                        lblChiTietMauBien.Text = maubien;

                        string loaixe = "Xe mô tô";
                        //-1 xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto con, 3-oto tai, 4-bus
                        if (item.Source.VehicleType == -1)
                            loaixe = "Xe máy điện";
                        else if (item.Source.VehicleType == 0)
                            loaixe = "Xe gắn máy";
                        else if (item.Source.VehicleType == 1)
                            loaixe = "Xe mô tô";
                        else if (item.Source.VehicleType >= 2)
                            loaixe = "Ôtô";
                        //else if (item.Source.VehicleType == 3)
                        //    loaixe = "Ôtô tải";
                        //else if (item.Source.VehicleType == 4)
                        //    loaixe = "Ôtô khách";
                        if (item.Source.VehicleTypeByAI == "motor")
                        {
                            loaixe = "Xe mô tô";
                            lblChiTietMauXe.Text = "";
                            lblChiTietMauXe.BackColor = Color.Transparent;
                            lblChiTietMauXe.ForeColor = Color.Black;
                        }
                        else
                        {
                            loaixe = "Ôtô";

                        }
                        lblChiTietLoaiXe.Text = loaixe;

                        if (loaixe.Contains("Ôtô"))
                        {
                            if (item.Source.VehicleTypeByAI == "car")
                                loaixe = "Ôtô con";
                            else if (item.Source.VehicleTypeByAI == "truck")
                                loaixe = "Ôtô tải";
                            else if (item.Source.VehicleTypeByAI == "bus")
                                loaixe = "Ôtô khách";

                            lblChiTietLoaiXe.Text = loaixe;

                            lblChiTietMauXe.Text = "";
                            lblChiTietMauXe.BackColor = Color.Transparent;
                            lblChiTietMauXe.ForeColor = Color.Black;
                            string mauxe = "";
                            if (item.Source.MauXe == "black")//Đen
                            {
                                mauxe = "Đen";
                                lblChiTietMauXe.BackColor = Color.Black;
                                lblChiTietMauXe.ForeColor = Color.White;
                            }
                            else if (item.Source.MauXe == "white")//trang
                            {
                                mauxe = "trắng";
                                lblChiTietMauXe.BackColor = Color.White;
                            }
                            else if (item.Source.MauXe == "gray")//xam
                            {
                                mauxe = "xám";
                                lblChiTietMauXe.BackColor = Color.Gray;
                            }
                            else if (item.Source.MauXe == "grey_silver")//xam
                            {
                                mauxe = "xám bạc";
                                lblChiTietMauXe.BackColor = Color.Gray;
                            }
                            else if (item.Source.MauXe.Contains("blue"))//Xanh nước biển
                            {
                                mauxe = "xanh nước biển";
                                lblChiTietMauXe.BackColor = Color.Blue;
                            }
                            else if (item.Source.MauXe.Contains("red"))//do
                            {
                                mauxe = "đỏ";
                                lblChiTietMauXe.BackColor = Color.Red;
                            }
                            else if (item.Source.MauXe.Contains("green"))//Xanh lá cây
                            {
                                mauxe = "xanh lá cây";
                                lblChiTietMauXe.BackColor = Color.Green;
                            }
                            else if (item.Source.MauXe.Contains("cyan"))//Xanh lam
                            {
                                mauxe = "xanh lam";
                                lblChiTietMauXe.BackColor = Color.Cyan;
                            }
                            else if (item.Source.MauXe.Contains("brown"))//Nau
                            {
                                mauxe = "nâu";
                                lblChiTietMauXe.BackColor = Color.Brown;
                            }
                            else if (item.Source.MauXe.Contains("beige"))//Be
                            {
                                mauxe = "be";
                                lblChiTietMauXe.BackColor = Color.Beige;
                            }
                            else if (item.Source.MauXe.Contains("bordeaux"))//Đỏ booc-đô
                            {
                                mauxe = "đỏ bordeaux";
                                lblChiTietMauXe.BackColor = Color.Maroon;
                            }
                            else if (item.Source.MauXe.Contains("yellow"))//vang
                            {
                                mauxe = "vàng";
                                lblChiTietMauXe.BackColor = Color.Yellow;

                            }
                            else if (item.Source.MauXe.Contains("orange"))//cam
                            {
                                mauxe = "cam";
                                lblChiTietMauXe.BackColor = Color.Orange;

                            }
                            else if (item.Source.MauXe.Contains("purple") || item.Source.MauXe.Contains("violet"))//tim
                            {
                                mauxe = "tím";
                                lblChiTietMauXe.BackColor = Color.Purple;

                            }
                            else if (item.Source.MauXe.Contains("pink"))//hong
                            {
                                mauxe = "hồng";
                                lblChiTietMauXe.BackColor = Color.Pink;
                            }

                            lblChiTietMauXe.Visible = true;
                            lblChiTietMauXe.Text = "Màu xe: " + mauxe;
                        }
                        else
                        {
                            //lblChiTietMauXe.Visible = false;
                        }


                        if (MainForm.configs.localReport)
                        {
                            fileAnhBienSo = item.Source.PathImageBienSo;
                            fileAnhToanCanh = item.Source.PathImageToanCanh;
                            fileAnhPhuongTien = item.Source.PathImagePhuongTien;
                            fileAnhToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;

                            MainForm.configs.LoadAnh(fileAnhBienSo, picBienSo);
                            MainForm.configs.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                        }
                        else
                        {
                            fileAnhBienSo = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            fileAnhPhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            fileAnhToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            fileAnhToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                            textBox1.Text = fileAnhToanCanhVeHinh;

                            MainForm.configs.LoadAnh(fileAnhBienSo, picBienSo);
                            MainForm.configs.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                            //if (!MainForm.configs.DoesImageExistRemotely(fileAnhBienSo) || !MainForm.configs.DoesImageExistRemotely(fileAnhToanCanhVeHinh))
                            //{
                            //    MessageBox.Show("Kiểm tra server public ảnh qua mạng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            //}
                            //else
                            //{
                            //    MainForm.configs.LoadAnh(fileAnhBienSo, picBienSo);
                            //    MainForm.configs.LoadAnh(fileAnhToanCanhVeHinh, picAnh);
                            //}
                        }


                        recodingPath = fileAnhToanCanh + ".mp4";
                        //btnVideo.Visible = item.Source.IsDoiChieuThanhCong;

                        if (picAnh.Image != null)
                        {
                            System.Drawing.Image image = picAnh.Image;
                            using (Graphics g = Graphics.FromImage(image))
                            {
                                //Font font = new Font("Arial", 20, FontStyle.Bold, GraphicsUnit.Pixel);
                                //Font fontNho = new Font("Arial", 14, FontStyle.Bold, GraphicsUnit.Pixel);
                                SolidBrush blueBrush = new SolidBrush(Color.Red);
                                Pen penRed = new Pen(Color.Red, 5);

                                System.Drawing.Rectangle recVePhuongTien = System.Drawing.Rectangle.Empty;
                                string recLoaiXe = item.Source.RecPhuongTien;
                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {

                                }
                                else
                                {
                                    recLoaiXe = item.Source.RecBienSo;
                                }

                                // Create font and brush.
                                System.Drawing.Font drawFont = new System.Drawing.Font("Arial", 40);
                                SolidBrush drawBrush = new SolidBrush(Color.Red);

                                if (recLoaiXe.Length > 6 && recLoaiXe.Contains(";"))
                                {
                                    string[] recLoaiXe_split = recLoaiXe.Split(';');
                                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                                    int.TryParse(recLoaiXe_split[0], out rec_x);
                                    int.TryParse(recLoaiXe_split[1], out rec_y);
                                    int.TryParse(recLoaiXe_split[2], out rec_w);
                                    int.TryParse(recLoaiXe_split[3], out rec_h);
                                    recVePhuongTien = new System.Drawing.Rectangle(rec_x, rec_y, rec_w, rec_h);
                                    g.DrawRectangle(penRed, recVePhuongTien);

                                    //g.DrawString("cao/rong " + (double)rec_h / rec_w, drawFont, drawBrush, rec_x, rec_y);
                                }
                            }
                        }
                        break;
                    }
                }

                if (picAnh.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnh.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void resetThongTin()
        {
            try
            {
                btnHienChonTracking.Enabled = false;
                dataGridView.Columns["ChonColumn"].Visible = btnTracking.Visible = false;

                lblChiTietMauBien.Text = "...";
                lblChiTietMauXe.Text = "...";
                lblChiTietLoaiXe.Text = "...";

                lblChiTietBS.Text = "...";
                progressBar1.Value = 0;
                printTitle1 = "";
                printTitle2 = "";
                dateFrom = DateTime.Now;
                dateTo = DateTime.Now;
                commandDK = "";

                lblTotal.Text = "Số bản ghi: 0";
                dataGridView.Rows.Clear();
                progressBar1.Visible = picLoading.Visible = false;
                toolStripPaging.Enabled = false;
                pagesCount = 1;

                MainForm.configs.SetImagePictureBox(picBienSo, null);
                MainForm.configs.SetImagePictureBox(picAnh, null);

                fileAnhBienSo = "";
                fileAnhToanCanh = "";
                fileAnhToanCanhVeHinh = "";
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private async void btnXuatExcell_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    dataGridView.Columns["RecognizeTimeColumn"].Visible = false;
            //    ExportDGV.PrintTitle = "BÁO CÁO SỰ KIỆN BIỂN SỐ";                

            //    ExportDGV.PrintTitleDetail1 = printTitle1;
            //    ExportDGV.PrintTitleDetail2 = printTitle2;
            //    //ExportDGV.CompanyName = MainForm.configs.companyName;
            //    //ExportDGV.CompanyAddress = MainForm.configs.companyAddress;
            //    ExportDGV.IsLanscape = true;
            //    ExportDGV.FastExport = true;
            //    //ExportDGV.ZoomSize = 90;
            //    ExportDGV.HeaderHeight = 50;
            //    ExportDGV.DisplayPrintOption = true;
            //    ExportDGV.PrintDateTime = true;
            //    ExportDGV.PrintNotice = true;
            //    ExportDGV.FitToPageWidth = false;
            //    ExportDGV.Export(dataGridView);
            //    dataGridView.Columns["RecognizeTimeColumn"].Visible = true;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = "Bạn muốn xuất dữ liệu excel cho " + (hienThiDTGrids.Count - 1).ToString() + " bản ghi?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MainForm.configs.SetControlPropertyValue(picLoading, "Visible", true);
                    await ChayLoadTatCaThongTin();
                    MainForm.configs.SetControlPropertyValue(picLoading, "Visible", false);
                    frmCheckbox frm2 = new frmCheckbox();
                    if (frm2.ShowDialog() == DialogResult.OK)
                    {
                        if (hienThiDTGrids.Count > 0)
                        {
                            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                            using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo("BaoCaoBienSo.xlsx")))
                            {
                                //create an instance of the the first sheet in the loaded file
                                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                                worksheet.Cells[1, 1].Value = "Báo cáo số liệu nhận dạng biển số từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                                int k = 4;
                                if (!frm2.BienSo) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.MauBien) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.LoaiXe) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.MauXe) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.ViTri) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.HoTen) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.VuViec) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.IPMay) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.PathBS) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.PathTC) worksheet.DeleteColumn(k); else k++;
                                for (int i = 0; i < hienThiDTGrids.Count; i++)
                                {
                                    worksheet.Cells[3 + i, 1].Value = (i + 1).ToString();
                                    worksheet.Cells[3 + i, 2].Value = hienThiDTGrids[i].EventDateTime.ToString("dd/MM/yyyy");
                                    worksheet.Cells[3 + i, 3].Value = hienThiDTGrids[i].EventDateTime.ToString("HH:mm:ss");
                                    int j = 4;
                                    if (frm2.BienSo)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].PlateNumber;
                                        j++;
                                    }
                                    if (frm2.MauBien)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].MauBienString;
                                        j++;
                                    }
                                    if (frm2.LoaiXe)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].VehicleTypeByAI;
                                        j++;
                                    }
                                    if (frm2.MauXe)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].MauXe;
                                        j++;
                                    }
                                    if (frm2.ViTri)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].ViTri;
                                        j++;
                                    }
                                    if (frm2.HoTen)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].HoTenDoiTuong;
                                        j++;
                                    }
                                    if (frm2.VuViec)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].VuViec;
                                        j++;
                                    }
                                    if (frm2.IPMay)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].IPMay;
                                        j++;
                                    }
                                    if (frm2.PathBS)
                                    {
                                        Image _image = null;
                                        if (MainForm.configs.localReport)
                                        {
                                            _image = Image.FromFile(hienThiDTGrids[i].PathImageBienSo);
                                        }
                                        else
                                        {
                                            picTemp.Load(hienThiDTGrids[i].PathImageBienSo);
                                            _image = picTemp.Image;
                                            picTemp.Visible = false;
                                        }
                                        using (var image = _image)
                                        {
                                            // Calculate aspect ratio
                                            double aspectRatio = (double)image.Width / image.Height;

                                            // Add the image to the worksheet
                                            var picture = worksheet.Drawings.AddPicture($"Image_{i}_{j}", image);

                                            // Target cell
                                            var cell = worksheet.Cells[3 + i, j];

                                            // Desired column width in pixels
                                            const double targetColumnWidthInPixels = 150;

                                            // Calculate dimensions
                                            double targetRowHeightInPixels = targetColumnWidthInPixels / aspectRatio;
                                            double targetColumnWidth = targetColumnWidthInPixels / 7;
                                            double targetRowHeight = targetRowHeightInPixels / 1.3;

                                            // Adjust column width and row height
                                            worksheet.Column(cell.Start.Column).Width = targetColumnWidth;
                                            worksheet.Row(cell.Start.Row).Height = targetRowHeight;

                                            // Position and resize the picture to fit the cell
                                            picture.SetPosition(cell.Start.Row - 1, 0, cell.Start.Column - 1, 0);
                                            picture.SetSize((int)targetColumnWidthInPixels, (int)targetRowHeightInPixels);
                                        };
                                        j++;
                                    }
                                    if (frm2.PathTC)
                                    {
                                        Image _image = null;
                                        if (MainForm.configs.localReport)
                                        {
                                            _image = Image.FromFile(hienThiDTGrids[i].PathImagePhuongTien);
                                        }
                                        else
                                        {
                                            picTemp.Load(hienThiDTGrids[i].PathImagePhuongTien);
                                            _image = picTemp.Image;
                                            picTemp.Visible = false;
                                        }
                                        using (var image = _image)
                                        {
                                            // Calculate aspect ratio
                                            double aspectRatio = (double)image.Width / image.Height;

                                            // Add the image to the worksheet
                                            var picture = worksheet.Drawings.AddPicture($"Image_{i}_{j}", image);

                                            // Target cell
                                            var cell = worksheet.Cells[3 + i, j];

                                            // Desired column width in pixels
                                            const double targetColumnWidthInPixels = 150;

                                            // Calculate dimensions
                                            double targetRowHeightInPixels = targetColumnWidthInPixels / aspectRatio;
                                            double targetColumnWidth = targetColumnWidthInPixels / 7;
                                            double targetRowHeight = targetRowHeightInPixels / 1.3;

                                            // Adjust column width and row height
                                            worksheet.Column(cell.Start.Column).Width = targetColumnWidth;
                                            worksheet.Row(cell.Start.Row).Height = targetRowHeight;

                                            // Position and resize the picture to fit the cell
                                            picture.SetPosition(cell.Start.Row - 1, 0, cell.Start.Column - 1, 0);
                                            picture.SetSize((int)targetColumnWidthInPixels, (int)targetRowHeightInPixels);
                                        };
                                        //worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].PathImageToanCanhVeHinh;
                                        j++;
                                    }
                                    //worksheet.Cells[3 + i, 10].Value = hienThiDTGrids[i].BietDanhDoiTuong;

                                }
                                //worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                                saveFileDialog2.FileName = "BaoCaoBS_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                                //string anhSave = MainForm.configs.CreateImageFolderSaveAnh();
                                if (saveFileDialog2.ShowDialog() == DialogResult.OK)
                                {
                                    string filePath = saveFileDialog2.FileName;
                                    //string fileAnh = anhSave + "/TocDo_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";
                                    //string fileAnh = System.Windows.Forms.Application.StartupPath + "/Excel/BaoCaoBS_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + ".xlsx";


                                    //save the changes
                                    excelPackage.SaveAs(filePath);
                                    if (filePath != "" && File.Exists(filePath))
                                    {
                                        Process process = new Process();
                                        ProcessStartInfo startInfo = new ProcessStartInfo();
                                        startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                                        startInfo.FileName = "cmd.exe";

                                        //startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c:v libx264 -preset veryfast " + output;
                                        startInfo.Arguments = "/c " + filePath;
                                        //ffmpeg.exe -i 
                                        process.StartInfo = startInfo;
                                        process.Start();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }


        private async Task ChayLoadTatCaThongTin()
        {
            System.Action myaction = () =>
            {
                try
                {                    
                    for (int i = 0; i < hienThiDTGrids.Count; i++)
                    {
                        HienThiDTGrid_BS dtr = hienThiDTGrids[i];

                        //string stt = (dataGridView.RowCount + 1).ToString("N0");
                        string idEvent = dtr.IdEvent;
                        string bangEvent = dtr.TenTable;

                        var response = MainForm.configs.clientES.Get<BienSoLuuES>(idEvent, d => d.Index(bangEvent));
                        BienSoLuuES source = response.Source;

                        string stt = (i + 1).ToString("n0");

                        DateTime eventDateTime = source.EventDateTime;
                        string ngay = eventDateTime.ToString("dd/MM/yyyy");
                        //string gio = eventDateTime.ToString("HH:mm:ss ffff");
                        string gio = eventDateTime.ToString("HH:mm:ss");


                        string plateNumber = source.PlateNumber;

                        string viTri = source.ViTri;

                        string maSoDiemGS = source.MaSoDiemGS.ToString();
                        string maSoHuongGS = source.MaSoHuongGS.ToString();
                        string camID = source.CamID.ToString();

                        string vehicleTypeByAI = source.VehicleTypeByAI;
                        if(vehicleTypeByAI == "motor")
                        {
                            vehicleTypeByAI = "Xe máy";
                        }
                        else if (vehicleTypeByAI == "car")
                        {
                            vehicleTypeByAI = "Ô tô con";
                        }
                        else if (vehicleTypeByAI == "truck")
                        {
                            vehicleTypeByAI = "Ô tô tải";
                        }
                        else if (vehicleTypeByAI == "bus")
                        {
                            vehicleTypeByAI = "Ô tô buýt";
                        }

                        int vehicleType = source.VehicleType;

                        string maubien = "Biển trắng";
                        if (source.MauBien == 0)
                        {
                            maubien = "Biển trắng";
                        }
                        else if (source.MauBien == 1)
                        {
                            maubien = "Biển xanh";
                        }
                        else if (source.MauBien == 2)
                        {
                            maubien = "Biển đỏ";
                        }
                        else if (source.MauBien == 3)
                        {
                            maubien = "Biển vàng";
                        }

                        string mauXeTA = source.MauXe;
                        string tenmauxe = "";
                        if (mauXeTA == "black")//Đen
                        {
                            tenmauxe = "Đen";
                        }
                        else if (mauXeTA == "white")//trang
                        {
                            tenmauxe = "trắng";
                        }
                        else if (mauXeTA == "gray")//xam
                        {
                            tenmauxe = "xám";
                        }
                        else if (mauXeTA == "blue")//Xanh nước biển
                        {
                            tenmauxe = "xanh nước biển";
                        }
                        else if (mauXeTA == "red")//do
                        {
                            tenmauxe = "đỏ";
                        }
                        else if (mauXeTA == "green")//Xanh lá cây
                        {
                            tenmauxe = "xanh lá cây";
                        }
                        else if (mauXeTA == "cyan")//Xanh lam
                        {
                            tenmauxe = "xanh lam";
                        }
                        else if (mauXeTA == "brown")//Nau
                        {
                            tenmauxe = "nâu";
                        }
                        else if (mauXeTA == "beige")//Be
                        {
                            tenmauxe = "be";
                        }
                        else if (mauXeTA == "bordeaux")//Đỏ booc-đô
                        {
                            tenmauxe = "đỏ bordeaux";
                        }
                        else if (mauXeTA == "yellow")//vang
                        {
                            tenmauxe = "vàng";

                        }
                        else if (mauXeTA == "orange")//cam
                        {
                            tenmauxe = "cam";

                        }
                        else if (mauXeTA == "purple" || mauXeTA == "violet")//tim
                        {
                            tenmauxe = "tím";

                        }
                        else if (mauXeTA == "pink")//hong
                        {
                            tenmauxe = "hồng";
                        }



                        //string dauXeDuoiXe = source.DauXeDuoiXe;

                        //string logoXe = source.LogoXe.ToString();
                        //string tocDoXe = source.TocDoXe.ToString();

                        string pathImageBienSo = source.PathImageBienSo;
                        string pathImagePhuongTien = source.PathImagePhuongTien;
                        string pathImageToanCanh = source.PathImageToanCanh;
                        string pathImageToanCanhVeHinh = source.PathImageToanCanhVeHinh;


                        if (!MainForm.configs.localReport)
                        {
                            pathImageBienSo = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageBienSo, source.IPMay);
                            pathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImagePhuongTien, source.IPMay);
                            pathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageToanCanh, source.IPMay);
                            pathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(source.PathImageToanCanhVeHinh, source.IPMay);
                        }


                        string recBienSo = source.RecBienSo;
                        string recPhuongTien = source.RecPhuongTien;
                        string recGioiHan = source.RecGioiHan;

                        string isDungDinhDangBS = source.IsDungDinhDangBS.ToString();

                        string xacNhanXoa = source.XacNhanXoa.ToString();
                        string lyDoBoBienSo = source.LyDoBoBienSo;
                        string isDoiChieuThanhCong = source.IsDoiChieuThanhCong.ToString();

                        string idDoiTuong = source.IDDoiTuong.ToString();
                        string hoTenDoiTuong = source.HoTenDoiTuong;
                        string diaChiDoiTuong = source.DiaChiDoiTuong;
                        string ghiChuDoiTuong = source.GhiChuDoiTuong;
                        string canBoLienHe = source.CanBoLienHe;
                        string chucVu = source.ChucVu;
                        string donVi = source.DonVi;
                        string dienThoai = source.DienThoai;
                        string namSinhDoiTuong = source.NamSinhDoiTuong;
                        string bietDanhDoiTuong = source.BietDanhDoiTuong;
                        string vuViec = source.VuViec;


                        //string kinhDo = source.KinhDo.ToString();
                        //string viDo = source.ViDo.ToString();
                        string ipMay = source.IPMay;
                        hienThiDTGrids[i].EventDateTime = eventDateTime;
                        hienThiDTGrids[i].PlateNumber = plateNumber;
                        hienThiDTGrids[i].MauBienString = maubien;
                        hienThiDTGrids[i].VehicleTypeByAI = vehicleTypeByAI;
                        hienThiDTGrids[i].MauXe = tenmauxe;
                        hienThiDTGrids[i].ViTri = viTri;
                        hienThiDTGrids[i].HoTenDoiTuong = hoTenDoiTuong;
                        hienThiDTGrids[i].BietDanhDoiTuong = bietDanhDoiTuong;
                        hienThiDTGrids[i].VuViec = vuViec;
                        hienThiDTGrids[i].IPMay = ipMay;
                        hienThiDTGrids[i].PathImageBienSo = pathImageBienSo;
                        hienThiDTGrids[i].PathImagePhuongTien = pathImagePhuongTien;
                        hienThiDTGrids[i].PathImageToanCanhVeHinh = pathImageToanCanhVeHinh;
                    }                
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

            // Làm gì đó sau khi chạy Task ở đây
            Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

            // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
        }

    private void timkiemWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void cmiSuaBienSo_Click(object sender, EventArgs e)
        {
            try
            {
                frmThongTin frm = new frmThongTin();
                frm.TieuDe = "Biển số mới";
                frm.ThongTin = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    string idEvent = dataGridView.CurrentRow.Cells["IDEventColumn"].Value.ToString();
                    string bangEvent = dataGridView.CurrentRow.Cells["BangEventColumn"].Value.ToString();
                    //string bienso = dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value.ToString();
                    //string vehicleImagePath = dataGridView.CurrentRow.Cells["PathImageToanCanhColumn"].Value.ToString();

                    var response = MainForm.configs.clientES.Update<BienSoLuuES, BienSoLuuES_update>(idEvent, d => d
                                                                .Index(bangEvent)
                                                                .Doc(new BienSoLuuES_update
                                                                {
                                                                    PlateNumber = frm.ThongTin,
                                                                    XacNhanXoa = false
                                                                }));

                    if(response.Result == Result.Updated)
                    {
                        dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value = frm.ThongTin;
                    }
                    
                    //ISearchResponse <BienSoLuuES> response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                    //    .Index(bangEvent) //or specify index via settings.DefaultIndex("mytweetindex");
                    //    .Size(1)
                    //    .Query(q => q
                    //        .Bool(b => b
                    //            .Must(mu => mu
                    //                .Match(m => m
                    //                    .Field(f => f.PlateNumber)
                    //                    .Query(bienso)
                    //                ), mu => mu
                    //                .Match(m => m
                    //                    .Field(f => f.VehicleImagePath)
                    //                    .Query(vehicleImagePath)
                    //                )
                    //            )

                    //        )
                    //    )
                    //);

                    //if (response.IsValid)
                    //{
                    //    foreach (IHit<BienSoLuuES> item in response.Hits)
                    //    {
                    //        BienSoLuuES bienSoLuuES = (BienSoLuuES)item.Source;
                    //        bienSoLuuES.PlateNumber = frm.ThongTin;

                    //        MainForm.configs.clientES.UpdateAsync<BienSoLuuES>(idEvent, u => u.Index(bangEvent).Doc(bienSoLuuES));

                    //        dataGridView.CurrentRow.Cells["PlateNumberColumn"].Value = frm.ThongTin;
                    //        break;
                    //    }
                    //}

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void cmiXoaDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                //if (MainForm.configs.currentUser.BCSuKien.Contains("Xoa=True"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = "Bạn có chắc muốn xóa thông tin này ?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                        {
                            foreach (DataGridViewRow row in dataGridView.SelectedRows)
                            {
                                string idEvent = row.Cells["IDEventColumn"].Value.ToString();
                                string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                                string bienso = row.Cells["PlateNumberColumn"].Value.ToString();
                                //string vehicleImagePath = row.Cells["PathImageToanCanhColumn"].Value.ToString();                 
                                var response = MainForm.configs.clientES.Update<BienSoLuuES, BienSoLuuES_update>(idEvent, d => d
                                .Index(bangEvent)
                                .Doc(new BienSoLuuES_update
                                {
                                    PlateNumber = bienso,
                                    XacNhanXoa = true
                                }));
                                if (response.Result == Result.Updated)
                                {
                                    dataGridView.Rows.RemoveAt(row.Index);
                                }

                                //ISearchResponse<BienSoLuuES> response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                                //    .Index(bangEvent) //or specify index via settings.DefaultIndex("mytweetindex");
                                //    .Size(1)
                                //    .Query(q => q
                                //        .Bool(b => b
                                //            .Must(mu => mu
                                //                .Match(m => m
                                //                    .Field(f => f.PlateNumber)
                                //                    .Query(bienso)
                                //                ), mu => mu
                                //                .Match(m => m
                                //                    .Field(f => f.VehicleImagePath)
                                //                    .Query(vehicleImagePath)
                                //                )
                                //            )

                                //        )
                                //    )
                                //);

                                //if (response.IsValid)
                                //{
                                //    //st.Start();
                                //    //BienSoLuuES bienSoLuuES = (BienSoLuuES)response. .Source;

                                //    foreach (IHit<BienSoLuuES> item in response.Hits)
                                //    {
                                //        BienSoLuuES bienSoLuuES = (BienSoLuuES)item.Source;
                                //        bienSoLuuES.XacNhanXoa = true;

                                //        MainForm.configs.clientES.UpdateAsync<BienSoLuuES>(idEvent, u => u.Index(bangEvent).Doc(bienSoLuuES));
                                //        break;
                                //    }
                                //}

                                //dataGridView1.CurrentRow.DefaultCellStyle.BackColor = Color.Green;
                                //dataGridView.Rows.RemoveAt(row.Index);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        DateTime lastThayDoiBienSo = DateTime.Now.AddMinutes(-10);
        private void txtBienSo_TextChanged(object sender, EventArgs e)
        {
            lastThayDoiBienSo = DateTime.Now;
        }

        private void lblChiTietBS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(lblChiTietBS.Text);
        }

        private void btnLayLaiDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                //if (MainForm.configs.currentUser.BCSuKien.Contains("Xoa=True"))
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = "Bạn có chắc muốn lấy lại thông tin này ?";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                        {
                            foreach (DataGridViewRow row in dataGridView.SelectedRows)
                            {
                                string idEvent = row.Cells["IDEventColumn"].Value.ToString();
                                string bangEvent = row.Cells["BangEventColumn"].Value.ToString();
                                string bienso = row.Cells["PlateNumberColumn"].Value.ToString();
                                //string vehicleImagePath = row.Cells["PathImageToanCanhColumn"].Value.ToString();                 
                                var response = MainForm.configs.clientES.Update<BienSoLuuES, BienSoLuuES_update>(idEvent, d => d
                                .Index(bangEvent)
                                .Doc(new BienSoLuuES_update
                                {
                                    PlateNumber = bienso,
                                    XacNhanXoa = false
                                }));
                                if (response.Result == Result.Updated)
                                {
                                    dataGridView.Rows.RemoveAt(row.Index);
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (picAnh.Image != null)
            {
                panelXemAnh.Visible = true;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
            }
        }


        #region CopyVideo
        string recodingPath = "";
        int numberCut = 0;
        private void btnVideo_Click(object sender, EventArgs e)
        {
            try
            {
                string commandGetinfor_GhiHinh = "select top(1) * from tblRecordingFile where CameraID = " + MaSoDiemGS_current + " and CreationTime <= '" + EventDateTime_current + "' order by id desc";
                Configuration.logger.Information(commandGetinfor_GhiHinh);
                DataTable dt = MainForm.configs.databaseConnection_Cam.GetTable(commandGetinfor_GhiHinh);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();

                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (EventDateTime_current - CreationTime).TotalSeconds;
                    DateTime LastWriteTime = Convert.ToDateTime(dtr["LastWriteTime"].ToString());

                    if (LastWriteTime < EventDateTime_current && numberCut == 0)
                    {
                        //Check file exist or not
                        if (MaSoDiemGS_current >= 0)
                        {
                            if (MainForm.configs.SendCutFileRequest(MaSoDiemGS_current, Configuration.View100Server_Cam))
                            {
                                Thread.Sleep(500);
                                numberCut = 1;
                                btnVideo_Click(null, null);
                                numberCut = 0;
                                return;
                            }
                        }
                    }

                    MainForm.configs.MoVideoTuView100(deltatime, fileGhiHinh, MaSoDiemGS_current);
                }
                //MainForm.configs.MoVideoTuView100(5);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region Tracking
        private void btnHienChonTracking_Click(object sender, EventArgs e)
        {
            dataGridView.Columns["ChonColumn"].Visible = !dataGridView.Columns["ChonColumn"].Visible;
            btnTracking.Visible = dataGridView.Columns["ChonColumn"].Visible;
        }

        private void btnTracking_Click(object sender, EventArgs e)
        {
            try
            {
                List<DoiTuongChonTracking> doiTuongChonTrackings = new List<DoiTuongChonTracking>();

                //bỏ qua tích chọn tất cả
                if (dataGridView.Columns["ChonColumn"].Visible)
                {
                    double kinhDoDouble_last = 0;
                    double viDoDouble_last = 0;
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        bool isChonIn = Convert.ToBoolean(dataGridView.Rows[i].Cells["ChonColumn"].Value.ToString());
                        if (isChonIn)
                        {
                            DoiTuongChonTracking doiTuongChonTracking = new DoiTuongChonTracking();
                            doiTuongChonTracking.loaiBaoCao = 1;

                            string ngayString = dataGridView.Rows[i].Cells["DateColumn"].Value.ToString();
                            string gioString = dataGridView.Rows[i].Cells["TimeColumn"].Value.ToString();
                            doiTuongChonTracking.ngaygio = DateTime.ParseExact(ngayString + " " + gioString, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                     
                            doiTuongChonTracking.tenbang = dataGridView.Rows[i].Cells["BangEventColumn"].Value.ToString();
                            doiTuongChonTracking.idElasticBienSo = dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString();
                            doiTuongChonTracking.bienSo = dataGridView.Rows[i].Cells["PlateNumberColumn"].Value.ToString();
                            doiTuongChonTracking.vitri = dataGridView.Rows[i].Cells["CameraColumn"].Value.ToString();
                            doiTuongChonTracking.vehicleimagepath = dataGridView.Rows[i].Cells["PathImageToanCanhColumn"].Value.ToString();
                            double kinhDoDouble = 0;
                            double.TryParse(dataGridView.Rows[i].Cells["KinhDoColumn"].Value.ToString(), out kinhDoDouble);                            
                            doiTuongChonTracking.kinhdo = kinhDoDouble;
                            double viDoDouble = 0;
                            double.TryParse(dataGridView.Rows[i].Cells["ViDoColumn"].Value.ToString(), out viDoDouble);
                            doiTuongChonTracking.vido = viDoDouble;
                            if(kinhDoDouble == kinhDoDouble_last && viDoDouble == viDoDouble_last)
                            {
                                doiTuongChonTracking.kinhdo = kinhDoDouble + 0.000005;
                                doiTuongChonTracking.vido = viDoDouble + 0.0000005;
                            }    
                            else
                            {
                                kinhDoDouble_last = doiTuongChonTracking.kinhdo;
                                viDoDouble_last = doiTuongChonTracking.vido;
                            }    
                            doiTuongChonTrackings.Add(doiTuongChonTracking);

                        }
                    }

                    if (doiTuongChonTrackings.Count > 0)
                    {
                        //xắp xếp lại theo ngày giờ
                        doiTuongChonTrackings = doiTuongChonTrackings.OrderBy(o => (o.ngaygio)).ToList();
                        //string result_XaBon = JsonConvert.SerializeObject(doiTuongChonTrackings, Formatting.Indented);
                        //Clipboard.SetText(result_XaBon);

                        frmBaoCaoVuViecTracking2 frm = new frmBaoCaoVuViecTracking2();
                        frm.isCoBienSo = true;
                        frm.ListDoiTuongChonTrackings = doiTuongChonTrackings;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                        frm.ShowDialog();
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                    frm.ShowDialog();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        #region Copy Ảnh

        private void picBienSo_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap img = MainForm.configs.DownloadImage(fileAnhToanCanh, "", "");
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = img;
                frm.ShowDialog();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null && fileAnhToanCanhVeHinh!="")
                {
                    saveFileDialog1.FileName = fileAnhToanCanhVeHinh.Substring(fileAnhToanCanhVeHinh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = new Bitmap(picAnh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;                      
                            MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                if (picAnh.Image != null && fileAnhToanCanh != "")
                {
                    saveFileDialog1.FileName = fileAnhToanCanh.Substring(fileAnhToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = MainForm.configs.DownloadImage(fileAnhToanCanh,"","");
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            MainForm.configs.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    string vehicleImagePath = dataGridView.Rows[i].Cells["PathImageToanCanhColumn"].Value.ToString();
                    string fileAnhGoc = vehicleImagePath;
                    int indexBBAI = vehicleImagePath.IndexOf("BBAI");
                    if (indexBBAI > -1)
                    {
                        fileAnhGoc = fileAnhGoc.Substring(0, indexBBAI) + "BBAI.jpg";
                    }

                    string fileAnh = fileAnhGoc;
                    string tenFile = Path.GetFileName(fileAnh);
                    string output = "C:\\anhCopy\\BienSo\\" + tenFile;
                    //if (File.Exists(fileAnh) && !File.Exists(output))
                    //{
                    //    File.Copy(fileAnh, "C:\\anhCopy\\BienSo\\" + tenFile);
                    //}
                    Bitmap bmp = MainForm.configs.taiAnh(fileAnh, Configuration.ipMayXuLyBienSo);
                    if (bmp != null && !File.Exists(output))
                    {
                        MainForm.configs.SaveImage(bmp, output);
                    }
                }
                MessageBox.Show("daxong");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void CopyFileAnh(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // create video source
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(filePath, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }
        #endregion

        private class Tweet
        {
            public int Id { get; set; }
            public string User { get; set; }
            public DateTime PostDate { get; set; }
            public string Message { get; set; }
        }


        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        if (lastThayDoiBienSo.AddSeconds(20) > DateTime.Now)
                        {
                            btnFind_Click(null, null);
                        }
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmBCBienSo_FormClosing(object sender, FormClosingEventArgs e)
        {
            timkiemWorker.CancelAsync();
        }

        private void lblDieuKienTimKiem_DoubleClick(object sender, EventArgs e)
        {
            textBox1.Visible = !textBox1.Visible;
        }

        private void btnLui_Click(object sender, EventArgs e)
        {
            try
            {
                int currentIndex = dataGridView.CurrentRow.Index;
                string datetime_string = dataGridView.CurrentRow.Cells["DateColumn"].Value.ToString() + " " + dataGridView.CurrentRow.Cells["TimeColumn"].Value.ToString();

                for (int i = 0; i < 100; i++)
                {
                    int index = currentIndex - i - 1;
                    if (index >= 0)
                    {
                        string datetime_string_ = dataGridView.Rows[index].Cells["DateColumn"].Value.ToString() + " " + dataGridView.Rows[index].Cells["TimeColumn"].Value.ToString();

                        if (datetime_string != datetime_string_)
                        {
                            dataGridView.CurrentCell = dataGridView[0, index];
                            hienThongTin(dataGridView.Rows[index]);
                            break;
                        }
                    }
                    else
                        break;
                }
               
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnTien_Click(object sender, EventArgs e)
        {
            try
            {
                int currentIndex = dataGridView.CurrentRow.Index;
                string datetime_string = dataGridView.CurrentRow.Cells["DateColumn"].Value.ToString() + " " + dataGridView.CurrentRow.Cells["TimeColumn"].Value.ToString();
            
                for (int i = 0; i < 100; i++)
                {
                    int index = currentIndex + i + 1;
                    if (index >= 0)
                    {
                        string datetime_string_ = dataGridView.Rows[index].Cells["DateColumn"].Value.ToString() + " " + dataGridView.Rows[index].Cells["TimeColumn"].Value.ToString();
            
                        if (datetime_string != datetime_string_)
                        {
                            dataGridView.CurrentCell = dataGridView[0, index];
                            hienThongTin(dataGridView.Rows[index]);
                            break;
                        }
                    }
                    else
                        break;
                }

            }
            catch (Exception ex)
            {
            
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = System.Windows.Forms.Application.StartupPath + "/Excel/BaoCaoBS_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") + ".xlsx";
                frmQuestion frm = new frmQuestion();
                frm.Message = "Bạn muốn xuất dữ liệu PDF cho " + (hienThiDTGrids.Count - 1).ToString() + " bản ghi?";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    MainForm.configs.SetControlPropertyValue(picLoading, "Visible", true);
                    await ChayLoadTatCaThongTin();
                    MainForm.configs.SetControlPropertyValue(picLoading, "Visible", false);
                    frmCheckbox frm2 = new frmCheckbox();
                    if (frm2.ShowDialog() == DialogResult.OK) 
                    {
                        if (hienThiDTGrids.Count > 0)
                        {
                            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                            using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo("BaoCaoBienSo.xlsx")))
                            {
                                //create an instance of the the first sheet in the loaded file
                                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                                worksheet.Cells[1, 1].Value = "Báo cáo số liệu nhận dạng biển số từ " + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + " đến " + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                                int k = 4;
                                if (!frm2.BienSo) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.MauBien) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.LoaiXe) worksheet.DeleteColumn(k); else k++;  
                                if (!frm2.MauXe) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.ViTri) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.HoTen) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.VuViec) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.IPMay) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.PathBS) worksheet.DeleteColumn(k); else k++;
                                if (!frm2.PathTC) worksheet.DeleteColumn(k); else k++;
                                for (int i = 0; i < hienThiDTGrids.Count; i++)
                                {
                                    worksheet.Cells[3 + i, 1].Value = (i + 1).ToString();
                                    worksheet.Cells[3 + i, 2].Value = hienThiDTGrids[i].EventDateTime.ToString("dd/MM/yyyy");
                                    worksheet.Cells[3 + i, 3].Value = hienThiDTGrids[i].EventDateTime.ToString("HH:mm:ss");
                                    int j = 4;
                                    if (frm2.BienSo)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].PlateNumber;
                                        j++;
                                    }
                                    if (frm2.MauBien)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].MauBienString;
                                        j++;
                                    }
                                    if (frm2.LoaiXe)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].VehicleTypeByAI;
                                        j++;
                                    }
                                    if (frm2.MauXe)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].MauXe;
                                        j++;
                                    }
                                    if (frm2.ViTri)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].ViTri;
                                        j++;
                                    }
                                    if (frm2.HoTen)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].HoTenDoiTuong;
                                        j++;
                                    }
                                    if (frm2.VuViec)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].VuViec;
                                        j++;
                                    }
                                    if (frm2.IPMay)
                                    {
                                        worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].IPMay;
                                        j++;
                                    }
                                    if (frm2.PathBS)
                                    {
                                        Image _image = null;
                                        if (MainForm.configs.localReport)
                                        {
                                            _image = Image.FromFile(hienThiDTGrids[i].PathImageBienSo);
                                        }
                                        else
                                        {
                                            picTemp.Load(hienThiDTGrids[i].PathImageBienSo);
                                            _image = picTemp.Image;
                                            picTemp.Visible = false;
                                        }
                                        using (var image = _image)
                                        {
                                            // Calculate aspect ratio
                                            double aspectRatio = (double)image.Width / image.Height;

                                            // Add the image to the worksheet
                                            var picture = worksheet.Drawings.AddPicture($"Image_{i}_{j}", image);

                                            // Target cell
                                            var cell = worksheet.Cells[3 + i, j];

                                            // Desired column width in pixels
                                            const double targetColumnWidthInPixels = 150;

                                            // Calculate dimensions
                                            double targetRowHeightInPixels = targetColumnWidthInPixels / aspectRatio;
                                            double targetColumnWidth = targetColumnWidthInPixels / 7;
                                            double targetRowHeight = targetRowHeightInPixels / 1.3;

                                            // Adjust column width and row height
                                            worksheet.Column(cell.Start.Column).Width = targetColumnWidth;
                                            worksheet.Row(cell.Start.Row).Height = targetRowHeight;

                                            // Position and resize the picture to fit the cell
                                            picture.SetPosition(cell.Start.Row - 1, 0, cell.Start.Column - 1, 0);
                                            picture.SetSize((int)targetColumnWidthInPixels, (int)targetRowHeightInPixels);
                                        };
                                        j++;
                                    }
                                    if (frm2.PathTC)
                                    {
                                        Image _image = null;
                                        if (MainForm.configs.localReport)
                                        {
                                            _image = Image.FromFile(hienThiDTGrids[i].PathImagePhuongTien);
                                        }
                                        else
                                        {
                                            picTemp.Load(hienThiDTGrids[i].PathImagePhuongTien);
                                            _image = picTemp.Image;
                                            picTemp.Visible = false;
                                        }
                                        using (var image = _image)
                                        {
                                            // Calculate aspect ratio
                                            double aspectRatio = (double)image.Width / image.Height;

                                            // Add the image to the worksheet
                                            var picture = worksheet.Drawings.AddPicture($"Image_{i}_{j}", image);

                                            // Target cell
                                            var cell = worksheet.Cells[3 + i, j];

                                            // Desired column width in pixels
                                            const double targetColumnWidthInPixels = 150;

                                            // Calculate dimensions
                                            double targetRowHeightInPixels = targetColumnWidthInPixels / aspectRatio;
                                            double targetColumnWidth = targetColumnWidthInPixels / 7;
                                            double targetRowHeight = targetRowHeightInPixels / 1.3;

                                            // Adjust column width and row height
                                            worksheet.Column(cell.Start.Column).Width = targetColumnWidth;
                                            worksheet.Row(cell.Start.Row).Height = targetRowHeight;

                                            // Position and resize the picture to fit the cell
                                            picture.SetPosition(cell.Start.Row - 1, 0, cell.Start.Column - 1, 0);
                                            picture.SetSize((int)targetColumnWidthInPixels, (int)targetRowHeightInPixels);
                                        };
                                        //worksheet.Cells[3 + i, j].Value = hienThiDTGrids[i].PathImageToanCanhVeHinh;
                                        j++;
                                    }
                                    //worksheet.Cells[3 + i, 10].Value = hienThiDTGrids[i].BietDanhDoiTuong;

                                }
                                //worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                                //string anhSave = MainForm.configs.CreateImageFolderSaveAnh();

                                //string filePath = saveFileDialog2.FileName;
                                //string fileAnh = anhSave + "/TocDo_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";



                                //save the changes
                                excelPackage.SaveAs(filePath);
                                
                                saveFileDialog3.FileName = Path.GetFileNameWithoutExtension(filePath);
                                if (saveFileDialog3.ShowDialog() == DialogResult.OK)
                                {
                                    string pdfFilePath = saveFileDialog3.FileName;

                                    // Khởi tạo đối tượng Excel Application
                                    var excelApp = new Excel.Application();
                                    excelApp.Visible = false;  // Không hiển thị cửa sổ Excel

                                    try
                                    {
                                        // Mở tệp Excel
                                        Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
                                        Excel.Worksheet _worksheet = workbook.Sheets[1];
                                        _worksheet.PageSetup.Zoom = false;
                                        _worksheet.PageSetup.FitToPagesWide = 1;
                                        _worksheet.PageSetup.FitToPagesTall = false;
                                        // Chuyển đổi sang PDF
                                        workbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, pdfFilePath);
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Đã xảy ra lỗi: " + ex.Message);
                                    }
                                    finally
                                    {
                                        // Đóng Excel
                                        excelApp.Quit();
                                        Marshal.ReleaseComObject(excelApp);
                                        File.Delete(filePath);
                                    }
                                    if (pdfFilePath != "" && File.Exists(pdfFilePath))
                                    {
                                        Process process = new Process();
                                        ProcessStartInfo startInfo = new ProcessStartInfo();
                                        startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                                        startInfo.FileName = "cmd.exe";

                                        //startInfo.Arguments = "/c ffmpeg.exe -i " + input + " -t 12 -c:v libx264 -preset veryfast " + output;
                                        startInfo.Arguments = "/c " + pdfFilePath;
                                        //ffmpeg.exe -i 
                                        process.StartInfo = startInfo;
                                        process.Start();
                                    }
                                }
                            }
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void cbxCamera_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
}
