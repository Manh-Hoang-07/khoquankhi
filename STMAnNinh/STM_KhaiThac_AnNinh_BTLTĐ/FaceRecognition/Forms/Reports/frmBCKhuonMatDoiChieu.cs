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
using Nest;
using System.Runtime.Remoting.Lifetime;
using STM_KhaiThac_AnNinh.Controls;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Employees;
using STM_KhaiThac_AnNinh.Models;
using STM_KhaiThac_AnNinh.Models.AI;

namespace STM_KhaiThac_AnNinh.Forms.Reports
{
    public partial class frmBCKhuonMatDoiChieu : Form
    {
        // camera khai báo trong tbl_cameras, nạp khi mở form
        private List<CameraItem> cameraItems = new List<CameraItem>();
        private CameraItem TimCamera(int no)
        {
            return cameraItems.Find(c => c.No == no) ?? new CameraItem { No = no, Name = "Camera " + no, Source = "" };
        }

        int loaiBaoCao = 0;//0-Khuon mat, 1-BienSo
        int pageRows = 54;
        int pagesCount = 1;
        int currentPage = 1;

        DateTime dateFrom = DateTime.Now;
        DateTime dateTo = DateTime.Now;

        public frmBCKhuonMatDoiChieu()
        {
            InitializeComponent();


        }


        double a = 0;
        double b = 0;
        private void frmBaoCaoKMDoiChieu_Load(object sender, EventArgs e)
        {
            lblTieuDe.BackColor =
            lblDieuKienTimKiem.BackColor =
            btnMoFile.BackColor =
            btnDSNhanVien.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

            a = (double)(AppState.configs.nguongScoreCaoNhat * 100 - AppState.configs.nguongScoreThapNhat * 100) / (100 - 50);
            b = (double)(AppState.configs.nguongScoreThapNhat * 100 -   a*50);

            pageRows = AppState.configs.soKhuonMatPhanTrang;


            AppState.configs.id_FaceInfo_DK_BaoCao = -1;

            cameraItems = AppState.configs.LoadCameraItems();
            foreach (CameraItem cam in cameraItems)
                cbxCamera.Items.Add(cam);
            cbxCamera.SelectedIndex = 0;

            trackBarScoreDoiChieu_MouseUp(null, null);
        }

        Int64 soKhuonMatDoiChieu = 0;
        Queue kqSoSanhs = new Queue();
        List<ObjectResponseFaceSearch> listKQSoSanhs = new List<ObjectResponseFaceSearch>();
 
        private void AddToDataGridView(KetQuaSoSanh ketQuaSoSanh)
        {
            try
            {
                if (this.dataGridView.InvokeRequired)
                {
                    AddToDataGridViewCallback d = new AddToDataGridViewCallback(AddToDataGridView);
                    this.Invoke(d, new object[] { ketQuaSoSanh });
                }
                else
                {
                    if (loaiBaoCao == 0)
                        dataGridView.Rows.Add(dataGridView.RowCount + 1, false, ketQuaSoSanh.eventDateTime.ToString("dd/MM/yyyy HH:mm:ss"), ketQuaSoSanh.score, ketQuaSoSanh.idEvent, TimCamera(ketQuaSoSanh.indexCamera).Name, TimCamera(ketQuaSoSanh.indexCamera).Source);



                }
            }
            catch (Exception ex)
            {
            }
        }
        private delegate void AddToDataGridViewCallback(KetQuaSoSanh ketQuaSoSanh);



        bool isHienMoi = false;

        string printTitle = "";
        string commandStringDK = "";

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                picLoading.Visible = true;
                progressBar.Visible = true;
                dataGridView.Rows.Clear();
                flpDangKy.Visible = false;
                isHienMoi = false;
                btnHienChonTracking.Enabled = false;
                dataGridView.Columns["ChonColumn"].Visible = btnTracking.Visible = false;


