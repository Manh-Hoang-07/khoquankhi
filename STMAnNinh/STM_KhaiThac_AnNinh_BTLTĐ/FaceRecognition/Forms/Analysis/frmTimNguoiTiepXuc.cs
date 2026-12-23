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
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using SilverSea.Untilities;
using Newtonsoft.Json;
using System.Drawing.Imaging;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models.AI;
using Win32 = STM_KhaiThac_AnNinh.Core.Common.Win32;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    public partial class frmTimNguoiTiepXuc : Form
    {
        // camera khai báo trong tbl_cameras, nạp khi mở form
        private List<CameraItem> cameraItems = new List<CameraItem>();
        private CameraItem TimCamera(int no)
        {
            return cameraItems.Find(c => c.No == no) ?? new CameraItem { No = no, Name = "Camera " + no, Source = "" };
        }

        public frmTimNguoiTiepXuc()
        {
            InitializeComponent();
            dataGridView1.EnableDoubleBuffer();   // cuộn bảng cho mượt
            Lang.Apply(this);

        }

        int pageRows = 54;
        int pagesCount = 1;
        int currentPage = 1;

        //phuong trinh duong thang ap dung cho thanh truong phan tram chinh xac
        //y = ax+b
        //thanh truot 1-99 tuong ung nguong 45-90
        double a = (double)(AppState.configs.nguongScoreCaoNhat*100 - AppState.configs.nguongScoreThapNhat*100) / (99 - 1);
        double b = 0;
        private void frmEventList_Load(object sender, EventArgs e)
        {            
            b = AppState.configs.nguongScoreThapNhat * 100 - 1 * a;

            pageRows = AppState.configs.soKhuonMatPhanTrang;
            FullScreen();


            AppState.configs.id_FaceInfo_DK_BaoCao = -1;

            cameraItems = MonitorPointService.LoadCameraItems();
            foreach (CameraItem cam in cameraItems)
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            trackBar1_MouseUp(null, null);
        }



        // Full screen
        private void FullScreen()
        {
            flpDoiChieu.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);

            
        }

        Queue kqSoSanhs = new Queue();
        List<ThongTinResponse2> listKQSoSanhs = new List<ThongTinResponse2>();
        List<ObjectNguoiTiepXuc> listKQNguoiTiepXucs = new List<ObjectNguoiTiepXuc>();
        List<ObjectNguoiTiepXuc> listKQNguoiTiepXucsGomNhom = new List<ObjectNguoiTiepXuc>();
        List<string> listFileAnhGomNhoms = new List<string>();

        Int64 soKhuonMatDoiChieu = 0;
        private void timkiemTuSQL(int indexThread, DateTime dateFrom, DateTime dateTo)
        {
           
        }


        delegate void AddToDataGridViewCallback(KetQuaSoSanh ketQuaSoSanh);
        private void AddToDataGridView(KetQuaSoSanh ketQuaSoSanh)
        {
            try
            {
                if (this.dataGridView1.InvokeRequired)
                {
                    AddToDataGridViewCallback d = new AddToDataGridViewCallback(AddToDataGridView);
                    this.Invoke(d, new object[] { ketQuaSoSanh });
                }
                else
                {
                    if (loaiBaoCao == 0)
                        dataGridView1.Rows.Add(dataGridView1.RowCount + 1, false, ketQuaSoSanh.eventDateTime.ToString("dd/MM/yyyy HH:mm:ss"), ketQuaSoSanh.score, ketQuaSoSanh.idEvent, TimCamera(ketQuaSoSanh.indexCamera).Name, TimCamera(ketQuaSoSanh.indexCamera).Source);
                    else if (loaiBaoCao == 1)
                    {
                        dataGridView1.Rows.Add(
                        dataGridView1.RowCount + 1,
                        ketQuaSoSanh.eventDateTime.ToString("dd/MM/yyyy HH:mm:ss"),
                        ketQuaSoSanh.scoreString,
                        ketQuaSoSanh.idEvent,
                        ketQuaSoSanh.tenCamera,
                        ketQuaSoSanh.ipCam);

                    }
                    ////dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.RowCount - 1];
                    ////faceInfoPanel.Width = AppState.configs.faceInfoPanelWidth;
                    ////faceInfoPanel.Height = AppState.configs.faceInfoPanelHeight;
                    ////faceInfoPanel.FaceImage = ImageHelper.LoadNoLock(ketQuaSoSanh.imageFile + ".Face00.jpg");                 
                    ////faceInfoPanel.FaceImageFile = ketQuaSoSanh.imageFile;
                    ////faceInfoPanel.FaceImage = ketQuaSoSanh.faceImage;

                    ////faceInfoPanel.FaceID = ketQuaSoSanh.eventDateTime.ToString("dd/MM/yyyy");
                    ////faceInfoPanel.setColor(Color.Gray);
                    ////flpDoiChieu.Controls.Add(faceInfoPanel);
                }
            }
            catch (Exception ex)
            {
            }
        }
        bool isHienMoi = false;
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (isHienThiKetQuaTiepXucGan && listKQNguoiTiepXucs.Count > 0)
                {
                    isHienThiKetQuaTiepXucGan = false;

                    if (!chkGomNhom.Checked)
                    {
                        //hien thi thong tin
                        for (int i = 0; i < listKQNguoiTiepXucs.Count; i++)
                        {
                            panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh(); // Panel hien thi cac doi tuong phat hien
                            ////faceInfoPanel.FaceImageFile = listKQNguoiTiepXucs[i].fileanh + "KM.jpg";
                            ////faceInfoPanel.fileAnh = listKQNguoiTiepXucs[i].fileanh;
                            ////faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;
                            ////faceInfoPanel.listChiTietJsons = FaceInfoPanel_RED.listChiTietJsons;

                            flpTiepXucGan.Controls.Add(faceInfoPanel);
                        }
                    }
                    else
                    {
                        //hien thi thong tin
                        for (int i = 0; i < listKQNguoiTiepXucsGomNhom.Count; i++)
                        {
                            panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh(); // Panel hien thi cac doi tuong phat hien
                           //// faceInfoPanel.FaceImageFile = listKQNguoiTiepXucsGomNhom[i].fileanh + "KM.jpg";
                            flpTiepXucGan.Controls.Add(faceInfoPanel);
                        }
                    }    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        string printTitle1 = "";
        string commandStringDK = "";

        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;
        int loaiBaoCao = 0;//0-Khuon mat, 1-BienSo

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                listKQNguoiTiepXucs.Clear();
                listKQNguoiTiepXucsGomNhom.Clear();
                listFileAnhGomNhoms.Clear();
                

                picAnhDoiTuong.Image = null;
                picAnhDoiTuong.Visible = false;
                picLoading.Visible = true;
                progressBar1.Visible = true;
                dataGridView1.Rows.Clear();

                isHienMoi = false;


                if (picKM.Image == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = Lang.T("Chưa chọn khuôn mặt");
                    frm.ShowDialog();

                    picLoading.Visible = false;
                    progressBar1.Visible = false;
                }
                else
                {
                    lblKhuonMatDaDoiChieu.Text = "0";
                    soKhuonMatDoiChieu = 0;
                    listKQSoSanhs.Clear();

                    dataGridView1.Rows.Clear();
                    flpTiepXucGan.Controls.ClearAndDispose();
                    flpTiepXucGan.WrapContents = true;
                    flpTiepXucGan.AutoScroll = true;

                    flpDoiChieu.Controls.ClearAndDispose();
                    flpDoiChieu.WrapContents = true;
                    flpDoiChieu.AutoScroll = true;

                    if (doiChieuWorker.IsBusy)
                        doiChieuWorker.CancelAsync();

                    commandStringDK = "";
                    picLoading2.Visible = true;

                    dateFrom = Convert.ToDateTime(dtpDateFrom.Value.ToString("yyyy/MM/dd") + " " + dtpTimeFrom.Value.ToString("HH:mm:ss"));
                    dateTo = Convert.ToDateTime(dtpDateTo.Value.ToString("yyyy/MM/dd") + " " + dtpTimeTo.Value.ToString("HH:mm:ss"));

                    if ((dateTo - dateFrom).TotalDays > 30 * AppState.configs.soThangLuuDuLieuFaceSearch)
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = Lang.T("Báo cáo đối chiếu giới hạn tìm kiếm trong ") + AppState.configs.soThangLuuDuLieuFaceSearch + Lang.T(" tháng");
                        frm.ShowDialog();
                    }
                    else
                    {
                        loaiBaoCao = 0;
                        if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                            commandStringDK += " and indexCamera = " + ((CameraItem)cbxCamera.SelectedItem).No;

                        if (!doiChieuWorker.IsBusy)
                            doiChieuWorker.RunWorkerAsync();
                    }


                    printTitle1 = Lang.T("Từ ") + dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + Lang.T(" đến ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnTimKiem_Click", ex);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView1.RowCount > 0 && dataGridView1.CurrentRow != null)
                {
                    string id_elastic = dataGridView1.CurrentRow.Cells["IDEventFace"].Value.ToString();
                    setColorKhiKichChuot(id_elastic);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong dataGridView1_CellClick", ex);
            }
        }

        int fontSize = 30;
        Font font = new Font("Arial", 30, FontStyle.Bold, GraphicsUnit.Pixel);
        private void setColorKhiKichChuot(string id_elastic)
        {
            try
            {              
                panelKhuonMat1Anh FaceInfoPanel_RED = null;
                foreach (Control control in flpDoiChieu.Controls)
                {
                    if (control is panelKhuonMat1Anh)
                    {

                        //set màu lên đỏ
                        if (FaceInfoPanel_RED == null && ((panelKhuonMat1Anh)control).Tag.ToString() == id_elastic)
                        {
                            FaceInfoPanel_RED = (panelKhuonMat1Anh)control;                                               
                        }
                    }
                }
                if (FaceInfoPanel_RED != null)
                {
                    picAnhDoiTuong.Visible = true;

                    flpDoiChieu.AutoScrollPosition = new Point(
                    flpDoiChieu.AutoScrollPosition.X,
                    FaceInfoPanel_RED.Location.Y - flpDoiChieu.AutoScrollPosition.Y);


                    #region hiện hình ảnh
                    string fileanh = "";//FaceInfoPanel_RED.fileAnh;
                    int indexjpg = fileanh.IndexOf(".jpg");
                    string imageFileToanCanh = fileanh.Substring(0, indexjpg + 4);
                                                           
                    List<string> listFileAnhs = new List<string>();
                    if (File.Exists(imageFileToanCanh))
                    {
                        picAnhDoiTuong.Image = ImageHelper.LoadNoLock(imageFileToanCanh);
                        Image image = picAnhDoiTuong.Image;
                        Font arialFont = new Font("Arial", 30);
                        Pen penRed = new Pen(Color.Yellow, 2);
                        Pen pen = new Pen(Color.Yellow, 2);

                        List<ObjectChiTietJson> objectChiTietJsons = null;// FaceInfoPanel_RED.listChiTietJsons;
                 
                        //kiem tra so luong
                        int count1 = objectChiTietJsons.Count;
                        int count2 = 0;
              
                        for (int i = 0; i < objectChiTietJsons.Count; i++)
                        {
                            string fileanh_ = imageFileToanCanh + i.ToString() + ".jpg";
                    
                            if (File.Exists(fileanh_))
                                count2++;
                        }
                        bool isLoadTuSQL = true;
                        if (count1 <= 1 || count1 == count2)
                            isLoadTuSQL = false;
                        using (Graphics g = Graphics.FromImage(image))
                        {
                            List<Rectangle> listRecs = new List<Rectangle>();
                            for (int i = 0; i < objectChiTietJsons.Count; i++)
                            {
                                if (!isLoadTuSQL)
                                {
                                    string fileanh_ = imageFileToanCanh + i.ToString() + ".jpg";
                                    if (fileanh_ != fileanh)
                                        listFileAnhs.Add(fileanh_);
                                }

                                ObjectChiTietJson objectChiTietJson = objectChiTietJsons[i];
                                Rectangle rec = new Rectangle(objectChiTietJson.facex, objectChiTietJson.facey, objectChiTietJson.facew, objectChiTietJson.faceh);
                                listRecs.Add(rec);

                                string hoTen = objectChiTietJson.tenNhanvien;
                                if (hoTen != "")
                                {
                                    g.DrawString(hoTen, font, Brushes.Yellow, objectChiTietJson.facex, objectChiTietJson.facey - fontSize);
                                }
                            }

                            Rectangle[] recs = listRecs.ToArray();
                            g.DrawRectangles(pen, recs);                           
                        }

                        if(isLoadTuSQL)
                        {
                            DataTable dt = AppState.configs.Repo.Reports.FaceImagesOfOriginal(imageFileToanCanh, count1);
                            if(dt != null && dt.Rows.Count > 0)
                            {
                                foreach (DataRow dtr in dt.Rows)
                                {
                                    string fileanh_ = dtr[0].ToString();
                                    if (fileanh_ != fileanh)
                                        listFileAnhs.Add(fileanh_);     
                                }
                            }    
                        }    
                    }
                    else
                        picAnhDoiTuong.Image = null;
                    #endregion

                    #region sự kiện
                    flpTiepXucGan.Controls.ClearAndDispose();
                    for (int i = 0; i < listFileAnhs.Count; i++)
                    {
                        panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh(); // Panel hien thi cac doi tuong phat hien
                        faceInfoPanel.Tag = FaceInfoPanel_RED.Tag;
                        ////faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;

                        flpTiepXucGan.Controls.Add(faceInfoPanel);
                    }
                
                    #endregion
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong setColorKhiKichChuot", ex);
            }
        }

        private void btnMoFile_Click(object sender, EventArgs e)
        {
            DialogResult dr = openFileDialog.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                // Read the files
                foreach (String file in openFileDialog.FileNames)
                {
                    // Create a PictureBox.
                    try
                    {
                        hienAnh(file);
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnMoFile_Click", ex);
                    }
                }
            }
        }

        Bitmap curentFileAnh = null;
        string currentFileAnh_vector = "";
        private void hienAnh(string currentFilePath)
        {  
            isHienMoi = true;
            AppState.configs.id_FaceInfo_DK_BaoCao = -100;
            AppState.configs.faceImage_tuFileAnh = null;
            AppState.configs.faceID_tuFileAnh = "...";

            try
            {
                if (File.Exists(currentFilePath))
                {
                    curentFileAnh = ImageHelper.LoadNoLock(currentFilePath);

                    Bitmap bmp = ImageHelper.LoadNoLock(currentFilePath);
                    ImageHelper.SetImage(picFileAnh, new Bitmap(bmp));

                    #region truyền file ra AIBienBac để crop khuôn mặt

                    DateTime ngayGio = DateTime.Now;
                    // create image folder
                    string imageFolder = ImageService.CreateImageFolder();
                    // get vehicle & owner image
                    string currentFileAnh_AI = imageFolder + "\\" + ngayGio.ToString("HHmmss") + "_" + ngayGio.Millisecond + "_BCDoiChieu.jpg";
                    bmp.Save(currentFileAnh_AI, ImageFormat.Jpeg);

                    string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();
                    var client = new RestSharp.RestClient(diaChi);

                    client.Timeout = 60000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangKhuonMatAI0",
                        Method = RestSharp.Method.POST
                    };

                    List<Bitmap> listAnhDoiTuongCrops = new List<Bitmap>();
                    List<string> listFileVectors = new List<string>();


                    ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                    ttRequet.input_img_path = currentFileAnh_AI;
                    ttRequet.output_img_path = currentFileAnh_AI;
                    ttRequet.faceAI_mode = 0;
                    ttRequet.save_database = 0;
                    request.AddJsonBody(ttRequet);

                    var response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        List<ObjectResponseAIFace> ob = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
                        if (ob.Count > 0)
                        {
                            for (int i = 0; i < ob.Count; i++)
                            {

                                string fileanhxuly = ob[i].face_img_path;
                                Bitmap bmpCrop1 = ImageHelper.LoadNoLock(fileanhxuly + "KM.jpg");
                                listFileVectors.Add(fileanhxuly + "DacDiemAI");
                                listAnhDoiTuongCrops.Add(bmpCrop1);
                            }


                            if (listAnhDoiTuongCrops.Count > 1)
                            {
                                frmChonAnhKhuonMat frm = new frmChonAnhKhuonMat();
                                frm.ListAnhKM = listAnhDoiTuongCrops;
                                if (frm.ShowDialog() == DialogResult.OK)
                                {
                                    picKM.Image = listAnhDoiTuongCrops[frm.IndexAnhKM];
                                    currentFileAnh_vector = listFileVectors[frm.IndexAnhKM];
                                }
                            }
                            else if (listAnhDoiTuongCrops.Count > 0)
                            {
                                picKM.Image = listAnhDoiTuongCrops[0];
                                currentFileAnh_vector = listFileVectors[0];

                            }
                            else
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photo are not eligible for registration";
                                frm.ShowDialog();
                            }

                        }
                        else
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photo are not eligible for registration";
                            frm.ShowDialog();
                        }

                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Lỗi service nhận dạng khuôn mặt" : "AI Face service error";
                        frm.ShowDialog();
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
     
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong hienAnh", ex);
            }

        }

        private void picFileAnh_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picFileAnh.Image;
                frm.ShowDialog();
            }
            catch (Exception ex)
            { }
        }

        private void btnSapXepTheoDiemSo_Click(object sender, EventArgs e)
        {
            try
            {
                listKQSoSanhs = listKQSoSanhs.OrderByDescending(o => o.thongTinResponse.score).ToList();

                int numRows = listKQSoSanhs.Count;
                pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

                dataGridView1.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();

            }
            catch(Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnSapXepTheoDiemSo_Click", ex);
            }
        }

        #region che do phan trang
        private void rebindGridForPageChange()
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView1.BulkUpdate(rebindGridForPageChangeCore);
        }

        private void rebindGridForPageChangeCore()
        {
            try
            {
                dataGridView1.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= listKQSoSanhs.Count)
                        break;
               
                    ThongTinResponse2 ketQuaSoSanh = listKQSoSanhs[i];
      
                    int k = i + 1;

                    DateTime evDateTime = DateTime.ParseExact(ketQuaSoSanh.thongTinResponse.event_date_time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    
                    double diemSoHienThi = (double)((ketQuaSoSanh.thongTinResponse.score * 100 - b) / a);
                    if (loaiBaoCao == 0)
                    {

                        if (diemSoHienThi > 99.99)
                            diemSoHienThi = 99.99;
                        dataGridView1.Rows.Add(k.ToString(), false,
                            evDateTime.ToString("dd/MM/yyyy HH:mm:ss"),
                            diemSoHienThi.ToString("n2"),
                            ketQuaSoSanh.thongTinResponse.score,
                            ketQuaSoSanh.thongTinResponse.event_id,
                            ketQuaSoSanh.thongTinResponse.cam_name,
                            "");

                    }

                    panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh(); // Panel hien thi cac doi tuong phat hien
                    faceInfoPanel.Tag = ketQuaSoSanh.thongTinResponse.event_id;
                    ////faceInfoPanel.fileAnhGoc = ketQuaSoSanh.;

                    flpDoiChieu.Controls.Add(faceInfoPanel);
               
                }

                btnHienTatCa_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        //Method that handles the pagination button clicks
        private void ToolStripButtonClick(object sender, EventArgs e)
        {
            try
            {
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
            }
            catch (Exception)
            { }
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
                    if (items[i - pageStartIndex].Text == currentPage.ToString())
                    {
                        items[i - pageStartIndex].BackColor = Color.Green;
                    }
                    else items[i - pageStartIndex].BackColor = Color.White;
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
        }

        #endregion

        private void btnSapXepTheoThoiGian_Click(object sender, EventArgs e)
        {
            try
            {
                listKQSoSanhs = listKQSoSanhs.OrderByDescending(o => o.thongTinResponse.event_date_time).ToList();

                int numRows = listKQSoSanhs.Count;
                pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

                dataGridView1.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnSapXepTheoThoiGian_Click", ex);
            }
        }

        #region thread timKiemWorker
        private void doiChieuKhuonMatWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                try
                {
                    List<ListDateTimeTimKiem> listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
                    int soThangTimKiem = 0;
                    bool isContinue = false;
                    #region tinh toan so ngày giua dieu kien tim kiem
                    if (dateFrom >= dateTo)
                    {
                        isContinue = false;
                    }
                    else
                    {
                        isContinue = true;
                        soThangTimKiem = GetMonthDifference(dateFrom, dateTo);
                    }
                    if (soThangTimKiem == 0)
                    {
                        //tim trong cung 1 thang
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.tenBang = "tblevent_" + dateFrom.ToString("yyyy_MM");
                        timkiem.isghthoigian = true;
                        timkiem.dateTimeFrom = dateFrom;
                        timkiem.dateTimeTo = dateTo;
                        listDateTimeTimKiems.Add(timkiem);
                    }
                    else if (soThangTimKiem == 1)//2 thang khac nhau
                    {
                        //thang 1
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.tenBang = "tblevent_" + dateFrom.ToString("yyyy_MM");
                        timkiem.isghthoigian = true;
                        timkiem.dateTimeFrom = dateFrom;

                        DateTime dtTrungGian = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 0, 0, 0);
                        timkiem.dateTimeTo = dtTrungGian.AddSeconds(-1);
                        listDateTimeTimKiems.Add(timkiem);

                        //thang 2
                        ListDateTimeTimKiem timkiem2 = new ListDateTimeTimKiem();
                        timkiem2.tenBang = "tblevent_" + dtTrungGian.ToString("yyyy_MM");
                        timkiem2.isghthoigian = true;
                        timkiem2.dateTimeFrom = dtTrungGian;
                        timkiem2.dateTimeTo = dateTo;
                        listDateTimeTimKiems.Add(timkiem2);
                    }
                    else if (soThangTimKiem > 1)
                    {

                        //thang 1
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.tenBang = "tblevent_" + dateFrom.ToString("yyyy_MM");
                        timkiem.isghthoigian = true;
                        timkiem.dateTimeFrom = dateFrom;

                        DateTime dtTrungGian = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 0, 0, 0);
                        timkiem.dateTimeTo = dtTrungGian.AddSeconds(-1);
                        listDateTimeTimKiems.Add(timkiem);

                        //các ngay tiếp theo
                        for (int i = 1; i < soThangTimKiem; i++)
                        {
                            ListDateTimeTimKiem timkiemNew = new ListDateTimeTimKiem();
                            DateTime dateTimeNew = new DateTime(dateFrom.AddMonths(i).Year, dateFrom.AddMonths(i).Month, 1, 0, 0, 0);
                            timkiemNew.dateTimeFrom = dateTimeNew;
                            timkiemNew.dateTimeTo = dateTimeNew.AddMonths(1).AddSeconds(-1);
                            timkiemNew.tenBang = "tblevent_" + dateTimeNew.ToString("yyyy_MM");
                            timkiemNew.isghthoigian = false;

                            listDateTimeTimKiems.Add(timkiemNew);
                        }
                        //add them ngay cuoi cung
                        ListDateTimeTimKiem timkiem1 = new ListDateTimeTimKiem();
                        timkiem1.dateTimeTo = dateTo;
                        timkiem1.dateTimeFrom = new DateTime(dateTo.Year, dateTo.Month, 1, 0, 0, 0);
                        timkiem1.tenBang = "tblevent_" + dateTo.ToString("yyyy_MM");
                        timkiem1.isghthoigian = true;
                        listDateTimeTimKiems.Add(timkiem1);
                    }
                    #endregion

                    if (picFileAnh.Image != null && isContinue)
                    {
                        //tinh so event so sanh
                        List<DateTime[]> listComands = new List<DateTime[]>();
                        for (int j = 0; j < listDateTimeTimKiems.Count; j++)
                        {
                            if (!listDateTimeTimKiems[j].isghthoigian)
                            {
                                DateTime dauThang = new DateTime(listDateTimeTimKiems[j].dateTimeFrom.Year, listDateTimeTimKiems[j].dateTimeFrom.Month, 1);
                                listComands.Add(new[] { dauThang, dauThang.AddMonths(1).AddSeconds(-1) });
                            }
                            else
                            {
                                DateTime[] commandI = new[] { listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo };
                                listComands.Add(commandI);
                            }
                            //doi chieu song song                        
                            doiChieuKhuonMat(listDateTimeTimKiems[j].tenBang, listDateTimeTimKiems[j].isghthoigian, listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo, Configuration.IPMayChu, currentFileAnh_vector);

                            if (listDateTimeTimKiems.Count > 0)
                            {
                                int percentage = (j + 1) * 100 / listDateTimeTimKiems.Count;
                                worker.ReportProgress(percentage);
                                UiHelper.SetControlPropertyValue(progressBar1, "Value", (j + 1) * 100 / listDateTimeTimKiems.Count);
                            }
                        }
                        Task.Run(() => LoadCountEventTimKiem(listComands));
                        if (listKQSoSanhs.Count == 0)
                        {

                            frmMessage frm = new frmMessage();
                            frm.Message = Lang.T("Không có khuôn mặt trùng khớp");
                            frm.ShowDialog();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(UserError.Text(ex));
                    AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong doiChieuKhuonMatWorker_DoWork", ex);
                }
            }
        }

        private void doiChieuKhuonMatWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            picLoading.Visible = false;
            progressBar1.Visible = false;
            picLoading2.Visible = false;
            int numRows = listKQSoSanhs.Count;
            pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

            dataGridView1.Rows.Clear();
            flpDoiChieu.Controls.ClearAndDispose();
            currentPage = 1;
            refreshPagination();
            rebindGridForPageChange();
        }

        private void LoadCountEventTimKiem(List<DateTime[]> listCommands)
        {
            try
            {
                long count = 0;
                for (int i = 0; i < listCommands.Count; i++)
                {
                    long ob = AppState.Database.Try(() => AppState.configs.Repo.Reports.CountEvents(EventTables.Face, listCommands[i][0], listCommands[i][1]), 0L);
                    count += ob;
                }

                UiHelper.SetControlPropertyValue(lblKhuonMatDaDoiChieu, "Text", count.ToString("n0"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadCountEventTimKiem", ex);
            }
        }

        private int GetMonthDifference(DateTime startDate, DateTime endDate)
        {
            int monthsApart = 12 * (startDate.Year - endDate.Year) + startDate.Month - endDate.Month;
            return Math.Abs(monthsApart);
        }

        private void doiChieuKhuonMat(string tenBang, bool isghthoigian, DateTime dateFrom, DateTime dateTo, string ipMay, string filevector)
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceSearch0",
                    Method = RestSharp.Method.POST
                };


                ObjectRequestFaceSearch ttRequet = new ObjectRequestFaceSearch();
                ttRequet.face_vector = filevector;
                ttRequet.date_from = dateFrom.ToString("yyyy-MM-dd HH:mm:ss");
                ttRequet.date_to = dateTo.ToString("yyyy-MM-dd HH:mm:ss");

                ttRequet.max_result = AppState.configs.ghKetQuaTrongElasticSearch;
                ttRequet.table_name = tenBang;
                ttRequet.min_score = nguongChinhXac;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    List<ObjectResponseFaceSearch> ttResponses = JsonConvert.DeserializeObject<List<ObjectResponseFaceSearch>>(response.Content);

                    ////listKQSoSanhs = listKQSoSanhs.Concat(ttResponses).ToList();



                    if (ttResponses.Count > 0)
                    {
                        List<ObjectResponseFaceSearch> listKQSoSanhs2 = new List<ObjectResponseFaceSearch>();
                        listKQSoSanhs2 = listKQSoSanhs2.Concat(ttResponses).ToList();

                        #region tìm người tiep xuc gan
                        if (listKQSoSanhs2.Count > 0)
                        {
                            for (int i = 0; i < listKQSoSanhs2.Count; i++)
                            {
                                DateTime evDateTime = DateTime.ParseExact(listKQSoSanhs2[i].event_date_time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                                if (listKQSoSanhs2[i].cam_name != "themanh" && evDateTime >= dateFrom && evDateTime <= dateTo)
                                {
                                    string fileAnh = listKQSoSanhs2[i].face_img_path;
                                    object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Reports.FaceDetailJsonByImage(fileAnh), null);
                                    if (ob != null)
                                    {
                                        string ChiTietJson = ob.ToString();
                                        if (ChiTietJson != "")
                                        {
                                            List<ObjectChiTietJson> listChiTietJsons = JsonConvert.DeserializeObject<List<ObjectChiTietJson>>(ChiTietJson);
                                            if (listChiTietJsons.Count > 0)
                                            {
                                                ThongTinResponse2 thongTinResponse2 = new ThongTinResponse2();
                                                thongTinResponse2.thongTinResponse = listKQSoSanhs2[i];
                                                thongTinResponse2.listChiTietJsons = listChiTietJsons;
                                                listKQSoSanhs.Add(thongTinResponse2);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        #endregion
                    }
                }
                else
                    MessageBox.Show(Lang.T("có lỗi kết nối với máy chủ"));

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong doiChieuKhuonMat", ex);
            }
        }


        #endregion

        private void label7_Click(object sender, EventArgs e)
        {
            
        }

        private void radBienSo_CheckedChanged(object sender, EventArgs e)
        {
            picFileAnh.Image = null;
            picKM.Image = null;
        }

        private void timkiemWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
          
        }

        private void timkiemBienSoWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
        }

        private void dataGridView1_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            // End of edition on each click on column of checkbox
            if (e.ColumnIndex == dataGridView1.Columns["ChonColumn"].Index)
            {
                dataGridView1.EndEdit();
            }
        }

        private void btnTracking_Click(object sender, EventArgs e)
        {
          
}

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Columns["ChonColumn"].Visible = !dataGridView1.Columns["ChonColumn"].Visible;
        }

        private void btnDSNhanVien_Click(object sender, EventArgs e)
        {
            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();
            frm.isChonNhanVien = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.nhanVien != null && frm.nhanVien.FileAnhKhuonMatChinh != "")
                {
                    try
                    {
                        hienAnh(frm.nhanVien.FileAnhKhuonMatChinh);
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnDSNhanVien_Click", ex);
                    }
                }
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
        }

        double nguongChinhXac = 0;
        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {            
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            nguongChinhXac = (trackBar1.Value * a + b)*0.01;
        }

        private void trackBar1_Scroll_1(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            try
            {
                flpTiepXucGan.Controls.ClearAndDispose();
                picAnhDoiTuong.Visible = false;
                if(listKQNguoiTiepXucs.Count == 0)
                {
                    picAnhDoiTuong.Visible = false;

                    Task.Run(() => TimTatCaTiepXucGan());     
                }
                else if (listKQNguoiTiepXucs.Count > 0)
                {
                    isHienThiKetQuaTiepXucGan = true;
                }    
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnHienTatCa_Click", ex);
            }
        }

        bool isHienThiKetQuaTiepXucGan = false;
        private void TimTatCaTiepXucGan()
        {
            try
            {
                UiHelper.SetControlPropertyValue(picLoading2, "Visible", true);
                for (int i = 0; i < listKQSoSanhs.Count; i++)
                {
                    ThongTinResponse2 thongTinResponse2 = listKQSoSanhs[i];
                    string fileanh = thongTinResponse2.thongTinResponse.face_img_path;
                    int indexjpg = fileanh.IndexOf(".jpg");
                    string imageFileToanCanh = fileanh.Substring(0, indexjpg + 4);

                    DateTime evDateTime = DateTime.ParseExact(thongTinResponse2.thongTinResponse.event_date_time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    #region sự kiện

                    //kiem tra so luong
                    int count1 = thongTinResponse2.listChiTietJsons.Count;
                    int count2 = 0;
                    for (int j = 0; j < thongTinResponse2.listChiTietJsons.Count; j++)
                    {
                        string fileanh_ = imageFileToanCanh + j.ToString() + ".jpg";
                        if (File.Exists(fileanh))
                            count2++;
                    }
           
                    if (count1 <= 1 || count1 == count2)
                    {
                        for (int j = 0; j < thongTinResponse2.listChiTietJsons.Count; j++)
                        {
                            string fileAnh_ = imageFileToanCanh + j.ToString() + ".jpg";
                            if (fileAnh_ != fileanh)
                            {
                                ObjectNguoiTiepXuc objectNguoiTiepXuc = new ObjectNguoiTiepXuc();
                                objectNguoiTiepXuc.fileanh = fileAnh_;
                                objectNguoiTiepXuc.tencamera = thongTinResponse2.thongTinResponse.cam_name;
                                objectNguoiTiepXuc.ngaygio = evDateTime;
                                listKQNguoiTiepXucs.Add(objectNguoiTiepXuc);
                            }
                        }
                    }
                    else
                    {
                        DataTable dt = AppState.configs.Repo.Reports.FaceImagesOfOriginal(imageFileToanCanh, count1);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            foreach (DataRow dtr in dt.Rows)
                            {
                                string fileAnh_ = dtr[0].ToString();
                                if (fileAnh_ != fileanh)
                                {
                                    ObjectNguoiTiepXuc objectNguoiTiepXuc = new ObjectNguoiTiepXuc();
                                    objectNguoiTiepXuc.fileanh = fileAnh_;
                                    objectNguoiTiepXuc.tencamera = thongTinResponse2.thongTinResponse.cam_name;
                                    objectNguoiTiepXuc.ngaygio = evDateTime;
                                    listKQNguoiTiepXucs.Add(objectNguoiTiepXuc);
                                }
                            }
                        }
                    }






                    #endregion
                }

                if (listKQNguoiTiepXucs.Count > 0)
                {
                    //gom nhóm
                    if (listKQNguoiTiepXucsGomNhom.Count == 0 && File.Exists(listKQNguoiTiepXucs[0].fileanh + "DacDiemAI"))
                    {
                        listFileAnhGomNhoms.Add(listKQNguoiTiepXucs[0].fileanh);
                        listKQNguoiTiepXucsGomNhom.Add(listKQNguoiTiepXucs[0]);
                    }
                    if(listKQNguoiTiepXucs.Count > 1)
                    {
                        for (int i = 1; i < listKQNguoiTiepXucs.Count; i++)
                        {
                            if(i == 1)
                            {
                                string fileDacDiemAI1 = listKQNguoiTiepXucs[0].fileanh + "DacDiemAI";
                                string fileDacDiemAI2 = listKQNguoiTiepXucs[1].fileanh + "DacDiemAI";
                                if (DoiChieuVector11(fileDacDiemAI1, fileDacDiemAI2))
                                {
                                    listKQNguoiTiepXucsGomNhom[0].listFileAnhGomNhom.Add(listKQNguoiTiepXucs[1].fileanh);                                   
                                }
                                else
                                {
                                    listKQNguoiTiepXucsGomNhom.Add(listKQNguoiTiepXucs[i]);
                                    listFileAnhGomNhoms.Add(listKQNguoiTiepXucs[i].fileanh);
                                }
                            }   
                            else
                            {
                                int min_index = -1;
                                DoiChieuVectorGomNhom(listKQNguoiTiepXucs[i].fileanh, listFileAnhGomNhoms, ref min_index);
                                if(min_index == -1)
                                {
                                    listKQNguoiTiepXucsGomNhom.Add(listKQNguoiTiepXucs[i]);
                                    listFileAnhGomNhoms.Add(listKQNguoiTiepXucs[i].fileanh);                                
                                }    
                                else
                                {
                                    listKQNguoiTiepXucsGomNhom[min_index].listFileAnhGomNhom.Add(listKQNguoiTiepXucs[i].fileanh);
                                }    
                            }    
                        }
                    }    
                }
                isHienThiKetQuaTiepXucGan = true;
                UiHelper.SetControlPropertyValue(picLoading2, "Visible", false);

            }
            catch (Exception ex)
            {
                UiHelper.SetControlPropertyValue(picLoading2, "Visible", false);
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong TimTatCaTiepXucGan", ex);
            }
        }

        delegate void AddToFLPPanelCallback(FlowLayoutPanel flp, panelKhuonMat1Anh faceHienThi, bool isCoScroll);
        private void AddToFLPPanel(FlowLayoutPanel flp, panelKhuonMat1Anh faceHienThi, bool isCoScroll)
        {
            try
            {
                if (flp.InvokeRequired)
                {
                    AddToFLPPanelCallback d = new AddToFLPPanelCallback(AddToFLPPanel);
                    this.Invoke(d, new object[] { flp, faceHienThi, isCoScroll });
                }
                else
                {
                    flp.Controls.Add(faceHienThi);
                    if (isCoScroll)
                    {
                        flp.AutoScrollPosition = new Point(
                            flp.AutoScrollPosition.X,
                            faceHienThi.Location.Y - flp.AutoScrollPosition.Y);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private bool DoiChieuVectorGomNhom(string fileanhdoichieu, List<string> listFileAnhs, ref int min_index)
        {
            try
            {
                min_index = -1;
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceGroupVerify0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestFaceGroupVerify ttRequet = new ObjectRequestFaceGroupVerify();
                ttRequet.input_img_path = fileanhdoichieu;
                ttRequet.group_img_paths = listFileAnhs;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content != "")
                {
                    double score = 0;
                    ThongTinTraLoi ketqua = JsonConvert.DeserializeObject<ThongTinTraLoi>(response.Content);

                    if (ketqua.cosine_similarity < AppState.configs.diemGHGomNhomDoiChieuKhac)
                        min_index = ketqua.min_index;
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DoiChieuVectorGomNhom", ex);

            }
            return false;
        }

        private bool DoiChieuVector11(string fileDacDiemAI1, string fileDacDiemAI2)
        {
            try
            {
                string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceVerify0",
                    Method = RestSharp.Method.POST
                };

                ObjectRequestFaceVerify ttRequet = new ObjectRequestFaceVerify();
                ttRequet.face_vector1 = fileDacDiemAI1;
                ttRequet.face_vector2 = fileDacDiemAI2;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && response.Content != "")
                {
                    double score = 0;
                    double.TryParse(response.Content, out score);
                    if (score < AppState.configs.diemGHGomNhomDoiChieuKhac)
                        return true;
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DoiChieuVector11", ex);

            }
            return false;
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            trackBar1.Value = 9;
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }
    }

    public class ObjectRequestFaceVerify
    {
        // constructor
        public ObjectRequestFaceVerify()
        {
            face_vector1 = "";         
            face_vector2 = "";
            key = AppState.configs.apiFaceKey;
        }
        public string face_vector1 { get; set; }
        public string face_vector2 { get; set; }
        public string key { get; set; }
    }

    public class ObjectRequestFaceGroupVerify
    {
        // constructor
        public ObjectRequestFaceGroupVerify()
        {
            input_img_path = "";
            group_img_paths = new List<string>();
            key = AppState.configs.apiFaceKey;

        }
        public string input_img_path { get; set; }
        public List<string> group_img_paths { get; set; }
        public string key { get; set; }
    }

    public class ThongTinTraLoi
    {
        // constructor
        public ThongTinTraLoi()
        {
            min_index = -1;
            cosine_similarity = 0;
        }
        public int min_index { get; set; }
        public double cosine_similarity { get; set; }

    }

    public class ObjectNguoiTiepXuc
    {
        // constructor
        public ObjectNguoiTiepXuc()
        {
            fileanh = "";
            tencamera = "";
            ngaygio = DateTime.Now;
            listFileAnhGomNhom = new List<string>();
        }

        public string fileanh { get; set; }
        public string tencamera { get; set; }
        public DateTime ngaygio { get; set; }

        public List<string> listFileAnhGomNhom { get; set; }
    }
}
