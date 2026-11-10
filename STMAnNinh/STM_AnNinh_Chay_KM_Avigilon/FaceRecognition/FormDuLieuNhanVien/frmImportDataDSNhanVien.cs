using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;//important
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using OfficeOpenXml;
using System.IO;
using SilverSea.Video.Tools;
using System.Drawing.Imaging;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace STM_AnNinh
{
    public partial class frmImportDataDSNhanVien : Form
    {
        private string fileName = "";

        public string ColumnHeaderNameString
        {
            get { return labelColumnHeader.Text; }
            set { labelColumnHeader.Text = value; }
        }

        private List<string> columnHeaderNames = new List<string>();
        public List<string> ColumnHeaderNames
        {
            set { columnHeaderNames = value; }
        }

        public frmImportDataDSNhanVien()
        {
            InitializeComponent();

            UISync.Init(this);
        }

        private void frmImportData_Load(object sender, EventArgs e)
        {
            ColumnHeaderNameString= "[1.Stt] " +
                                    "[2.Mã định danh]" +
                                    "[3.Họ tên] " +
                                    "[4.Năm sinh] " +
                                    "[5.Giới tính] " +
                                    "[6.Điện thoại] " +
                                    "[7.Địa chỉ] " +
                                    "[8.Mã số nhân viên] " +
                                    "[9.Chức vụ] " +
                                    "[10.Phòng ban] " +
                                    "[11.Đơn vị] " +
                                    "[12.Ghi chú] " +
                                    "[13.ADA Count] " +
                                    "[14.Biển số] " +
                                    "[15.Biệt danh] " +
                                    "[16.Vụ việc] " +
                                    "[17.Nhóm] " +
                                    "[18.Ngày phát lệnh truy tìm] " +
                                    "[19.Đơn vị truy tìm] " +
                                    "[20.Lý do truy tìm] " +
                                    "[21.Đơn vị cần cảnh báo] " +
                                    "[22.Thư mục lưu ảnh]" +
                                    "[23.Tên ảnh]";

            labelColumnHeader.Text = ColumnHeaderNameString.ToString();
            columnHeaderNames = new List<string>() {
                                    StaticPool.language != "en-US" ? "Stt" : "No",
                                    StaticPool.language != "en-US" ? "Mã định danh" : "Card ID",
                                    StaticPool.language != "en-US" ? "Họ tên" : "Full name",
                                    StaticPool.language != "en-US" ?"Năm sinh": "Year of birth",
                                    StaticPool.language != "en-US" ?"Giới tính": "Gender",
                                    StaticPool.language != "en-US" ?"Điện thoại": "Phone number",
                                    StaticPool.language != "en-US" ?"Địa chỉ": "Address",
                                    StaticPool.language != "en-US" ?"Mã số nhân viên": "Code",
                                    StaticPool.language != "en-US" ?"Chức vụ": "Position",
                                    StaticPool.language != "en-US" ?"Phòng ban": "Department",
                                    StaticPool.language != "en-US" ?"Đơn vị": "Branch",
                                    StaticPool.language != "en-US" ?"Ghi chú": "Description",
                                    StaticPool.language != "en-US" ?"ADA Count": "ADA Count",
                                    StaticPool.language != "en-US" ?"Biển số": "Plate number",
                                    StaticPool.language != "en-US" ?"Biệt danh": "Nickname",
                                    StaticPool.language != "en-US" ?"Vụ việc": "Incident",
                                    StaticPool.language != "en-US" ?"Nhóm": "Group",
                                    StaticPool.language != "en-US" ?"Ngày phát lệnh truy tìm": "Date of issue of arrest warrant",
                                    StaticPool.language != "en-US" ?"Đơn vị truy tìm": "The group issued a wanted notice",
                                    StaticPool.language != "en-US" ?"Lý do truy tìm": "Reason for wanted",
                                    StaticPool.language != "en-US" ?"Đơn vị cần cảnh báo": "Group needs warning",
                                    StaticPool.language != "en-US" ?"Thư mục lưu trữ ảnh": "Image Folder",
                                    StaticPool.language != "en-US" ?"Tên file ảnh" : "Face image path"
                                    };
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                fileName = openFileDialog.FileName;
                txtFileName.Text = fileName;
                if (fileName.Substring(fileName.LastIndexOf('.')).ToLower() == ".xls") //Những file excel 2013 hoặc cũ hơn
                {
                    FileInfo existingFile = new FileInfo(fileName);
                    fileName = ConvertXLS_XLSX(existingFile);
                    MessageBox.Show(StaticPool.language != "en-US" ? "File excel có định dạng [*.xls] cũ đã tự động chuyển sang định dạng [*.xlsx] mới" : "The old [*.xls] format excel file has automatically been converted to the new [*.xlsx] format");
                }
                List<string> sheets = getListSheet(fileName);
                cbxSheet.DataSource = sheets;
                btnOpenSheet_Click(null, null);
            }
        }

        /// <summary>
        /// Using Microsoft.Office.Interop to convert XLS to XLSX format, to work with EPPlus library
        /// </summary>
        /// <param name="filesFolder"></param>
        public string ConvertXLS_XLSX(FileInfo file)
        {
            var app = new Microsoft.Office.Interop.Excel.Application();
            var xlsFile = file.FullName;
            var wb = app.Workbooks.Open(xlsFile);
            var xlsxFile = xlsFile + "x";
            wb.SaveAs(Filename: xlsxFile, FileFormat: Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook);
            wb.Close();
            app.Quit();
            return xlsxFile;
        }

        private List<string> getListSheet(string urlFile)
        {
            try
            {
                List<string> sheets = new List<string>();
                //provide file path
                FileInfo existingFile = new FileInfo(urlFile);
                //use EPPlus
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    //get the first worksheet in the workbook
                    foreach (ExcelWorksheet sheetnames in package.Workbook.Worksheets)
                    {
                        sheets.Add(sheetnames.ToString());
                    }
                }
                return sheets;
            }
            catch (Exception ex)
            {             
                MessageBox.Show(ex.ToString());
                return null;
            }
        }

        private void btnOpenSheet_Click(object sender, EventArgs e)
        {
            try
            {
                //provide file path
                FileInfo existingFile = new FileInfo(fileName);
                //use EPPlus
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                using (ExcelPackage package = new ExcelPackage(existingFile))
                {
                    //get the first worksheet in the workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[cbxSheet.Text];
                    int colCount = worksheet.Dimension.End.Column;  //get Column Count
                    int rowCount = worksheet.Dimension.End.Row;     //get row count

                    dataGridView1.Columns.Clear();

                    // Get the title values.
                    for (int col = 1; col <= colCount; col++)
                    {
                        string headerName = "Column " + col;
                        if (col - 1 < columnHeaderNames.Count)
                            headerName = columnHeaderNames[col - 1];
                        dataGridView1.Columns.Add("col_" + col, headerName);
                    }

                    for (int row = 1; row <= rowCount; row++)
                    {
                        object[] row_values = new object[colCount];
                        for (int col = 1; col <= colCount; col++)
                        {
                            //Print data, based on row and columns position
                            if (worksheet.Cells[row, col].Value == null) worksheet.Cells[row, col].Value = "";
                            row_values[col - 1] = worksheet.Cells[row, col].Value;
                        }

                        dataGridView1.Rows.Add(row_values);
                    }     
                }
            }
            catch (Exception ex)
            {       
                MessageBox.Show(ex.ToString());
            }

            btnStart.Enabled = dataGridView1.RowCount > 0;
        }

        private void cbxSheet_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOpenSheet.Enabled = cbxSheet.Text != "";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Columns.Count < 8)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "File excels phải có ít nhất " : "Excel files must have at least " + columnHeaderNames.Count + StaticPool.language != "en-US" ? " cột: " : " columns" + ColumnHeaderNameString, StaticPool.Information);
                return;
            }
            totalRows = dataGridView1.RowCount;
            if (totalRows > 0)
            {
                if (!backgroundWorker1.IsBusy)
                    backgroundWorker1.RunWorkerAsync();
            }
        }

        private void frmImportTicket_FormClosing(object sender, FormClosingEventArgs e)
        {
            backgroundWorker1.CancelAsync();
        }

        private int rowCompleteCount = 0;
        private int totalRows = 0;
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!backgroundWorker1.CancellationPending)
            {
                try
                {
                    progressBar1.SafeInvoke(d => d.Maximum = totalRows);
                    progressBar1.SafeInvoke(d => d.Value = 0);
                    labelImportStatus.SafeInvoke(d => d.Text = "Start...");
                    rowCompleteCount = 0;

                    for (int i = 0; i < totalRows; i++)
                    {
                        string status = "Processing Now: " + i;
                        try
                        {
                            DataGridViewRow row = dataGridView1.Rows[i];
                            if (!Convert.IsDBNull(row.Cells[1].FormattedValue))
                            {
                                // chỉ xử lý những dòng có cột đầu tiên là Số thứ tự
                                int index = -1;
                                if (!string.IsNullOrEmpty(row.Cells[0].Value.ToString().Trim()) &&
                                    int.TryParse(row.Cells[0].Value.ToString().Trim(), out index))
                                {
                                    //"Stt",                                 
                                    //"Họ tên",
                                    //"Năm sinh",
                                    //"Giới tính",
                                    //"Điện thoại",
                                    //"Địa chỉ",
                                    //"Mã số nhân viên",
                                    //"Chức vụ",
                                    //"Phòng ban",                                 
                                    //"Ghi chú",                                
                                    //"Biệt danh",
                                    //"Vụ việc",
                                    //"Nhóm",                                    
                                    //"Tên file ảnh"
                                    //"Tên file ảnh phụ"

                                    string stt = row.Cells[0].Value.ToString().Trim().Normalize();
                                    string maDinhDanh = "";
                                    string hoTenNhanVien = row.Cells[1].Value.ToString().Trim().Normalize();
                                    string namSinh = row.Cells[2].Value.ToString().Trim().Normalize();

                                    int gioiTinh = 0;
                                    if (!string.IsNullOrEmpty(row.Cells[3].Value.ToString()))
                                    {
                                        if (row.Cells[3].Value.ToString() == "Nam")
                                        {
                                            gioiTinh = 1;
                                        }
                                        else if (row.Cells[3].Value.ToString() == "Nữ")
                                        {
                                            gioiTinh = 2;
                                        }
                                        else if (row.Cells[3].Value.ToString() == "Chưa xác định")
                                        {
                                            gioiTinh = 0;
                                        }
                                        else
                                        {
                                            gioiTinh = 0;
                                            //gioiTinh = Convert.ToInt16(row.Cells[4].Value.ToString().Trim().Normalize());
                                        }

                                    }

                                    string dienThoai = row.Cells[4].Value.ToString().Trim().Normalize();
                                    string diaChi = row.Cells[5].Value.ToString().Trim().Normalize();
                                    string maSoNhanVien = row.Cells[6].Value.ToString().Trim().Normalize();
                                    string chucVu = row.Cells[7].Value.ToString().Trim().Normalize();
                                    string phongBan = row.Cells[8].Value.ToString().Trim().Normalize();
                                    string donVi = "";
                                    string ghiChu = row.Cells[9].Value.ToString().Trim().Normalize();
                                    string adaAccount = "";
                                    string bienSo = "";
                                    string bietDanh = row.Cells[10].Value.ToString().Trim().Normalize();
                                    string vuViec = row.Cells[11].Value.ToString().Trim().Normalize();
                                    string nhom = row.Cells[12].Value.ToString().Trim().Normalize();

                                    DateTime ngayPhatLenhTruyTim = new DateTime(1970,1,1);
                                    //if (!string.IsNullOrEmpty(row.Cells[17].Value.ToString()))
                                    //{
                                    //    if (row.Cells[17].Value.ToString().Trim().Normalize().Length == "dd/MM/yyyy HH:mm:ss".Length)
                                    //    {
                                    //        ngayPhatLenhTruyTim = DateTime.ParseExact(row.Cells[17].Value.ToString().Trim().Normalize(), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                                    //    }
                                    //    if (row.Cells[17].Value.ToString().Trim().Normalize().Length == "dd/MM/yyyy".Length)
                                    //    {
                                    //        ngayPhatLenhTruyTim = DateTime.ParseExact(row.Cells[17].Value.ToString().Trim().Normalize(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                    //    }
                                    //}


                                    string donViTruyTim = "";
                                    string lyDoTruyTim = "";
                                    string donViCanCanhBao = "";
                                    string tenThuMucAnh = "";
                                    string tenFileAnh = row.Cells[13].Value.ToString().Trim().Normalize();
                                    string tenFileAnh_phu = row.Cells[14].Value.ToString().Trim().Normalize();


                                    if (hoTenNhanVien == "")
                                    {
                                        UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Blue);
                                        //thông tin chưa đủ
                                    }
                                    else
                                    {
                                        //"Stt",
                                        //"Mã định danh",
                                        //"Họ tên",
                                        //"Năm sinh",
                                        //"Giới tính",
                                        //"Điện thoại",
                                        //"Địa chỉ",
                                        //"Mã số nhân viên",
                                        //"Chức vụ",
                                        //"Phòng ban",
                                        //"Đơn vị",
                                        //"Ghi chú",
                                        //"ADA Count",
                                        //"Biển số",
                                        //"Biệt danh",
                                        //"Vụ việc",
                                        //"Nhóm",
                                        //"Ngày phát lệnh truy tìm",
                                        //"Đơn vị truy tìm",
                                        //"Lý do truy tìm",
                                        //"Đơn vị cần cảnh báo",
                                        //"Thư mục lưu trữ ảnh"

                                        NhanVien nhanVien = new NhanVien();
                                        nhanVien.MaDinhDanh = maDinhDanh;
                                        nhanVien.HoTen = hoTenNhanVien;
                                        nhanVien.NamSinh = namSinh;
                                        nhanVien.GioiTinh = gioiTinh;
                                        nhanVien.DiaChi = diaChi;
                                        nhanVien.DienThoai = dienThoai;
                                        nhanVien.MaSoNhanVien = maSoNhanVien;
                                        nhanVien.ChucVu = chucVu;
                                        nhanVien.PhongBan = phongBan;
                                        nhanVien.DonVi = donVi;
                                        nhanVien.GhiChu = ghiChu;
                                        nhanVien.DienThoai = dienThoai;
                                        nhanVien.ADAcount = adaAccount;
                                        nhanVien.BienSo = bienSo;
                                        nhanVien.BietDanh = bietDanh;
                                        nhanVien.VuViec = vuViec;
                                        nhanVien.Nhom = nhom;
                                        nhanVien.VuViec = vuViec;
                                        nhanVien.NgayPhatLenhTruyTim = ngayPhatLenhTruyTim;
                                        nhanVien.DonViTruyTim = donViTruyTim;
                                        nhanVien.LyDoTruyTim = lyDoTruyTim;
                                        nhanVien.DonViCanCanhBao = donViCanCanhBao;
                                        
                                        Bitmap AnhThe = null;
                                        Bitmap AnhThe_phu = null;
                                        string pathAnhThe1 = "";
                                        string pathAnhThe1_phu = "";

                                        if (!string.IsNullOrEmpty(tenFileAnh))
                                        {
                                            pathAnhThe1 = txtFileName.Text.Substring(0, txtFileName.Text.LastIndexOf("\\") + 1)
                                                                + tenThuMucAnh + "\\" + tenFileAnh + ".jpg";
                                            pathAnhThe1_phu = txtFileName.Text.Substring(0, txtFileName.Text.LastIndexOf("\\") + 1)
                                                                + tenThuMucAnh + "\\" + tenFileAnh_phu + ".jpg";
                                        }
                                        //else if (!string.IsNullOrEmpty(maSoNhanVien))
                                        //{
                                        //    pathAnhThe1 = txtFileName.Text.Substring(0, txtFileName.Text.LastIndexOf("\\") + 1)
                                        //                        + tenThuMucAnh + "\\" + maSoNhanVien + ".jpg";
                                        //    pathAnhThe1_phu = txtFileName.Text.Substring(0, txtFileName.Text.LastIndexOf("\\") + 1)
                                        //                        + tenThuMucAnh + "\\" + maSoNhanVien + ".jpg";
                                        //}
                                            
                                        //MessageBox.Show(pathAnhThe1);
                                        string pathAnhThe2 = pathAnhThe1.Replace(".jpg", ".png");
                                        string pathAnhThe2_phu = pathAnhThe1_phu.Replace(".jpg", ".png");
                                        string pathAnhThe3 = pathAnhThe2.Replace(".png", ".bmp");
                                        string pathAnhThe3_phu = pathAnhThe2_phu.Replace(".png", ".bmp");

                                        //MessageBox.Show(pathAnhThe1);
                                        if (System.IO.File.Exists(pathAnhThe1))
                                            AnhThe = (Bitmap)Image.FromFile(pathAnhThe1);
                                        else if (System.IO.File.Exists(pathAnhThe2))
                                            AnhThe = (Bitmap)Image.FromFile(pathAnhThe2);
                                        else if (System.IO.File.Exists(pathAnhThe3))
                                            AnhThe = (Bitmap)Image.FromFile(pathAnhThe3);
                                        if (AnhThe == null)
                                            AnhThe = Properties.Resources.oemlogo;

                                        if (System.IO.File.Exists(pathAnhThe1_phu))
                                            AnhThe_phu = (Bitmap)Image.FromFile(pathAnhThe1_phu);
                                        else if (System.IO.File.Exists(pathAnhThe2_phu))
                                            AnhThe_phu = (Bitmap)Image.FromFile(pathAnhThe2_phu);
                                        else if (System.IO.File.Exists(pathAnhThe3_phu))
                                            AnhThe_phu = (Bitmap)Image.FromFile(pathAnhThe3_phu);
                                        if (AnhThe_phu == null)
                                            AnhThe_phu = Properties.Resources.oemlogo;

                                        #region lưu đường dẫn và file ảnh về máy chủ
                                        string pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\DKHL_" + stt.ToString() + "_" + MainForm.configs.ServerTimeNow.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                                        string pathFileAnh_phu = MainForm.configs.CreateImageFolder_DKXeThang() + "\\DKHL_" + stt.ToString() + "_" + MainForm.configs.ServerTimeNow.ToString("HH_mm_ss_tttt") + "_phu_KhuonMat.jpg";

                                        string fileAnhMoi = "";

                                        JsonAnhKhuonMat jsonAnhThe = new JsonAnhKhuonMat();
                                        //luu anh Khuon mat
                                        if (AnhThe != null)
                                        {
                                            AnhThe.Save(pathFileAnh, ImageFormat.Jpeg);
                                            AnhThe.Save(pathFileAnh + "0.jpg", ImageFormat.Jpeg);

                                            //trich xuat dac trung
                                            TrichXuatDacTrung(pathFileAnh, ref fileAnhMoi);

                                            nhanVien.FileAnhKhuonMatChinh = fileAnhMoi;
                                        }
                                        jsonAnhThe.fileAnh = fileAnhMoi;
                                        jsonAnhThe.anhChinh = true;

                                        nhanVien.ThongTinKhuonMat.Add(jsonAnhThe);

                                        ////////////////////////////////
                                        //thêm ảnh phụ
                                        if (AnhThe_phu != null && AnhThe_phu != Properties.Resources.oemlogo)
                                        {
                                            string fileAnhMoi_phu = "";
                                            JsonAnhKhuonMat jsonAnhThe_phu = new JsonAnhKhuonMat();
                                            //luu anh Khuon mat
                                            if (AnhThe_phu != null)
                                            {
                                                AnhThe_phu.Save(pathFileAnh_phu, ImageFormat.Jpeg);
                                                AnhThe_phu.Save(pathFileAnh_phu + "0.jpg", ImageFormat.Jpeg);
                                                                                                
                                                //trich xuat dac trung
                                                TrichXuatDacTrung(pathFileAnh_phu, ref fileAnhMoi_phu);

                                                //nhanVien.FileAnhKhuonMatChinh = fileAnhMoi;
                                            }
                                            jsonAnhThe_phu.fileAnh = fileAnhMoi_phu;
                                            jsonAnhThe_phu.anhChinh = false;

                                            nhanVien.ThongTinKhuonMat.Add(jsonAnhThe_phu);
                                        }
                                        ////////////////////////////////

                                        #endregion
                                        //nhanVien.GioiHanDiemDoiChieu = 40;

                                        if (fileAnhMoi != "")
                                        {
                                            rowCompleteCount++;

                                            //MainForm.configs.AddTheThangSinhVien(theThangSinhVien);
                                            MainForm.configs.AddNhanVien(nhanVien);
                                            System.Threading.Thread.Sleep(1);
                                            UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Green);
                                        }
                                        else
                                        {
                                            UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Yellow);
                                        }
                                    }

                                }
                            }
                            //else
                            //{
                            //    backgroundWorker1.ReportProgress(i, "Cells [" + i + "] is NULL");
                            //}
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Processing Row " + i + " Error: " + ex.ToString());
                            labelImportStatus.SafeInvoke(d => d.Text = ex.Message);
                        }

                        backgroundWorker1.ReportProgress(i + 1, status);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Do Work: " + ex.ToString());
                    labelImportStatus.SafeInvoke(d => d.Text = ex.Message);
                   // MainForm.configs.LogError("Import Data: " + ex.ToString());
                }
                finally
                {
                    GC.Collect();
                }
            }
        }

        private void TrichXuatDacTrung(string fileAnh, ref string fileAnhMoi)
        {
            try
            {
                fileAnhMoi = "";
                #region su dung Post
                string diaChi = "http://" + MainForm.configs.apiFaceIP + ":" + MainForm.configs.apiFacePort.ToString();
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

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            try
            {
                labelCurentRow.SafeInvoke(d => d.Text = StaticPool.language != "en-US" ? "Dòng " : "Line " + e.ProgressPercentage + "/" + totalRows);
                progressBar1.SafeInvoke(d => d.Value = e.ProgressPercentage);
                labelImportStatus.SafeInvoke(d => d.Text = (string)e.UserState);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Progress changed: " + ex.ToString());
                labelImportStatus.SafeInvoke(d => d.Text = ex.Message);
            }
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //MainForm.configs.LoadSite();
            MainForm.configs.LoadNhanviens();

            labelImportStatus.SafeInvoke(d => d.Text = StaticPool.language != "en-US" ? "ĐÃ NHẬP XONG " + rowCompleteCount + " ĐỐI TƯỢNG" : rowCompleteCount + " SUBJECTS HAVE IMPORTED");
            MessageBox.Show(StaticPool.language != "en-US" ? "ĐÃ NHẬP XONG " + rowCompleteCount + " ĐỐI TƯỢNG" : rowCompleteCount + " SUBJECTS HAVE IMPORTED", StaticPool.Information);
            rowCompleteCount = 0;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string tmpFolder = Application.StartupPath + "\\tmp";
            if (System.IO.Directory.Exists(tmpFolder))
                System.Diagnostics.Process.Start(tmpFolder);
        }

        #region ui sync
        private class UISync
        {
            private static ISynchronizeInvoke Sync;

            public static void Init(ISynchronizeInvoke sync)
            {
                Sync = sync;
            }

            public static void Execute(Action action)
            {
                Sync.BeginInvoke(action, null);
            }
        }
        #endregion 

    }
}
