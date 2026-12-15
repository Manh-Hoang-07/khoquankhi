using SilverSea.Video.Tools;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinChiTietCanhBao : Form
    {
        public Int64 IDEvent = -1;
        public string fileAnhAI = "";
        public string tblTenBang = "";
        public DateTime dtEvent = DateTime.Now;
        //0-Khuôn mặt
        //1-Cảnh báo đánh nhau
        //2-Người xâm nhập vùng cấm
        //3-Cảnh báo đám đông
        //4-Cảnh báo vũ khí
        //5-Cảnh báo ngã
        //6-Cảnh báo khói cháy
        //7-Cảnh báo camera bị che
        public int loaiBaoCao = 0;//
        string imageFile = "";
        string imageFileToanCanh = "";
        string fileAnhGoc = "";
        string maUID = "";
        string currentFileAnhTrungKhop = "";
        string diemDoiChieuHienThi = "";
        string CameraID = "";
        string rtspLink = "";
        string tenCam = "";
        string recodingPath = "";

        public ThongTinChiTietCanhBao()
        {
            InitializeComponent();
            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }



        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);

                if (loaiBaoCao == 1)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "BIỂN SỐ" : "LICENSE PLATE";
                }
                else if (loaiBaoCao == 2)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO ĐÁNH NHAU" : "FIGHT WARNING";
                }
                else if (loaiBaoCao == 3)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO NGƯỜI XÂM NHẬP VÙNG CẤM" : "WARNING FOR PEOPLE ENTERING THE PROHIBITED AREA";
                }
                else if (loaiBaoCao == 4)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO ĐÁM ĐÔNG" : "CROWD WARNING";
                }
                else if (loaiBaoCao == 5)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO VŨ KHÍ" : "WEAPONS WARNING";
                }
                else if (loaiBaoCao == 6)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO NGÃ" : "FALL WARNING";
                }
                else if (loaiBaoCao == 7)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO KHÓI CHÁY" : "FIRE SMOKE WARNING";
                }
                else if (loaiBaoCao == 8)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO CAMERA BỊ CHE" : "WARNING COVERED CAMERA";
                }
                else if (loaiBaoCao == 9)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "CẢNH BÁO TAI NẠN" : "ACCIDENT WARNING";
                }
                else if (loaiBaoCao == 10)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "XE KHÔNG BIỂN SỐ" : "VEHICLES WITHOUT NUMBER PLATE";
                }
                else if (loaiBaoCao == 11)
                {
                    lblTieuDe.Text = StaticPool.language != "en-US" ? "XE QUÁ KHỔ" : "OVER-SIZED CAR";
                }

                FitImageToMap(false);   // chưa biết sự kiện có tọa độ không: ảnh chiếm hết chiều ngang

                //lay du lieu ảnh hiện tại
                DataTable table = new DataTable();
                if (loaiBaoCao <= 11)
                    table = AppState.Database.Try(() => AppState.configs.Repo.Events.GetTableById(tblTenBang, IDEvent), (DataTable)null);

                if (table != null)
                {
                    int numRows = table.Rows.Count;
                    if (numRows > 0)
                    {
                        try
                        {
                            DataRow dtr = table.Rows[0];
                            if (loaiBaoCao == 5 || loaiBaoCao == 7)
                            {
                                string NoiDungCanhBao = dtr["alert_content"].ToString();
                                if (NoiDungCanhBao == "sung")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " SÚNG" : "";
                                else if (NoiDungCanhBao == "dao")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " DAO" : "";
                                else if (NoiDungCanhBao == "smoke")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " KHÓI" : "";
                                else if (NoiDungCanhBao == "fire")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " CHÁY" : "";
                            }

                            DateTime dtTime = Convert.ToDateTime(dtr["event_time"].ToString());
                            string vitri = dtr["camera_name"].ToString();
                            if (table.Columns.Contains("latitude") && table.Columns.Contains("longitude"))
                                FitImageToMap(mapCard.ShowLocation(Convert.ToString(dtr["latitude"]), Convert.ToString(dtr["longitude"])));
                            lblNgayGio.Text = vitri + " " + dtTime.ToString("dd/MM/yyyy HH:mm:ss");

                            if (loaiBaoCao < 9)
                            {
                                imageFile = dtr["image_file"].ToString();
                                if (imageFile.Contains("100ID"))
                                {
                                    int index_view100id = imageFile.IndexOf("100ID");
                                    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                                    int index_ = imageFile_crop.IndexOf("_");
                                    CameraID = imageFile_crop.Substring(0, index_);
                                }
                            }
                            else if (loaiBaoCao == 9 || loaiBaoCao == 10 || loaiBaoCao == 11)
                            {
                                imageFile = dtr["VehicleImagePath"].ToString();
                                string bienso = dtr["plate_number"].ToString();
                                if (bienso != "")
                                    lblNgayGio.Text = vitri + " " + dtTime.ToString("dd/MM/yyyy HH:mm:ss") + " " + bienso;
                                if (imageFile.Contains("100ID"))
                                {
                                    int index_view100id = imageFile.IndexOf("100ID");
                                    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                                    int index_ = imageFile_crop.IndexOf("_");
                                    CameraID = imageFile_crop.Substring(0, index_);
                                }
                            }

                            fileAnhGoc = imageFile;
                            recodingPath = imageFile + ".mp4";
                            // chỉ cảnh báo AI (2..8: đánh nhau, vùng cấm, đám đông, vũ khí, ngã, khói cháy, che camera); khuôn mặt (0), biển số (1, 9..11) không có nút
                            btnVideo.Visible = !string.IsNullOrEmpty(imageFile) && loaiBaoCao >= 2 && loaiBaoCao <= 8 && AccessManager.Can("video.view");
                            await ImageService.hienAnh(imageFile, picAnhDoiTuong);

                            if (loaiBaoCao == 7 || loaiBaoCao == 1)
                            {
                                picMatDoiTuong0.Image = null;
                            }
                            else
                                await ImageService.hienAnh(imageFile + ".jpg", picMatDoiTuong0);
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }

                if (picAnhDoiTuong.Image != null)
                {
                    ImageService.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ThongTinDoiTuong_Load", ex);
            }
        }

        /// <summary>Chừa cột phải cho ô bản đồ; không có bản đồ thì ảnh rộng ra hết cột đó.</summary>
        void FitImageToMap(bool hasMap)
        {
            picAnhDoiTuong.Width = (hasMap ? mapCard.Left - 6 : mapCard.Right) - picAnhDoiTuong.Left;
        }

        private void picAnhDoiTuong_DoubleClick(object sender, EventArgs e)
        {
            if (picAnhDoiTuong.Image != null)
            {
                frmViewImage frm = new frmViewImage();
                frm.CurrentImage = picAnhDoiTuong.Image;
                frm.ShowDialog();
            }
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                Bitmap bmp = (Bitmap)picAnhDoiTuong.Image;
                saveFileDialog1.FileName = fileAnhGoc.Substring(fileAnhGoc.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    ImageService.SaveImage(bmp, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }


        /// <summary>Mở video đoạn cảnh báo (file .mp4 cạnh ảnh) bằng trình phát mặc định; file trên máy xử lý khác thì mở qua web của máy đó (cổng 85).</summary>
        private async void btnVideo_Click(object sender, EventArgs e)
        {
            string noVideo = StaticPool.language != "en-US" ? "Chưa có video cho cảnh báo này." : "There is no video for this alert.";
            btnVideo.Enabled = false;
            try
            {
                string target = STM_AnNinh.Core.Reports.ReportImages.Locate(recodingPath);
                bool ok;
                if (target.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    ok = await System.Threading.Tasks.Task.Run(() => UrlExists(target));
                else
                    ok = System.IO.File.Exists(target);
                if (!ok)
                {
                    MessageBox.Show(this, noVideo + Environment.NewLine + Environment.NewLine + target, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnVideo.Enabled = true;
            }
        }

        static bool UrlExists(string url)
        {
            try
            {
                var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Method = "HEAD";
                req.Timeout = 5000;
                using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
                    return resp.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception) { return false; }
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            if (!panelXemAnh.Visible)
            {
                panelXemAnh.Visible = true;
                StaticPool.MoXemAnh(chromiumWebBrowser1, picAnhDoiTuong.Image);
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Tắt Zoom" : "Off Zoom";
            }
            else
            {
                panelXemAnh.Visible = false;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = StaticPool.language != "en-US" ? "Bật Zoom" : "Zoom";
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser.Has("event_report.update"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        Int64 idFaceEvent = IDEvent;
                        string bangEvent = tblTenBang;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        string reviewer = AccessManager.currentUser.Name;
                        bool isSkip = frm.LyDo == lido;
                        string reviewNote = frm.LyDo;
                        AppState.Database.Try(() => { AppState.configs.Repo.Events.SetReview(bangEvent, idFaceEvent, isSkip ? 2 : 1, reviewer, isSkip ? null : reviewNote); return true; });

                        AppState.configs.thongTinObjectKhongHienThi.idEvent = IDEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 3;
                        if (loaiBaoCao == 1)
                        {
                            lblTieuDe.Text = StaticPool.language != "en-US" ? "BIỂN SỐ" : "License plate number";
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
                        }
                        else if (loaiBaoCao == 2)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DanhNhau";
                        }
                        else if (loaiBaoCao == 3)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VungCam";
                        }
                        else if (loaiBaoCao == 4)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DamDong";
                        }
                        else if (loaiBaoCao == 5)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VuKhi";
                        }
                        else if (loaiBaoCao == 6)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "Nga";
                        }
                        else if (loaiBaoCao == 7)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhoiChay";
                        }
                        else if (loaiBaoCao == 8)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "CamChe";
                        }
                        else if (loaiBaoCao == 9)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "TaiNan";
                        }
                        else if (loaiBaoCao == 10)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhongBienSo";
                        }
                        else if (loaiBaoCao == 11)
                        {
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "QuaKho";
                        }
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXacNhanXuLy_Click", ex);
            }
            this.Close();
        }

        private void btnXemCamera_Click(object sender, EventArgs e)
        {
        }
    }
}