                if (picKM.Image == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn khuôn mặt" : "Please select a face";
                    frm.ShowDialog(this);

                    picLoading.Visible = false;
                    progressBar.Visible = false;
                }
                else
                {
                    lblKhuonMatDaDoiChieu.Text = "0";
                    soKhuonMatDoiChieu = 0;
                    listKQSoSanhs.Clear();

                    dataGridView.Rows.Clear();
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
                        frm.Message = (StaticPool.language != "en-US" ? "Báo cáo đối chiếu giới hạn tìm kiếm trong " : "Search limit reconciliation report for ") + AppState.configs.soThangLuuDuLieuFaceSearch + (StaticPool.language != "en-US" ? " tháng" : " months");
                        frm.ShowDialog(this);
                    }
                    else
                    {
                        loaiBaoCao = 0;
                        if (cbxCamera.SelectedIndex > 0)//không phải tất cả
                            commandStringDK += " and indexCamera = " + ((CameraItem)cbxCamera.SelectedItem).No;

                        if (!doiChieuWorker.IsBusy)
                            doiChieuWorker.RunWorkerAsync();
                    }

                    printTitle = (StaticPool.language != "en-US" ? "Từ " : "From ")+ dateFrom.ToString("dd/MM/yyyy HH:mm:ss") + (StaticPool.language != "en-US" ? " đến " : " to ") + dateTo.ToString("dd/MM/yyyy HH:mm:ss");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        #region Thread doiChieuKhuonMatWorker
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
                    #region Tính toán số tháng tìm kiếm
                    if (dateFrom >= dateTo)
                    {
                        isContinue = false;
                    }
                    else
                    {
                        isContinue = true;
                        soThangTimKiem = GetMonthDifference(dateFrom, dateTo);
                    }
                    #endregion

                    #region Lập ra list bảng Dữ liệu cần tìm 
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

                        //Tháng đầu tiên
                        ListDateTimeTimKiem timkiem = new ListDateTimeTimKiem();
                        timkiem.tenBang = "tblevent_" + dateFrom.ToString("yyyy_MM");
                        timkiem.isghthoigian = true;
                        timkiem.dateTimeFrom = dateFrom;

                        DateTime dtTrungGian = new DateTime(dateFrom.AddMonths(1).Year, dateFrom.AddMonths(1).Month, 1, 0, 0, 0);
                        timkiem.dateTimeTo = dtTrungGian.AddSeconds(-1);
                        listDateTimeTimKiems.Add(timkiem);

                        //Các tháng tiếp theo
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

                        //Tháng cuối cùng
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

                            #region Tạo các list command querry
                            if (!listDateTimeTimKiems[j].isghthoigian)
                            {
                                // Không giới hạn ngày, chọn toàn bộ các ngày
                                DateTime dauThang = new DateTime(listDateTimeTimKiems[j].dateTimeFrom.Year, listDateTimeTimKiems[j].dateTimeFrom.Month, 1);
                                listComands.Add(new[] { dauThang, dauThang.AddMonths(1).AddSeconds(-1) });
                            }
                            else
                            {
                                // Có giới hạn ngày, chọn từ ngày đến ngày
                                DateTime[] commandI = new[] { listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo };
                                listComands.Add(commandI);
                            }
                            #endregion

                            #region  Đối chiếu song song                       
                            doiChieuKMtrongES(listDateTimeTimKiems[j].tenBang, listDateTimeTimKiems[j].isghthoigian, listDateTimeTimKiems[j].dateTimeFrom, listDateTimeTimKiems[j].dateTimeTo, Configuration.IPMayChu, currentFileAnh_vector);
                            #endregion

                            if (listDateTimeTimKiems.Count > 0)
                            {
                                int percentage = (j + 1) * 100 / listDateTimeTimKiems.Count;
                                worker.ReportProgress(percentage);
                                AppState.configs.SetControlPropertyValue(progressBar, "Value", (j + 1) * 100 / listDateTimeTimKiems.Count);
                            }
                        }


                        Task.Run(() => LoadCountEventTimKiem(listComands));
 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void doiChieuKhuonMatWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

            picLoading.Visible = false;
            progressBar.Visible = false;
            picLoading2.Visible = false;

            flpDoiChieu.Controls.ClearAndDispose();
            dataGridView.Rows.Clear();

