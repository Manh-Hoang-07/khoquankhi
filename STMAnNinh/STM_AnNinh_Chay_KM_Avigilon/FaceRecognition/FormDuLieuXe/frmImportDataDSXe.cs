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
    public partial class frmImportDataDSXe : Form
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

        public frmImportDataDSXe()
        {
            InitializeComponent();


            UISync.Init(this);
        }

        private void frmImportDataBlackList_Load(object sender, EventArgs e)
        {
            ColumnHeaderNameString = "[1.Stt] " +
                                     "[2.ID] " +
                                     "[3.Biển số] " +
                                     "[4.Loại xe] " +
                                     "[5.Màu xe] " +
                                     "[6.Nhãn hiệu xe] " +
                                     "[7.Mã hiệu xe] " +
                                     "[8.Nhóm xe] " +
                                     "[9.Thông tin chi tiết xe] " +
                                     "[10.Định danh chủ xe] " +
                                     "[11.Họ tên chủ xe] " +
                                     "[12.Ngày sinh] " +
                                     "[13.Giới tính] " +
                                     "[14.Số điện thoại] " +
                                     "[15.Địa chỉ] " +
                                     "[16.Nhóm chủ xe] " +
                                     "[17.Công ty] " +
                                     "[18.Phòng ban /bộ phận] " +
                                     "[19.Thông tin chi tiết chủ xe] " +
                                     "[20.Nhóm] " +
                                     "[21.Ngày phát lệnh truy tìm] " +
                                     "[22.Đơn vị truy tìm] " +
                                     "[23.Lý do truy tìm] " +
                                     "[24.Đơn vị cần cảnh báo] " +
                                     "[25.BackList] " +
                                     "[26.Tến nhóm BlackList] " +
                                     "[27.WhiteList] " +
                                     "[28.Tến nhóm WhiteList] " +
                                     "[29.Trạng thái] " +
                                     "[30.Ghi chú] ";
            
            labelColumnHeader.Text = ColumnHeaderNameString;

            columnHeaderNames = new List<string>() { 
                                        "Stt", 
                                        "ID", 
                                        "Biển số", 
                                        "Loại xe",
                                        "Màu xe", 
                                        "Nhãn hiệu xe", 
                                        "Mã hiệu xe", 
                                        "Nhóm xe", 
                                        "Thông tin chi tiết xe",
                                        "Định danh chủ xe", 
                                        "Họ tên chủ xe", 
                                        "Ngày sinh", 
                                        "Giới tính", 
                                        "Số điện thoại", 
                                        "Địa chỉ]", 
                                        "Nhóm chủ xe", 
                                        "Công ty",
                                        "Phòng ban /bộ phận",
                                        "Thông tin chi tiết chủ xe",
                                        "Nhom",
                                        "Ngày phát lệnh truy tìm", 
                                        "Đơn vị truy tìm", 
                                        "Lý do truy tìm",
                                        "Đơn vị cần cảnh báo",
                                        "BackList ",
                                        "Tến nhóm BlackList",
                                        "WhiteList",
                                        "Tến nhóm WhiteList",
                                        "Trạng thái", 
                                        "Ghi chú"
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
                    MessageBox.Show("File excel có định dạng [*.xls] cũ đã tự động chuyển sang định dạng [*.xlsx] mới");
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
            if (dataGridView1.Columns.Count < 3)
            {
                MessageBox.Show("File excels phải có ít nhất "+ columnHeaderNames.Count + " cột: " + ColumnHeaderNameString, "Thông báo");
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
                    labelImportStatus.SafeInvoke(d => d.Text = "Bắt đầu nhập dữ liệu");
                    rowCompleteCount = 0;

                    for (int i = 0; i < totalRows; i++)
                    {
                        string statusImport = "Processing Now: " + i;
                        try
                        {
                            DataGridViewRow row = dataGridView1.Rows[i];
                            if (!Convert.IsDBNull(row.Cells[1].FormattedValue))
                            {
                                // chỉ xử lý những dòng có cột đầu tiên là Số thứ tự
                                int index = -1;
                                if (!string.IsNullOrEmpty(row.Cells[0].Value.ToString().Trim()) && int.TryParse(row.Cells[0].Value.ToString().Trim(), out index))
                                {
                                    string stt = row.Cells[0].Value.ToString().Trim().Normalize();
                                    string bienso = row.Cells[1].Value.ToString().Trim().Normalize();
                                    string hoten = row.Cells[2].Value.ToString().Trim().Normalize();

                                    string loaixe = row.Cells[3].Value.ToString().Trim().Normalize();
                                    string mauxe = row.Cells[4].Value.ToString().Trim().Normalize();
                                    string nhanhieu = row.Cells[5].Value.ToString().Trim().Normalize();
                                    string mahieu = row.Cells[6].Value.ToString().Trim().Normalize();
                                    string nhom = row.Cells[7].Value.ToString().Trim().Normalize();
                                    string ghichu = row.Cells[8].Value.ToString().Trim().Normalize();
                                    

                                    DateTime ownerBirthday = new DateTime(1970, 1, 1); 
                                    //if (!string.IsNullOrEmpty(row.Cells[11].Value.ToString()))
                                    //{
                                    //    if (row.Cells[11].Value.ToString().Trim().Normalize().Length == "dd/MM/yyyy HH:mm:ss".Length)
                                    //    {
                                    //        ownerBirthday = DateTime.ParseExact(row.Cells[11].Value.ToString().Trim().Normalize(), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                                    //    }
                                    //    if (row.Cells[11].Value.ToString().Trim().Normalize().Length == "dd/MM/yyyy".Length)
                                    //    {
                                    //        ownerBirthday = DateTime.ParseExact(row.Cells[11].Value.ToString().Trim().Normalize(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                    //    }

                                    //}

                                    int ownerSex = 0;
                                    //if (!string.IsNullOrEmpty(row.Cells[12].Value.ToString()))
                                    //{
                                    //    if (row.Cells[12].Value.ToString() == "Nam")
                                    //    {
                                    //        ownerSex = 1;
                                    //    }
                                    //    else if (row.Cells[12].Value.ToString() == "Nữ")
                                    //    {
                                    //        ownerSex = 2;
                                    //    }
                                    //    else if (row.Cells[12].Value.ToString() == "Chưa xác định")
                                    //    {
                                    //        ownerSex = 0;
                                    //    }
                                    //    else
                                    //    { 
                                    //        ownerSex = Convert.ToInt16(row.Cells[12].Value.ToString().Trim().Normalize()); 
                                    //    }

                                    //}

                                    string ownerPhone = "";
                                    string ownerAddress = "";
                                    string ownerGroup = "";
                                    string ownerCompany = "";
                                    string ownerDepartment = "";
                                    string ownerDetailInfo = "";
                                    //string nhom = "";

                                    DateTime ngayPhatLenhTruyTim = new DateTime(1970, 1, 1);
                                    //if (!string.IsNullOrEmpty(row.Cells[20].Value.ToString()))
                                    //{
                                    //    ngayPhatLenhTruyTim = DateTime.ParseExact(row.Cells[20].Value.ToString().Trim().Normalize(), "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                                    //}
                          
                                    string donViTruyTim = "";
                                    string lyDoTruyTim = "";
                                    string donViCanCanhBao = "";



                                    int blackList = -1;
                                    //if (!string.IsNullOrEmpty(row.Cells[24].Value.ToString()))
                                    //{
                                    //    blackList = Convert.ToInt16(row.Cells[24].Value.ToString().Trim().Normalize());
                                    //}
                                    string blackListGroupName = "";

                                    int whiteList = -1;
                                    //if (!string.IsNullOrEmpty(row.Cells[26].Value.ToString()))
                                    //{
                                    //    whiteList = Convert.ToInt16(row.Cells[26].Value.ToString().Trim().Normalize());
                                    //}
                                    string whiteListGroupName = "";


                                    int status = 0;
                                    //if (!string.IsNullOrEmpty(row.Cells[28].Value.ToString()))
                                    //{
                                    //    status = Convert.ToInt16(row.Cells[28].Value.ToString().Trim().Normalize());
                                    //}
                                    string description = "";


                                    if (bienso == "" || bienso == null)
                                    {
                                        //UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Blue);
                                        UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Yellow);
                                    }
                                    else
                                    {
                                        Vehicle checkXeDaTonTai = new Vehicle();
                                        checkXeDaTonTai = MainForm.configs.vehicles.GetVehicleByPlateNumber(bienso);

                                        if (checkXeDaTonTai != null)
                                        {
                                            // Nếu tồn tại xe thì cập nhật
                                            rowCompleteCount++;

                                            MainForm.configs.EditVehicle(checkXeDaTonTai, 
                                                                            bienso,
                                                                            loaixe, 
                                                                            mauxe, 
                                                                            nhanhieu, 
                                                                            mahieu, 
                                                                            nhom, 
                                                                            ghichu,
                                                                            "", 
                                                                            hoten,
                                                                            ownerBirthday,
                                                                            ownerSex,
                                                                            ownerPhone, 
                                                                            ownerAddress, 
                                                                            ownerGroup, 
                                                                            ownerCompany, 
                                                                            ownerDepartment, 
                                                                            ownerDetailInfo,
                                                                            "",
                                                                            ngayPhatLenhTruyTim, 
                                                                            donViTruyTim, 
                                                                            lyDoTruyTim,
                                                                            donViCanCanhBao,
                                                                            blackList, 
                                                                            blackListGroupName, 
                                                                            whiteList, 
                                                                            whiteListGroupName, 
                                                                            status, 
                                                                            description );

                                            System.Threading.Thread.Sleep(1);
                                            UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.SkyBlue);

                                        }
                                        else
                                        {
                                            // Nếu không tồn tại xe thì thêm mới
                                            rowCompleteCount++;

                                            Vehicle xeBienSoDen = new Vehicle();
                                            xeBienSoDen.PlateNumber = bienso;

                                            xeBienSoDen.VehicleType = loaixe;
                                            xeBienSoDen.VehicleColor = mauxe;
                                            xeBienSoDen.VehicleBrand = nhanhieu;
                                            xeBienSoDen.VehicleModel = mahieu;
                                            xeBienSoDen.VehicleGroup = nhom;
                                            xeBienSoDen.VehicleDetailInfo = ghichu;

                                            xeBienSoDen.OwnerCode = "";
                                            xeBienSoDen.OwnerName = hoten;
                                            xeBienSoDen.OwnerBirthday = ownerBirthday;
                                            xeBienSoDen.OwnerSex = ownerSex;
                                            xeBienSoDen.OwnerPhone = ownerPhone;
                                            xeBienSoDen.OwnerAddress = ownerAddress;
                                            xeBienSoDen.OwnerGroup = ownerGroup;
                                            xeBienSoDen.OwnerCompany = ownerCompany;
                                            xeBienSoDen.OwnerDepartment = ownerDepartment;
                                            xeBienSoDen.OwnerDetailInfo = ownerDetailInfo;

                                            xeBienSoDen.Nhom = nhom;
                                            xeBienSoDen.DatePhatLenhTruyTim = ngayPhatLenhTruyTim;
                                            xeBienSoDen.DonViTruyTim = donViTruyTim;
                                            xeBienSoDen.LyDoTruyTim = lyDoTruyTim;
                                            xeBienSoDen.DonViCanCanhBao = donViCanCanhBao;

                                            xeBienSoDen.BlackList = blackList;
                                            xeBienSoDen.BlackListGroupName = blackListGroupName;
                                            xeBienSoDen.WhiteList = whiteList;
                                            xeBienSoDen.WhiteListGroupName = whiteListGroupName;

                                            xeBienSoDen.Status = status;
                                            xeBienSoDen.Description = description;

                                            MainForm.configs.AddVehicle(xeBienSoDen);

                                            System.Threading.Thread.Sleep(1);
                                            UISync.Execute(() => row.DefaultCellStyle.BackColor = Color.Green);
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

                        backgroundWorker1.ReportProgress(i + 1, statusImport);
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
                labelCurentRow.SafeInvoke(d => d.Text = "Dòng " + e.ProgressPercentage + "/" + totalRows);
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

            labelImportStatus.SafeInvoke(d => d.Text = "ĐÃ NHẬP XONG " + rowCompleteCount + " ĐỐI TƯỢNG");
            MessageBox.Show("ĐÃ NHẬP XONG " + rowCompleteCount + " ĐỐI TƯỢNG", "THÔNG BÁO");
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
