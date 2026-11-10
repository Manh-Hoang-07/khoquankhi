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
using System.Diagnostics;
using Xabe.FFmpeg;
using System.Net;
using System.Threading;
using System.Collections;
using Renci.SshNet;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmPhanTichVideo2 : Form
    {

        public frmPhanTichVideo2()
        {
            InitializeComponent();

        }
        // Full screen
        private void FullScreen()
        {
            //flpDoiChieu.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Win32.SetWinFullScreen(this.Handle, 0, 0);


        }
        //phuong trinh duong thang ap dung cho thanh truong phan tram chinh xac
        //y = ax+b
        //thanh truot 1-99 tuong ung nguong 45-90
        double a = (double)(MainForm.configs.nguongScoreCaoNhat * 100 - MainForm.configs.nguongScoreThapNhat * 100) / (99 - 1);
        double b = 0;
        private void frmEventList_Load(object sender, EventArgs e)
        {            
            b = MainForm.configs.nguongScoreThapNhat * 100 - 1 * a;

            FullScreen();

            dataGridView1.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            trackBar1_MouseUp(null, null);

            if (MainForm.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
                }
            }
            cbxNhom.SelectedIndex = 0;

            //ket noi SFTP Server
            connectSFTP_Server();
        }

        private void connectSFTP_Server()
        {
            try
            {

                sftp = new SftpClient(HostSFTP, PortSFTP, UsernameSFTP, PasswordSFTP);
                sftp.Connect();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        string currentTenfile = "";
        public async Task<List<string>> ExtractNthFrameTest(string fileVideo, int frameNo, int indexRow)
        {
            DateTime timestart = DateTime.Now;
            //IConversion UseHardwareAcceleration(HardwareAccelerator hardwareAccelerator, VideoCodec decoder, VideoCodec encoder, int device = 0);
            string tenfile = Path.GetFileName(fileVideo);
            //currentTenfile = tenfile.Substring(0, tenfile.Length - 4);
            tenfile = tenfile.Replace(" ", "_");
            tenfile = tenfile.Replace("!", "_");
            tenfile = tenfile.Replace("@", "_");
            tenfile = tenfile.Replace("#", "_");
            tenfile = tenfile.Replace("$", "_");
            tenfile = tenfile.Replace("%", "_");
            tenfile = tenfile.Replace("&", "_");
            tenfile = tenfile.Replace("(", "_");
            tenfile = tenfile.Replace(")", "_");

            currentTenfile = tenfile;

            lblTenFile.Text = "Tên file: " + tenfile;
            //Stopwatch st = new Stopwatch();
            //st.Start();
            //C:\DuLieuAnh\2021_Thang_09\29_09_2021
            string tenFolder = DateTime.Now.ToString("HH_mm_sss_fff");
            MainForm.configs.CreateImageFolderC(tenFolder);

            var tempPath = "C:\\DuLieuAnh\\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + "\\" + DateTime.Now.ToString("dd_MM_yyyy") + "\\" + tenFolder;

            Func<string, string> outputBuilder = (number) => { return Path.Combine(tempPath, tenfile + number + ".jpg"); };
            IMediaInfo info = await FFmpeg.GetMediaInfo(fileVideo);
            IVideoStream videoStream = info.VideoStreams.First().SetCodec(VideoCodec.png);

            IConversionResult conversionResult = await FFmpeg.Conversions.New()
                                                                 .AddStream(videoStream)
                                                                 .ExtractEveryNthFrame(frameNo, outputBuilder)
                                                                 .Start();

            int outputFilesCount = Directory.EnumerateFiles(tempPath).Count();
            int dodai = outputFilesCount.ToString().Length;
            //st.Stop();
            double deltatime = (DateTime.Now - timestart).TotalSeconds;
            lblThoiGian.Text = "Thời gian trích xuất ảnh từ Video " + (int)deltatime + " (giây)";
            dataGridView1.Rows[indexRow].Cells["TGTrichXuatHinhAnhColumn"].Value = (int)deltatime + " giây";
            List<string> listFileAnhs = new List<string>();
            for (int i = 0; i < outputFilesCount; i++)
            {
                string stt = "";
                if (i + 1 >= 1000)
                {
                    stt = (i + 1).ToString("D" + dodai.ToString());
                }
                else
                    stt = (i + 1).ToString("D3");

                listFileAnhs.Add(tempPath + "\\" + tenfile + "_" + stt + ".jpg");
            }
            return listFileAnhs;


        }

        List<string>[] listFileAnhChiaNhos = null;


        DateTime time1 = DateTime.Now;
        private async void btnMoVideo_Click(object sender, EventArgs e)
        {
            try
            {                
                dataGridView1.Rows.Clear();

                currentTenfile = "";
                lblKetQua.Text = "...";
                lblKetQua.Visible = false;
                btnXemChiTiet.Visible = false;

                listDoiChieuOK = new List<long>();
                listDoiChieuOK_CB = new List<long>();

                listFileAnhChiaNhos = null;
        
                DialogResult dr = openFileDialog.ShowDialog();
                if (dr == System.Windows.Forms.DialogResult.OK)
                {
                    for (int i = 0; i < openFileDialog.FileNames.Count(); i++)
                    {
                        string tenfileFull = openFileDialog.FileNames[i];
                        string tenfile = Path.GetFileName(tenfileFull);
                        //currentTenfile = tenfile.Substring(0, tenfile.Length - 4);

                        dataGridView1.Rows.Add(i + 1, tenfile, "", "", "", "", "", "", "", "", tenfileFull, "chi tiết", DateTime.Now.ToString(), DateTime.Now.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        public List<T>[] Partition<T>(List<T> list, int totalPartitions)
        {
            if (list == null)
                throw new ArgumentNullException("list");

            if (totalPartitions < 1)
                throw new ArgumentOutOfRangeException("totalPartitions");

            List<T>[] partitions = new List<T>[totalPartitions];

            int maxSize = (int)Math.Ceiling(list.Count / (double)totalPartitions);
            int k = 0;

            for (int i = 0; i < partitions.Length; i++)
            {
                partitions[i] = new List<T>();
                for (int j = k; j < k + maxSize; j++)
                {
                    if (j >= list.Count)
                        break;
                    partitions[i].Add(list[j]);
                }
                k += maxSize;
            }

            return partitions;
        }

        Queue listkmtds = new Queue();
        private void khuonMatWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker1.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[0].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[0][0];
                        listFileAnhChiaNhos[0].RemoveAt(0);
              
                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(0, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void timerKM1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (listFileAnhChiaNhos != null)
                {

                    if (!khuonMatWorker1.IsBusy)
                    {
                        khuonMatWorker1.RunWorkerAsync();
                    }
                    if (!khuonMatWorker2.IsBusy)
                    {
                        khuonMatWorker2.RunWorkerAsync();
                    }
                    if (!khuonMatWorker3.IsBusy)
                    {
                        khuonMatWorker3.RunWorkerAsync();
                    }
                    if (!khuonMatWorker4.IsBusy)
                    {
                        khuonMatWorker4.RunWorkerAsync();
                    }
                    if (!khuonMatWorker5.IsBusy)
                    {
                        khuonMatWorker5.RunWorkerAsync();
                    }
                    if (!khuonMatWorker6.IsBusy)
                    {
                        khuonMatWorker6.RunWorkerAsync();
                    }
                    if (!khuonMatWorker7.IsBusy)
                    {
                        khuonMatWorker7.RunWorkerAsync();
                    }
                    if (!khuonMatWorker8.IsBusy)
                    {
                        khuonMatWorker8.RunWorkerAsync();
                    }
                    if (!khuonMatWorker9.IsBusy)
                    {
                        khuonMatWorker9.RunWorkerAsync();
                    }
                    if (!khuonMatWorker10.IsBusy)
                    {
                        khuonMatWorker10.RunWorkerAsync();
                    }


                    int count = 0;
                    count += listFileAnhChiaNhos[0].Count;
                    count += listFileAnhChiaNhos[1].Count;
                    count += listFileAnhChiaNhos[2].Count;
                    count += listFileAnhChiaNhos[3].Count;
                    count += listFileAnhChiaNhos[4].Count;
                    count += listFileAnhChiaNhos[5].Count;
                    count += listFileAnhChiaNhos[6].Count;
                    count += listFileAnhChiaNhos[7].Count;
                    count += listFileAnhChiaNhos[8].Count;
                    count += listFileAnhChiaNhos[9].Count;


                    if (count == 0 && listkmtds.Count == 0)
                    {
                        try
                        {
                            lblKetQua.Visible = true;
                            btnXemChiTiet.Visible = true;
                            picLoading.Visible = false;

                            timerKM1.Stop();

                            DateTime time2 = DateTime.Now;
                            if (listDoiChieuOK.Count > 0)
                            {
                                lblKetQua.Text = "Tổng thời gian: " + (time2 - time1).TotalSeconds.ToString() + " giây; Trùng khớp " + listDoiChieuOK.Count.ToString() + " người (cảnh báo " + listDoiChieuOK_CB.Count.ToString() + " người)";
                            
                            }

                            dataGridView1.Rows[currentIndexRow].Cells["TGNhanDangKhuonMatColumn"].Value = (int)((time2 - time1).TotalSeconds) + " giây";
                            dataGridView1.Rows[currentIndexRow].Cells["GiongKMDaDangKyColumn"].Value = "Trùng khớp " + listDoiChieuOK.Count.ToString() + " người (cảnh báo " + listDoiChieuOK_CB.Count.ToString() + " người)";
                            if (danhsachTenDoiChieuOK.Length > 2)
                                danhsachTenDoiChieuOK = danhsachTenDoiChieuOK.Substring(2);
                            if (danhsachTenDoiChieuOK_CB.Length > 2)
                                danhsachTenDoiChieuOK_CB = danhsachTenDoiChieuOK_CB.Substring(2);

                            string chitiethoten = danhsachTenDoiChieuOK;
                            if (danhsachTenDoiChieuOK_CB != "")
                                chitiethoten = chitiethoten + " (Cảnh báo: " + danhsachTenDoiChieuOK_CB + ")";

                            dataGridView1.Rows[currentIndexRow].Cells["ChiTietHoTenColumn"].Value = chitiethoten;
                            isDangChayXuLy = false;
                            dataGridView1.Rows[currentIndexRow].Cells["DateTimeStopColumn"].Value = DateTime.Now.AddSeconds(5).ToString();
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }

                    }

                    label1.Text = listFileAnhChiaNhos[0].Count.ToString();
                    label2.Text = listFileAnhChiaNhos[1].Count.ToString();
                    label3.Text = listFileAnhChiaNhos[2].Count.ToString();
                    label4.Text = listFileAnhChiaNhos[3].Count.ToString();
                    label5.Text = listFileAnhChiaNhos[4].Count.ToString();
                    label6.Text = listFileAnhChiaNhos[5].Count.ToString();
                    label7.Text = listFileAnhChiaNhos[6].Count.ToString();
                    label8.Text = listFileAnhChiaNhos[7].Count.ToString();
                    label9.Text = listFileAnhChiaNhos[8].Count.ToString();
                    label10.Text = listFileAnhChiaNhos[9].Count.ToString();
                    label11.Text = listkmtds.Count.ToString();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void khuonMatWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
      
        }

        private void khuonMatWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker2.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[1].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[1][0];
                        listFileAnhChiaNhos[1].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(1, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker3_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker3.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[2].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[2][0];
                        listFileAnhChiaNhos[2].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(2, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker4_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker4.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[3].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[3][0];
                        listFileAnhChiaNhos[3].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(3, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker5_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker5.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[4].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[4][0];
                        listFileAnhChiaNhos[4].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(4, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker6_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker6.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[5].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[5][0];
                        listFileAnhChiaNhos[5].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(5, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker7_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker7.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[6].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[6][0];
                        listFileAnhChiaNhos[6].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(6, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker8_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker8.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[7].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[7][0];
                        listFileAnhChiaNhos[7].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(7, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker9_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker9.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[8].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[8][0];
                        listFileAnhChiaNhos[8].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(8, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        private void khuonMatWorker10_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!khuonMatWorker10.CancellationPending)
            {
                try
                {
                    while (listFileAnhChiaNhos[9].Count > 0)
                    {
                        string fileAnh = listFileAnhChiaNhos[9][0];
                        listFileAnhChiaNhos[9].RemoveAt(0);

                        if (File.Exists(fileAnh))
                        {
                            nhanDangKhuonMat(9, fileAnh, currentTenfile, nguongChinhXac, nguongChonTrackbarDoiChieu, a, b);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Configuration.logger.Error(ex.ToString());
                }
            }
        }

        List<Int64> listDoiChieuOK = new List<long>();
        List<Int64> listDoiChieuOK_CB = new List<long>();

        string danhsachTenDoiChieuOK = "";
        string danhsachTenDoiChieuOK_CB = "";

        private void nhanDangKhuonMat(int index, string fileAnh, string currentTenFile, double nguongChinhXac, int nguongChonTrackbarDoiChieu, double ptdt_a, double ptdt_b)
        {
            //try
            //{
            //    KhuonMatTuDong kmtd = new KhuonMatTuDong();

            //    kmtd.index = index;
            //    kmtd.fileAnhAI = fileAnh;

            //    string diaChiAPI = "http://" + MainForm.configs.apiFaceIP + ":" + MainForm.configs.apiFacePort.ToString();
            //    var client = new RestSharp.RestClient(diaChiAPI);

            //    client.Timeout = 60000;
            //    var request = new RestSharp.RestRequest
            //    {
            //        Resource = "/NhanDangKhuonMatAI" + index.ToString(),
            //        Method = RestSharp.Method.POST
            //    };
            //    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
            //    //request.RequestFormat = DataFormat.Json;
            //    string tencam = currentTenFile;
            //    string diaDiem = "";
            //    double scorelimit = nguongChinhXac;

            //    ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
            //    ttRequet.input_img_path = fileAnh;
            //    ttRequet.output_img_path = fileAnh;

            //    ttRequet.cam_name = tencam;
            //    ttRequet.cam_location = diaDiem;
            //    ttRequet.cam_group_name = "";
            //    ttRequet.max_result = 1;
            //    ttRequet.min_score = scorelimit;

            //    ttRequet.faceAI_mode = 1;
            //    ttRequet.save_database = 1;
            //    request.AddJsonBody(ttRequet);

            //    var response = client.Execute(request);

            //    if (response.StatusCode == HttpStatusCode.OK)
            //    {
            //        string tenBangEvent = "tblEvent_" + kmtd.ngayGio.ToString("yyyy_MM");

            //        //Configuration.logger.Info(response.Content);
            //        //List<ToaDo> listToaDo = JsonConvert.DeserializeObject<List<ToaDo>>(retStr);
            //        List<ObjectResponseAIFace> listToaDo = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);

            //        if (listToaDo.Count > 0)
            //        {
            //            string listRecSQL = "";
            //            List<Rectangle> listRecs = new List<Rectangle>();
            //            string ChiTietJsonLuuSQL = "";
            //            List<ObjectChiTietJson> listChiTietJson = new List<ObjectChiTietJson>();
            //            for (int i = 0; i < listToaDo.Count; i++)
            //            {
            //                ObjectChiTietJson objectChiTietJson = new ObjectChiTietJson();

            //                int x_ = (listToaDo[i].x);
            //                int y_ = (listToaDo[i].y);
            //                int w_ = (listToaDo[i].w);
            //                int h_ = (listToaDo[i].h);
            //                objectChiTietJson.facex = x_;
            //                objectChiTietJson.facey = y_;
            //                objectChiTietJson.facew = w_;
            //                objectChiTietJson.faceh = h_;
            //                objectChiTietJson.scoreDetect = listToaDo[i].detection_score;
            //                objectChiTietJson.gioitinh = listToaDo[i].sex;
            //                objectChiTietJson.tuoi = listToaDo[i].age;

            //                Rectangle rec = new Rectangle(x_, y_, w_, h_);
            //                listRecs.Add(rec);

            //                if (listToaDo[i].identificationResults.Count > 0)
            //                {
            //                    IdentificationResult identificationResult = listToaDo[i].identificationResults[0];
            //                    Int64 face_id = -1;
            //                    Int64.TryParse(identificationResult.face_id, out face_id);
            //                    objectChiTietJson.idNhanVien = face_id;
            //                    objectChiTietJson.tenNhanvien = identificationResult.face_name;

            //                    objectChiTietJson.scoreDoiChieu = identificationResult.recognition_score;

            //                    //bieuhieu = "";
            //                    //chungtoc = "";
            //                    //khautrang = "";
            //                    //deokinh = "";
            //                    //giamao = false;
            //                }

            //                listChiTietJson.Add(objectChiTietJson);

            //            }
            //            if (listRecs.Count > 0)
            //                listRecSQL = JsonConvert.SerializeObject(listRecs, Newtonsoft.Json.Formatting.Indented);
            //            if (listChiTietJson.Count > 0)
            //                ChiTietJsonLuuSQL = JsonConvert.SerializeObject(listChiTietJson, Newtonsoft.Json.Formatting.Indented);

            //            for (int i = 0; i < listToaDo.Count; i++)
            //            {
            //                int x_ = (listToaDo[i].x);
            //                int y_ = (listToaDo[i].y);
            //                int w_ = (listToaDo[i].w);
            //                int h_ = (listToaDo[i].h);
            //                string fileAnhKM = listToaDo[i].face_img_path;
            //                double scoreDetectFace = listToaDo[i].detection_score;
            //                double scoreNhanDang = 0;
            //                string gioitinh = listToaDo[i].sex;
            //                int tuoi = listToaDo[i].age;
            //                bool isMatTrucDien = false;
            //                bool isTiepTuc = true;

            //                //lưu vào SQL 
            //                bool isDoiChieuThanhCong = false;
            //                Int64 idNhanVien = -1;
            //                string tenNhanVien = "";
            //                string diaChi = "";
            //                string masoNhanVien = "";
            //                string phongBan = "";
            //                string chucVu = "";
            //                string fileAnhKhuonMatChinh = "";
            //                string fileAnhTrungKhop = "";

            //                bool isSuKienLienKet = false;
            //                bool isNhanVienBiKhoa = false;
            //                bool isMoCua = false;
            //                string maKhongMoCua = "";
            //                bool isGiaMao = false;

            //                string namSinh = "";
            //                string bietDanh = "";
            //                string vuViec = "";
            //                string donViCanCanhBao = "";

            //                string tenNhom_NhanVien = "";

            //                if (listToaDo[i].identificationResults.Count > 0)
            //                {
            //                    IdentificationResult identificationResult = listToaDo[i].identificationResults[0];

            //                    Int64.TryParse(identificationResult.face_id, out idNhanVien);
            //                    if (idNhanVien > -1)
            //                    {
            //                        NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
            //                        if (nhanVien != null)
            //                        {
            //                            isDoiChieuThanhCong = true;
            //                            kmtd.diemDoiChieu = identificationResult.recognition_score;
            //                            scoreNhanDang = identificationResult.recognition_score;
            //                            fileAnhTrungKhop = identificationResult.reg_img_path;
            //                            tenNhom_NhanVien = nhanVien.Nhom;
            //                            isNhanVienBiKhoa = nhanVien.IsKhoaNhanVien;
            //                            tenNhanVien = nhanVien.HoTen;
            //                            diaChi = nhanVien.DiaChi;
            //                            masoNhanVien = nhanVien.MaSoNhanVien;
            //                            phongBan = nhanVien.PhongBan;
            //                            chucVu = nhanVien.ChucVu;
            //                            fileAnhKhuonMatChinh = nhanVien.FileAnhKhuonMatChinh;
            //                            namSinh = nhanVien.NamSinh;
            //                            bietDanh = nhanVien.BietDanh;
            //                            vuViec = nhanVien.VuViec;
            //                            donViCanCanhBao = nhanVien.DonViCanCanhBao;


            //                            ////kiểm tra lại với điểm đối chiếu của từng nhân viên
            //                            //if (nhanVien.NguongChonTrackbarDoiChieu > 0)
            //                            //{
            //                            //    nguongChonTrackbarDoiChieu = nhanVien.NguongChonTrackbarDoiChieu;
            //                            //    scorelimit = (nguongChonTrackbarDoiChieu * configs.ptdt_a + configs.ptdt_b) * 0.01;

            //                            //    if (kmtd.diemDoiChieu < scorelimit)
            //                            //    {
            //                            //        isDoiChieuThanhCong = false;
            //                            //        kmtd.isDoiChieuThanhCong = false;
            //                            //        idNhanVien = -1;
            //                            //        kmtd.idNhanVienDoiChieu = -1;

            //                            //        kmtd.diemDoiChieu = identificationResult.recognition_score;
            //                            //        tenNhom_NhanVien = "";
            //                            //        isNhanVienBiKhoa = false;
            //                            //        tenNhanVien = "";
            //                            //        diaChi = "";
            //                            //        masoNhanVien = "";
            //                            //        phongBan = "";
            //                            //        chucVu = "";
            //                            //        fileAnhKhuonMatChinh = "";
            //                            //        namSinh = "";
            //                            //        bietDanh = "";
            //                            //        vuViec = "";
            //                            //        donViCanCanhBao = "";
            //                            //    }
            //                            //}
            //                        }
            //                        else
            //                        {
            //                            isDoiChieuThanhCong = false;
            //                            kmtd.isDoiChieuThanhCong = false;
            //                            idNhanVien = -1;
            //                            kmtd.idNhanVienDoiChieu = -1;
            //                        }
            //                    }
            //                }

            //                string ghiChuSQL = "";

            //                double diemSoHienThi = 0;
            //                if (scoreNhanDang > 0)
            //                {
            //                    diemSoHienThi = (double)((scoreNhanDang * 100 - ptdt_b) / ptdt_a);
            //                    if (diemSoHienThi > 99)
            //                        diemSoHienThi = 99;
            //                }

            //                if (isDoiChieuThanhCong && idNhanVien > -1 && tenNhanVien != "")
            //                {
            //                    isMoCua = true;

            //                    //kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
            //                    if (tenNhomCanhBao != "" && tenNhomCanhBao != "TẤT CẢ")
            //                    {
            //                        if (tenNhom_NhanVien != tenNhomCanhBao)
            //                        {
            //                            Console.WriteLine("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");

            //                            isMoCua = false;
            //                            //maKhongMoCua = "Đối tượng không có trong nhóm cảnh báo của camera";
            //                            maKhongMoCua = "101";
            //                        }
            //                    }
            //                }


            //                int gateID = -1;
            //                int cameraID = -1;
            //                string commandString = "insert into " + tenBangEvent + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, FaceRecX, FaceRecY, FaceRecWidth, FaceRecHeight, GioiTinh, Tuoi, ListRec, IsDoiChieuThanhCong, IDNhanVien, TenNhanVien, DiaChi, MaSoNhanVien, PhongBan, ChucVu, FileAnhKhuonMatChinh, FileAnhTrungKhop, GhiChu, DiemDoiChieu, DiemDoiChieuHienThi, DiemDoiChieuGH, NguongChonTrackbarDoiChieu, ScoreNhoNhatSetting, ScoreLonNhatSetting, isSuKienLienKet, IsKhoaNhanVien, IsMoCua, MaKhongMoCua, ConfidenceDetect, ChiTietJson, TenCam, NamSinh, BietDanh, VuViec, DonViCanCanhBao, IsMatTrucDien, GateID, LaneLocation, CameraID, IsXuLyVideo) values ('" + kmtd.ngayGio + "', " + kmtd.index + ", N'" + kmtd.fileAnhAI + "', N'" + fileAnhKM + "', " + x_ + ", " + y_ + ", " + w_ + ", " + h_ + ", '" + gioitinh + "', " + tuoi + ", N'" + listRecSQL + "', '" + isDoiChieuThanhCong + "', " + idNhanVien + ", N'" + tenNhanVien + "', N'" + diaChi + "', N'" + masoNhanVien + "', N'" + phongBan + "', N'" + chucVu + "', N'" + fileAnhKhuonMatChinh + "', N'" + fileAnhTrungKhop + "', N'" + ghiChuSQL + "', " + scoreNhanDang + ", " + diemSoHienThi + ", " + scorelimit + ", " + nguongChonTrackbarDoiChieu + ", " + MainForm.configs.nguongScoreThapNhat + ", " + MainForm.configs.nguongScoreCaoNhat + ", '" + isSuKienLienKet + "', '" + isNhanVienBiKhoa + "', '" + isMoCua + "', '" + maKhongMoCua + "', " + scoreDetectFace + ", N'" + ChiTietJsonLuuSQL + "', N'" + tencam + "', N'" + namSinh + "', N'" + bietDanh + "', N'" + vuViec + "', N'" + donViCanCanhBao + "', '" + isMatTrucDien + "', " + gateID + ", N'" + diaDiem + "', " + cameraID + ", '1')";


            //                //object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");
            //                //if (ob != null)
            //                if (MainForm.configs.ExecuteCommand(commandString))
            //                {
            //                    if (idNhanVien >= 0 && !listDoiChieuOK.Contains(idNhanVien))
            //                    {
            //                        listDoiChieuOK.Add(idNhanVien);
            //                        danhsachTenDoiChieuOK += "; " + tenNhanVien;
            //                        if (isMoCua && maKhongMoCua != "101")
            //                        {
            //                            listDoiChieuOK_CB.Add(idNhanVien);
            //                            danhsachTenDoiChieuOK_CB += "; " + tenNhanVien;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    //else fileToDelete.Enqueue(fileAnh);

            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void SendVectorCanDoiChieuElastic(string fileDacDiemAI, ref Int64 idNhanVien, ref float scoreCosin, ref string fileAnhTrungKhop)
        {
            try
            {
                //string diaChi = "http://" + Configuration.IPMayChu + ":5500/api/";
                string diaChi = "http://" + Configuration.IPMayChu + ":8080/";

                var client = new RestSharp.RestClient(diaChi);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/faceSearchDoiTuongDangKy0",
                    Method = RestSharp.Method.POST
                };
                //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                //request.RequestFormat = DataFormat.Json;

                ThongTinRequest ttRequet = new ThongTinRequest();
                ttRequet.filevector = fileDacDiemAI;
                //ttRequet.countlimit = MainForm.configs.ghKetQuaTrongElasticSearch;
                ttRequet.countlimit = 1;
                ttRequet.tenbang = "tbldoituong";
                ttRequet.isghthoigian = false;
                //ttRequet.datefrom = dateFrom.ToString("yyyy-MM-dd HH:mm:ss");
                //ttRequet.dateto = dateTo.ToString("yyyy-MM-dd HH:mm:ss");
                ttRequet.scorelimit = nguongChinhXac;
        
                request.AddJsonBody(ttRequet);

                var response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    List<ObjectKetQuaSSVector> listObjectAIReturn = JsonConvert.DeserializeObject<List<ObjectKetQuaSSVector>>(response.Content);
                   
                    if (listObjectAIReturn != null && listObjectAIReturn.Count > 0)
                    {
                        //MessageBox.Show(response.Content);
                        ObjectKetQuaSSVector objectKetQuaSSVector = listObjectAIReturn[0];
                        scoreCosin = objectKetQuaSSVector.cosine_similarity;
                        //scoreEucli = objectKetQuaSSVector.eucli_similarity;
                        fileAnhTrungKhop = objectKetQuaSSVector.fileAnh;
                        idNhanVien = objectKetQuaSSVector.idNhanVien;
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());

            }
        }

        private void XuLyNhanDangWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //try
            //{
            //    lblKetQua.Visible = true;
            //    btnXemChiTiet.Visible = true;
            //    picLoading.Visible = false;
            //    timerKM1.Stop();

            //    if(listDoiChieuOK.Count > 0)
            //    {
            //        lblKetQua.Text = "Trùng khớp " + listDoiChieuOK.Count.ToString() + " người";
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}

        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            frmBCKhuonMatAnh frm = new frmBCKhuonMatAnh();
            frm.isTimDuLieuXuLyVideo = true;

            frm.ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (listFileAnhChiaNhos != null)
            {
                
            }
        }

        int currentIndexRow = 0;
        bool isDangChayXuLy = false;
        string tenNhomCanhBao = "TẤT CẢ";
        private async void btnStart_Click(object sender, EventArgs e)
        {
            danhsachTenDoiChieuOK = "";
            danhsachTenDoiChieuOK_CB = "";
            listDoiChieuOK.Clear();
            listDoiChieuOK_CB.Clear();

            tenNhomCanhBao = cbxNhom.Text;
            if (dataGridView1.Rows.Count > 0)
            {
                bool isDaChayXuLy = false;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    DataGridViewRow row = dataGridView1.Rows[i];
                    if (row.Cells["TGNhanDangKhuonMatColumn"].Value.ToString() != "")
                    {
                        isDaChayXuLy = true;
                        break;
                    }
                }
                if (isDaChayXuLy)
                {
                    frmQuestion frm = new frmQuestion();
                    frm.Message = "Bạn muốn chạy tiếp hay chạy lại từ đầu";
                    frm.ButtonOkText = "Chạy tiếp";
                    frm.ButtonOkText = "Chạy từ đầu";
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        //chay lai tu dau
                        for (int i = 0; i < dataGridView1.Rows.Count; i++)
                        {
                            dataGridView1.Rows[i].Cells["DoDaiFileVideoColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["DoPhanGiaiColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["SoFPSColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["TGTrichXuatHinhAnhColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["TGNhanDangKhuonMatColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["KhuonMatPhatHienColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["GiongKMDaDangKyColumn"].Value = "";
                            dataGridView1.Rows[i].Cells["ChiTietHoTenColumn"].Value = "";
                        }
                    }
                    else
                    {
                        
                    }
                }

                timerStart.Start();
                timerStart_Tick(null, null);                
            }
        }

        private async void timerStart_Tick(object sender, EventArgs e)
        {
            try
            {
                
                if (!isDangChayXuLy)
                {
                    danhsachTenDoiChieuOK = "";

                    currentIndexRow = -1;
                    int count = 0;
                    for (int j = 0; j < dataGridView1.Rows.Count; j++)
                    {
                        //set cac dong mau trang
                        dataGridView1.Rows[j].DefaultCellStyle.BackColor = Color.White;
                        if (dataGridView1.Rows[j].Cells["TGNhanDangKhuonMatColumn"].Value.ToString() != "")
                            count++;
                        else
                        {
                            //tim currentIndexRow chua xu ly
                            if (currentIndexRow == -1)
                            {
                                currentIndexRow = j;
                                dataGridView1.Rows[j].DefaultCellStyle.BackColor = Color.Green;
                                dataGridView1.Rows[j].Cells["DateTimeStartColumn"].Value = DateTime.Now.ToString();
                            }
                        }
                    }

                    if (count == dataGridView1.Rows.Count || isClickDung)
                    {
                        timerStart.Stop();
                        picLoadingDataGridView.Visible = false;
                        panelXuLy.Visible = false;
                        isClickDung = false;
                    }
                    else if (currentIndexRow > -1)
                    {
                        picLoadingDataGridView.Visible = true;
                        panelXuLy.Visible = true;
                        //DataGridViewRow row = dataGridView1.Rows[currentIndexRow];
                        //row.DefaultCellStyle.BackColor = Color.Green;

                        isDangChayXuLy = true;

                        currentTenfile = "";
                        lblKetQua.Text = "...";
                        lblKetQua.Visible = false;
                        btnXemChiTiet.Visible = false;

                        listDoiChieuOK = new List<long>();
                        listDoiChieuOK_CB = new List<long>();

                        listFileAnhChiaNhos = null;           

                        DataGridViewRow row = dataGridView1.Rows[currentIndexRow];
                        string inputVideoPath = row.Cells["TenFileFullColumn"].Value.ToString();
                        double fps = 1;

                        var mediaInfo = await FFmpeg.GetMediaInfo(inputVideoPath);
                        row.Cells["DoDaiFileVideoColumn"].Value = mediaInfo.Duration.ToString();

                        foreach (var item in mediaInfo.VideoStreams)
                        {
                            //MessageBox.Show(item.Height.ToString() + " " + item.Width.ToString() + " fps " + item.Framerate.ToString());
                            row.Cells["DoPhanGiaiColumn"].Value = item.Width.ToString() + " x " + item.Height.ToString();
                            row.Cells["SoFPSColumn"].Value = item.Framerate.ToString();
                            fps = item.Framerate;
                            break;
                        }

                        int frameNo = (int)(fps / 3);
                        List<string> listFileAnhs = await ExtractNthFrameTest(inputVideoPath, frameNo, currentIndexRow);

                        if (listFileAnhs.Count > 0)
                        {

                            time1 = DateTime.Now;

                            danhsachTenDoiChieuOK = "";
                            danhsachTenDoiChieuOK_CB = "";
                            listDoiChieuOK.Clear();
                            listDoiChieuOK_CB.Clear();

                            picLoading.Visible = true;
                            //int count = listFileAnhs.Count / 10;
                            //int gioiHan = 10;
                            listFileAnhChiaNhos = Partition<string>(listFileAnhs, 10);
                            timerKM1.Start();
                        }
                    }

                    
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        bool isClickDung = false;
        private void button1_Click(object sender, EventArgs e)
        {
            isClickDung = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var senderGrid = (DataGridView)sender;

                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                    e.RowIndex >= 0)
                {
                    //TODO - Button Clicked - Execute Code Here
                    frmBCKhuonMatAnh frm = new frmBCKhuonMatAnh();
                    frm.isTimDuLieuXuLyVideo = true;
                    frm.DateTimeFrom = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["DateTimeStartColumn"].Value.ToString());
                    frm.DateTimeTo = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["DateTimeStopColumn"].Value.ToString());
                    string tenfile = dataGridView1.Rows[e.RowIndex].Cells["TenFileColumn"].Value.ToString();
                    tenfile = tenfile.Replace(" ", "_");
                    tenfile = tenfile.Replace("!", "_");
                    tenfile = tenfile.Replace("@", "_");
                    tenfile = tenfile.Replace("#", "_");
                    tenfile = tenfile.Replace("$", "_");
                    tenfile = tenfile.Replace("%", "_");
                    tenfile = tenfile.Replace("&", "_");
                    tenfile = tenfile.Replace("(", "_");
                    tenfile = tenfile.Replace(")", "_");

                    //frm.TenVideo = dataGridView1.Rows[e.RowIndex].Cells["TenFileColumn"].Value.ToString();
                    frm.TenVideo = tenfile;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
          
        }
        double nguongChinhXac = 0;
        int nguongChonTrackbarDoiChieu = 9;
        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
            nguongChonTrackbarDoiChieu = trackBar1.Value;
            //if(nguongChinhXac < 0.45)
            //    nguongChinhXac = 0.45
            //y = ax+b
            nguongChinhXac = (trackBar1.Value * a + b) * 0.01;
            //MessageBox.Show(nguongChinhXac.ToString());
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void btnDiemMacDinh_Click(object sender, EventArgs e)
        {
            trackBar1.Value = 9;
            lblNguongChinhXac.Text = trackBar1.Value.ToString() + "%";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    //dayAnhVeServer(textBox1.Text, textBox2.Text);
            //    //MessageBox.Show("aaaaaaaa");
            //    // Run Upload on background thread
            //    Task.Run(() => dayAnhVeServer(textBox1.Text));
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
            
        }

        public SftpClient sftp = null;
        public string HostSFTP = "10.82.160.131";
        public int PortSFTP = 22;
        public string UsernameSFTP = "BienBac";
        public string PasswordSFTP = "ToiYeuBienBac";

        public void dayAnhVeServer(string pathAnh)
        {
            //try
            //{
            //    progressBar1.Invoke((MethodInvoker)delegate { progressBar1.Value = 0; });
            //    using (FileStream fs = new FileStream(pathAnh, FileMode.Open))
            //    {
            //        Int64 sizeFile = fs.Length;
            //        if(sizeFile/(1024*1024) >= 1024)
            //        {
            //            frmThongBao frm = new frmThongBao();
            //            frm.ThongTin = "Dung lượng file phải nhỏ hơn 1GB(1024MB) (dung lượng file đang là " + (sizeFile / (1024 * 1024)).ToString() + " MB)";
            //            frm.ShowDialog();
            //        }
            //        else
            //        {
            //            // Set progress bar maximum on foreground thread
            //            progressBar1.Invoke((MethodInvoker)delegate { progressBar1.Maximum = (int)fs.Length; });

            //            sftp.BufferSize = 1024 * 1024;

            //            sftp.UploadFile(fs, Path.GetFileName(pathAnh), UpdateProgresBar);
            //            //MessageBox.Show("Upload complete " + fs.Length.ToString());
            //        }    
            //    }

            //}
            //catch (Exception ex)
            //{
            //    //MessageBox.Show(ex.ToString());
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void UpdateProgresBar(ulong uploaded)
        {
            //// Update progress bar on foreground thread
            //progressBar1.Invoke((MethodInvoker)delegate { progressBar1.Value = (int)uploaded; });
        }
    }
}