            int numRows = listKQSoSanhs.Count;
            pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));
            currentPage = 1;

            refreshPagination();
            rebindGridForPageChange();

            if (numRows > 0)
            {
                btnHienChonTracking.Enabled = true;
            }
            if (listKQSoSanhs.Count == 0)
            {
                frmMessage frm = new frmMessage();
                frm.Message = StaticPool.language != "en-US" ? "Không có khuôn mặt trùng khớp" : "There are no matching faces";
                frm.ShowDialog(this);
            }
        }

        private int GetMonthDifference(DateTime startDate, DateTime endDate)
        {
            int monthsApart = 12 * (startDate.Year - endDate.Year) + startDate.Month - endDate.Month;
            return Math.Abs(monthsApart);
        }

        private void doiChieuKMtrongES(string tenBang, bool isghthoigian, DateTime dateFrom, DateTime dateTo, string ipMay, string filevector)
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
                ttRequet.table_name = tenBang;
                ttRequet.max_result = AppState.configs.ghKetQuaTrongElasticSearch;
                ttRequet.min_score = nguongChinhXac;

                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    List<ObjectResponseFaceSearch> listKQSoSanhs2 = JsonConvert.DeserializeObject<List<ObjectResponseFaceSearch>>(response.Content);
                    if (listKQSoSanhs2.Count > 0)
                    {
                        for (int i = 0; i < listKQSoSanhs2.Count; i++)
                        {
                            DateTime evDateTime = DateTime.ParseExact(listKQSoSanhs2[i].event_date_time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                            if (listKQSoSanhs2[i].cam_name != "themanh" && evDateTime >= dateFrom && evDateTime <= dateTo)
                            {
                                // Đưa kết quả so sánh vào ListKQSoSanhs từ đó để hiển thị GridView
                                listKQSoSanhs.Add(listKQSoSanhs2[i]);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "có lỗi kết nối với máy chủ" : "There was an error connecting to the server");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void LoadCountEventTimKiem(List<DateTime[]> listCommands)
        {
            try
            {
                long count = 0;
                for (int i = 0; i < listCommands.Count; i++)
                {
                    long ob = AppState.configs.Try(() => AppState.configs.Repo.Reports.CountEvents(EventTables.Face, listCommands[i][0], listCommands[i][1]), 0L);
                    count += ob;
                }
                AppState.configs.SetControlPropertyValue(lblKhuonMatDaDoiChieu, "Text", count.ToString("n0"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        #endregion

        #region Sắp xếp theo thời gian hoặc điểm số
        private void btnSapXepTheoThoiGian_Click(object sender, EventArgs e)
        {
            try
            {
                listKQSoSanhs = listKQSoSanhs.OrderByDescending(o => o.event_date_time).ToList();

                int numRows = listKQSoSanhs.Count;
                pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

                dataGridView.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnSapXepTheoDiemSo_Click(object sender, EventArgs e)
        {
            try
            {
                listKQSoSanhs = listKQSoSanhs.OrderByDescending(o => o.score).ToList();

                int numRows = listKQSoSanhs.Count;
                pagesCount = Convert.ToInt32(Math.Ceiling(numRows * 1.0 / pageRows));

                dataGridView.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                currentPage = 1;
                refreshPagination();
                rebindGridForPageChange();

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

        #region Chọn ngưỡng Score để đối chiếu
        double nguongChinhXac = 0;
        private void trackBarScoreDoiChieu_MouseUp(object sender, MouseEventArgs e)
        {
            lblNguongChinhXac.Text = trackBarScoreDoiChieu.Value.ToString() + "%";
            nguongChinhXac = (trackBarScoreDoiChieu.Value * a + b) * 0.01;
            lblScoreSS.Text = nguongChinhXac.ToString("0.000");

        }

        private void trackBarScoreDoiChieu_Scroll(object sender, EventArgs e)
        {
            nguongChinhXac = (trackBarScoreDoiChieu.Value * a + b) * 0.01;
            lblNguongChinhXac.Text = trackBarScoreDoiChieu.Value.ToString() + "%" ;
            lblScoreSS.Text = nguongChinhXac.ToString("0.000");

        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            trackBarScoreDoiChieu.Value = 55;
            nguongChinhXac = (trackBarScoreDoiChieu.Value * a + b) * 0.01;
            lblNguongChinhXac.Text = trackBarScoreDoiChieu.Value.ToString() + "%";
            lblScoreSS.Text = nguongChinhXac.ToString("0.000");

        }
        #endregion

        private void dataGridView_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            // End of edition on each click on column of checkbox
            if (e.ColumnIndex == dataGridView.Columns["ChonColumn"].Index)
            {
                dataGridView.EndEdit();
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataGridView.RowCount > 0 && dataGridView.CurrentRow != null)
                {
                    string id_elastic = dataGridView.CurrentRow.Cells["IDEventFace"].Value.ToString();
                    setColorKhiKichChuot(id_elastic);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void setColorKhiKichChuot(string id_elastic)
        {
            try
            {
                panelKhuonMat1Anh FaceInfoPanel_RED = null;
                foreach (Control control in flpDoiChieu.Controls)
                {
                    if (control is panelKhuonMat1Anh)
                    {
                        //reset màu về Gray
                        ((panelKhuonMat1Anh)control).setColor(Color.Gray);

                        //set màu lên đỏ
                        if (FaceInfoPanel_RED == null && ((panelKhuonMat1Anh)control).Tag.ToString() == id_elastic)
                        {
                            FaceInfoPanel_RED = (panelKhuonMat1Anh)control;
                        }
                    }
                }
                if (FaceInfoPanel_RED != null)
                {
                    FaceInfoPanel_RED.setColor(Color.Red);
                    flpDoiChieu.AutoScrollPosition = new System.Drawing.Point(
                    flpDoiChieu.AutoScrollPosition.X,
                    FaceInfoPanel_RED.Location.Y - flpDoiChieu.AutoScrollPosition.Y);
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }


        #region Chọn ảnh đầu vào & N.Dạng để đối chiếu
        private void btnMoFile_Click(object sender, EventArgs e)
        {
            picKM.Image = null;
            DialogResult dr = openFileDialog.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                // Read the files
                foreach (String file in openFileDialog.FileNames)
                {
                    // Create a PictureBox.
                    try
                    {
                        nhanDangKhuonMatAnhDauVao(file);
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
            }
        }
        
        string currentFileAnh_vector = "";
        private void nhanDangKhuonMatAnhDauVao(string currentFilePath)
        {
            isHienMoi = true;
            AppState.configs.id_FaceInfo_DK_BaoCao = -100;
            AppState.configs.faceImage_tuFileAnh = null;
            AppState.configs.faceID_tuFileAnh = "...";
            flpDangKy.Controls.ClearAndDispose();

            try
            {
                if (File.Exists(currentFilePath))
                {
                    Bitmap bmp = ImageHelper.LoadNoLock(currentFilePath);
                    ImageHelper.SetImage(picFileAnh, new Bitmap(bmp));

                    #region truyền file ra AIBienBac để crop khuôn mặt

                    DateTime ngayGio = DateTime.Now;
                    //// create image folder
                    //// get vehicle & owner image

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
                    ttRequet.input_img_path = Convert.ToBase64String(ByteUntils.GetByteArray(bmp));
                    ttRequet.output_img_path = AppState.configs.GetFolder("AnhFaceSearch") + "\\" + ngayGio.ToString("HHmmss") + "_" + ngayGio.Millisecond + "_BCDoiChieu.jpg";
                    ttRequet.faceAI_mode = 0;
                    ttRequet.save_database = 0;
                    ttRequet.key = AppState.configs.apiFaceKey;
                    request.AddJsonBody(ttRequet);

                    var response = client.Execute(request);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (response.Content != "" && response.Content.Length > 3)
                        {
                            List<ObjectResponseAIFace> ob = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
                            if (ob.Count > 0)
                            {
                                for (int i = 0; i < ob.Count; i++)
                                {
                                    string fileanhxuly = ob[i].face_img_path;
                                    Bitmap bmpCrop1 = AppState.configs.CropImage(bmp, new Rectangle(ob[i].x, ob[i].y, ob[i].w, ob[i].h));
                                    listFileVectors.Add(fileanhxuly + "DacDiemAI");
                                    listAnhDoiTuongCrops.Add(bmpCrop1);
                                }

                                if (listAnhDoiTuongCrops.Count > 1)
                                {
                                    if (listAnhDoiTuongCrops.Count <= 6)
                                    {
                                        //Trường hợp ảnh đầu vào có 2 hay nhiều khuôn mặt thì hiện form để lựa chọn
                                        frmChonAnhKhuonMat frm = new frmChonAnhKhuonMat();
                                        frm.ListAnhKM = listAnhDoiTuongCrops;
                                        if (frm.ShowDialog() == DialogResult.OK)
                                        {
                                            picKM.Image = listAnhDoiTuongCrops[frm.IndexAnhKM];
                                            currentFileAnh_vector = listFileVectors[frm.IndexAnhKM];
                                        }
                                    }
                                    else if (listAnhDoiTuongCrops.Count <= 12)
                                    {
                                        //Trường hợp ảnh đầu vào có 2 hay nhiều khuôn mặt thì hiện form để lựa chọn
                                        frmChonAnhKhuonMat2 frm = new frmChonAnhKhuonMat2();
                                        frm.ListAnhKM = listAnhDoiTuongCrops;
                                        if (frm.ShowDialog() == DialogResult.OK)
                                        {
                                            picKM.Image = listAnhDoiTuongCrops[frm.IndexAnhKM];
                                            currentFileAnh_vector = listFileVectors[frm.IndexAnhKM];
                                        }
                                    }
                                    else
                                    {
                                        //Trường hợp ảnh đầu vào có 2 hay nhiều khuôn mặt thì hiện form để lựa chọn
                                        frmChonAnhKhuonMat3 frm = new frmChonAnhKhuonMat3();
                                        frm.ListAnhKM = listAnhDoiTuongCrops;
                                        if (frm.ShowDialog() == DialogResult.OK)
                                        {
                                            picKM.Image = listAnhDoiTuongCrops[frm.IndexAnhKM];
                                            currentFileAnh_vector = listFileVectors[frm.IndexAnhKM];
                                        }
                                    }
                                }
                                else if (listAnhDoiTuongCrops.Count > 0)
                                {
                                    //Trường hợp ảnh đầu vào có 1 khuôn mặt
                                    picKM.Image = listAnhDoiTuongCrops[0];
                                    currentFileAnh_vector = listFileVectors[0];
                                }
                                else
                                {
                                    //Trường hợp ảnh đầu vào không có khuôn mặt nào
                                    frmMessage frm = new frmMessage();
                                    frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photos are not eligible for registration";
                                    frm.ShowDialog(this);
                                }

                            }
                            else
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photos are not eligible for registration";
                                frm.ShowDialog(this);
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Lỗi service nhận dạng khuôn mặt" : "AI Face service error";
                        frm.ShowDialog(this);
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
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
        #endregion

        #region Chọn từ DSKM đã có để đối chiếu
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
                        string path = "";
                        if (AppState.configs.localReport)
                        {
                            path = frm.nhanVien.FileAnhKhuonMatChinh;
                        }
                        else
                        {
                            path = AppState.configs.ConvertPathImageToNetworkLink(frm.nhanVien.FileAnhKhuonMatChinh, AppState.configs.ipMayChuLuuAnh);
                        }

                        nhanDangKhuonMatTuAnhDoiTuong(path);

                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error(ex.ToString());
                    }
                }
            }



        }

        private void nhanDangKhuonMatTuAnhDoiTuong(string currentFilePath)
        {
            isHienMoi = true;
            AppState.configs.id_FaceInfo_DK_BaoCao = -100;
            AppState.configs.faceImage_tuFileAnh = null;
            AppState.configs.faceID_tuFileAnh = "...";
            flpDangKy.Controls.ClearAndDispose();

            try
            {
                // Hiển ảnh nhân viên lựa chọn lên
                AppState.configs.LoadAnh(currentFilePath, picFileAnh);

                if (picFileAnh.Image != null)
                {
                    Bitmap bmp = new Bitmap(picFileAnh.Image);

                    #region truyền file ra AIBienBac để crop khuôn mặt

                    DateTime ngayGio = DateTime.Now;
                    //// create image folder
                    //// get vehicle & owner image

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
                    ttRequet.input_img_path = Convert.ToBase64String(ByteUntils.GetByteArray(bmp));
                    ttRequet.output_img_path = AppState.configs.GetFolder("AnhFaceSearch") + "\\" + ngayGio.ToString("HHmmss") + "_" + ngayGio.Millisecond + "_BCDoiChieu.jpg";

                    ttRequet.faceAI_mode = 0;
                    ttRequet.save_database = 0;
                    ttRequet.key = AppState.configs.apiFaceKey;
                    request.AddJsonBody(ttRequet);

                    var response = client.Execute(request);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (response.Content != "" && response.Content.Length > 3)
                        {
                            List<ObjectResponseAIFace> ob = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
                            if (ob.Count > 0)
                            {
                                for (int i = 0; i < ob.Count; i++)
                                {
                                    string fileanhxuly = ob[i].face_img_path;
                                    Bitmap bmpCrop1 = AppState.configs.CropImage(bmp, new Rectangle(ob[i].x, ob[i].y, ob[i].w, ob[i].h));
                                    listFileVectors.Add(fileanhxuly + "DacDiemAI");
                                    listAnhDoiTuongCrops.Add(bmpCrop1);
                                }

                                if (listAnhDoiTuongCrops.Count > 1)
                                {
                                    //Trường hợp ảnh đầu vào có 2 hay nhiều khuôn mặt thì hiện form để lựa chọn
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
                                    //Trường hợp ảnh đầu vào có 1 khuôn mặt
                                    picKM.Image = listAnhDoiTuongCrops[0];
                                    currentFileAnh_vector = listFileVectors[0];

                                }
                                else
                                {
                                    //Trường hợp ảnh đầu vào không có khuôn mặt nào
                                    frmMessage frm = new frmMessage();
                                    frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photo are not eligible for registration";
                                    frm.ShowDialog(this);
                                }

                            }
                            else
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photo are not eligible for registration";
                                frm.ShowDialog(this);
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Lỗi service nhận dạng khuôn mặt" : "AI Face service error";
                        frm.ShowDialog(this);
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion


        #region Chế độ phân trang
        private void rebindGridForPageChange()
        {
            // đổ dữ liệu một lượt: tạm tắt tự co dòng/cột trong lúc thêm dòng
            dataGridView.BulkUpdate(rebindGridForPageChangeCore);
        }

        private void rebindGridForPageChangeCore()
        {
            try
            {
                dataGridView.Rows.Clear();
                flpDoiChieu.Controls.ClearAndDispose();
                flpDoiChieu.WrapContents = true;
                flpDoiChieu.AutoScroll = true;
                //Rebinding the Datagridview with data
                int datasourcestartIndex = (currentPage - 1) * pageRows;
                for (int i = datasourcestartIndex; i < datasourcestartIndex + pageRows; i++)
                {
                    if (i >= listKQSoSanhs.Count)
                        break;

                    ObjectResponseFaceSearch ketQuaSoSanh = listKQSoSanhs[i];
      
                    int k = i + 1;

                    DateTime evDateTime = DateTime.ParseExact(ketQuaSoSanh.event_date_time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    double diemSoHienThi = (double)((ketQuaSoSanh.score * 100 - b) / a);
                    if (loaiBaoCao == 0)
                    {

                        if (diemSoHienThi > 99.99)
                        {
                            diemSoHienThi = 99.99;
                        }

                        dataGridView.Rows.Add(k.ToString(), false,
                                            evDateTime.ToString("dd/MM/yyyy HH:mm:ss"),
                                            diemSoHienThi.ToString("n2"),
                                            ketQuaSoSanh.score,
                                            ketQuaSoSanh.event_id,
                                            ketQuaSoSanh.cam_name,
                                            ketQuaSoSanh.ipMayXuLy,
                                            ketQuaSoSanh.face_img_path + "KM.jpg");
                    }

                    string tblTenBang = EventTables.Face;
                   
                    DataTable table = AppState.configs.Repo.Reports.EventByImage(tblTenBang, ketQuaSoSanh.face_img_path.ToString() + "KM.jpg", evDateTime);
                    if (table != null)
                    {
                        int numRows = table.Rows.Count;
                        if (numRows > 0)
                        {
                            DataRow dtr = table.Rows[0];

                            KetQuaObjectAI chiTietKhuonMat = new KetQuaObjectAI();

                            chiTietKhuonMat.LoaiBaoCao = "khuon_mat";
                            chiTietKhuonMat.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                            chiTietKhuonMat.TenCam = dtr["TenCam"].ToString();

                            chiTietKhuonMat.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                            chiTietKhuonMat.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());
                            chiTietKhuonMat.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                            chiTietKhuonMat.TenDoiTuong = dtr["TenNhanVien"].ToString();
                            chiTietKhuonMat.IdDoiTuong = Convert.ToInt32(dtr["IDNhanVien"].ToString());

                            chiTietKhuonMat.PhongBan = dtr["PhongBan"].ToString();
                            chiTietKhuonMat.ChucVu = dtr["ChucVu"].ToString();

                            chiTietKhuonMat.NamSinh = dtr["NamSinh"].ToString();
                            chiTietKhuonMat.VuViec = dtr["VuViec"].ToString();
                            chiTietKhuonMat.BietDanh = dtr["BietDanh"].ToString();
                            chiTietKhuonMat.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                            chiTietKhuonMat.DiaChi = dtr["DiaChi"].ToString();
                            chiTietKhuonMat.Nhom = "";
                            chiTietKhuonMat.GhiChu = dtr["GhiChu"].ToString();
                        
                            //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                            //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                            if (AppState.configs.localReport)
                            {
                                chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                                chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                                chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                                chiTietKhuonMat.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                                chiTietKhuonMat.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                                chiTietKhuonMat.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                            }
                            else
                            {
                                chiTietKhuonMat.FileAnhTrungKhop = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), AppState.configs.ipMayCATP);

                                chiTietKhuonMat.FileAnh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                                chiTietKhuonMat.PathImageAIObj = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                                chiTietKhuonMat.PathImageToanCanh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                                chiTietKhuonMat.PathImageToanCanhVeHinh = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                                chiTietKhuonMat.PathAIDacTinhKM = AppState.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

                            }


                            chiTietKhuonMat.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                            chiTietKhuonMat.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                            chiTietKhuonMat.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                            chiTietKhuonMat.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                            chiTietKhuonMat.ListFaceRecs = dtr["ListRec"].ToString();

                            chiTietKhuonMat.MaKhongMoCua = dtr["MaKhongMoCua"].ToString();

                            if (dtr["IsMoCua"].ToString() != "")
                            {
                                chiTietKhuonMat.IsMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());

                            }

                            chiTietKhuonMat.GioiTinh = dtr["GioiTinh"].ToString();
                            chiTietKhuonMat.Tuoi = Convert.ToInt32(dtr["Tuoi"].ToString());
                            chiTietKhuonMat.CamXuc = dtr["CamXuc"].ToString();
                            chiTietKhuonMat.KhauTrang = dtr["KhauTrang"].ToString();
                            chiTietKhuonMat.DeoKinh = dtr["DeoKinh"].ToString();
                            chiTietKhuonMat.RauRia = dtr["RauRia"].ToString();

                            chiTietKhuonMat.IpMayXuLy = dtr["IPMayXuLy"].ToString();

                            chiTietKhuonMat.RecBienSo = new Rectangle(chiTietKhuonMat.FaceRecX, chiTietKhuonMat.FaceRecY, chiTietKhuonMat.FaceRecWidth, chiTietKhuonMat.FaceRecHeight);
                            chiTietKhuonMat.KinhDo = dtr["KinhDo"].ToString();
                            chiTietKhuonMat.ViDo = dtr["ViDo"].ToString();
                            chiTietKhuonMat.MaSoDiemGS = Convert.ToInt32(dtr["CameraID"].ToString());

                            panelKhuonMat1Anh faceInfoPanel = new panelKhuonMat1Anh(); // Panel hien thi cac doi tuong phat hien
                            faceInfoPanel.ObjectKM = chiTietKhuonMat;
                            faceInfoPanel.setColor(Color.Gray);
                            faceInfoPanel.Tag = ketQuaSoSanh.event_id;


                            flpDoiChieu.Controls.Add(faceInfoPanel);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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

        private void toolStripButton_Click(object sender, EventArgs e)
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

        #endregion


        #region Chức năng Tracking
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
                    for (int i = 0; i < dataGridView.Rows.Count; i++)
                    {
                        bool isChonIn = Convert.ToBoolean(dataGridView.Rows[i].Cells["ChonColumn"].Value.ToString());
                        if (isChonIn)
                        {
                            DoiTuongChonTracking doiTuongChonTracking = new DoiTuongChonTracking();
                            doiTuongChonTracking.loaiBaoCao = 0;

                            string ngayGioString = dataGridView.Rows[i].Cells["DateColumn"].Value.ToString();
                            doiTuongChonTracking.ngaygio = DateTime.ParseExact(ngayGioString, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                       
                            string bangEvent = EventTables.Face;

                            string fileAnh = dataGridView.Rows[i].Cells["FileAnhColumn"].Value.ToString();
                            doiTuongChonTracking.bienSo = dataGridView.Rows[i].Cells["CameraColumn"].Value.ToString();

                            try
                            {

                                DataTable table = AppState.configs.Repo.Reports.EventByImage(EventTables.Face, fileAnh);

                                if (table != null)
                                {
                                    int numRows = table.Rows.Count;
                                    if (numRows > 0)
                                    {
                                        try
                                        {
                                            DataRow dtr = table.Rows[0];
                                            doiTuongChonTracking.idEvent = Convert.ToInt64(dtr["ID"].ToString());
                                            string ipMayXuLy = dtr["IPMayXuLy"].ToString();
                                            string fileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString() + "KM.jpg";
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = fileAnhTrungKhop;
                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhTrungKhop = AppState.configs.layLinkAnh(fileAnhTrungKhop, ipMayXuLy);

                                            }

                                            string fileAnhGoc = dtr["FileAnhGoc"].ToString();
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhGoc = fileAnhGoc;
                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhGoc = AppState.configs.layLinkAnh(fileAnhGoc, ipMayXuLy);
                                            }
                                            if (AppState.configs.localReport)
                                            {
                                                doiTuongChonTracking.fileAnhKM = fileAnh + "KM.jpg";
                                            }
                                            else
                                            {
                                                doiTuongChonTracking.fileAnhKM = AppState.configs.layLinkAnh(fileAnh + "KM.jpg", ipMayXuLy);
                                            }

                                            string kinhDoString = dtr["KinhDo"].ToString();
                                            if (kinhDoString != "")
                                            {
                                                double kinhDoDouble = 0;
                                                double.TryParse(kinhDoString, out kinhDoDouble);
                                                doiTuongChonTracking.kinhdo = kinhDoDouble;
                                            }
                                            string viDoString = dtr["ViDo"].ToString();
                                            if (viDoString != "")
                                            {
                                                double viDoDouble = 0;
                                                double.TryParse(viDoString, out viDoDouble);
                                                doiTuongChonTracking.vido = viDoDouble;
                                            }

                                            doiTuongChonTracking.tenbang = bangEvent;
                                            doiTuongChonTracking.vitri = dtr["LaneLocation"].ToString();

                                            doiTuongChonTrackings.Add(doiTuongChonTracking);


                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show(ex.ToString());
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                                Configuration.logger.Error(ex.ToString());
                            }
                        }
                    }

                    if (doiTuongChonTrackings.Count > 0)
                    {
                        //xắp xếp lại theo ngày giờ
                        doiTuongChonTrackings = doiTuongChonTrackings.OrderBy(o => (o.ngaygio)).ToList();

                        frmBaoCaoVuViecTracking2 frm = new frmBaoCaoVuViecTracking2();
                        frm.ListDoiTuongChonTrackings = doiTuongChonTrackings;
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Thông tin đối tượng tracking không đủ" : "Insufficient tracking object information";
                        frm.ShowDialog(this);
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                    frm.ShowDialog(this);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        private void label6_Click(object sender, EventArgs e)
        {
            if (lblScoreSS.Visible == true)
            {
                lblScoreSS.Visible = false;
            }
            else if (lblScoreSS.Visible == false) 
            {
                lblScoreSS.Visible = true;
            }
        }

        private void lblScoreSS_Click(object sender, EventArgs e)
        {

        }
    }
}
