using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh
{
    public partial class ThongTinChiTietCanhBao : Form
    {
        public ThongTinChiTietCanhBao()
        {
            InitializeComponent();
            if (Screen.PrimaryScreen.Bounds.Width < 1900)
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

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
        //string imageFileDangKy = "";
        string currentFileAnhTrungKhop = "";
        string diemDoiChieuHienThi = "";

        string CameraID = "";
        string rtspLink = "";
        string tenCam = "";
        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            try
            {
                //btnXemCamera.Visible = MainForm.configs.isDangChayBaoCaoCapNhat;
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

                //lay du lieu ảnh hiện tại
                //string tblTenBang = "tblEventBS_" + dtEvent.ToString("yyyy_MM");
                string commandString = "select * from " + tblTenBang + " where ID = " + IDEvent + " limit 1";

                DataTable table = new DataTable();
                if (loaiBaoCao < 9)
                    table = MainForm.configs.GetTable(commandString);
                else if(loaiBaoCao == 9 || loaiBaoCao == 10 || loaiBaoCao == 11)
                    table = MainForm.configs.databaseConnection.GetTable(commandString);

                //MessageBox.Show(commandString);
                //MessageBox.Show(loaiBaoCao.ToString());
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
                                else if (NoiDungCanhBao == "smoke")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " KHÓI" : "";
                                else if (NoiDungCanhBao == "fire")
                                    lblTieuDe.Text += StaticPool.language != "en-US" ? " CHÁY" : "";
                            }

                            DateTime dtTime = Convert.ToDateTime(dtr["event_time"].ToString());
                            string vitri = dtr["camera_name"].ToString();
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

                                    //if (CameraID != "")
                                    //{
                                    //    MainForm.configs.LoadDiemGiamSat_RTSP(MainForm.configs.databaseConnection_AN, CameraID, ref rtspLink, ref tenCam);
                                    //}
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
                                    //D:\DuLieuAnhBS\2022_Thang_10\01_10_2022\Cam10\110642_384_TN_Cam10_View100ID_999_2_10BBAI.jpgTN0.jpg
                                    int index_view100id = imageFile.IndexOf("100ID");
                                    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                                    int index_ = imageFile_crop.IndexOf("_");
                                    CameraID = imageFile_crop.Substring(0, index_);

                                    //if (CameraID != "")
                                    //{
                                    //    MainForm.configs.LoadDiemGiamSat_RTSP(MainForm.configs.databaseConnection_GT, CameraID, ref rtspLink, ref tenCam);
                                    //}
                                }

                            }

                            fileAnhGoc = imageFile;
                            ipMayXuLy = dtr["processing_ip"].ToString();
                            recodingPath = imageFile + ".mp4";
                            //MessageBox.Show(imageFile);
                            MainForm.configs.hienAnh(imageFile, picAnhDoiTuong, ipMayXuLy);
                            //await MainForm.configs.hienAnh(imageFile, picAnhDoiTuong, ipMayXuLy);

                            if (loaiBaoCao == 7 || loaiBaoCao == 1)
                            {
                                picMatDoiTuong0.Image = null;
                            }
                            else
                                await MainForm.configs.hienAnh(imageFile + ".jpg", picMatDoiTuong0, ipMayXuLy);

                        }
                        catch (Exception ex)
                        {
                            //MessageBox.Show(ex.ToString());
                        }
                    }
                }

                if (picAnhDoiTuong.Image != null)
                {
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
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
                //saveFileDialog1.FileName = "anh" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    //System.IO.File.Copy(fileAnhGoc, copyAdrress);
                    MainForm.configs.SaveImage(bmp, copyAdrress);
                }        
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }

        string ipMayXuLy = "";
        string recodingPath = "";

        private void btnVideo_Click(object sender, EventArgs e)
        {
            ////string recodingPath = dataGridView1.CurrentRow.Cells["RecodingPathColumn"].Value.ToString();
            ////string ipMayXuLy = dataGridView1.CurrentRow.Cells["IPMayXuLyColumn"].Value.ToString();

            ////string fileDownload = "video\\" + recodingPath.Substring(recodingPath.LastIndexOf('\\') + 1);
            //string fileDownload = Application.StartupPath + "\\video\\" + recodingPath.Substring(recodingPath.LastIndexOf('\\') + 1);

            //if (!System.IO.File.Exists(fileDownload))
            //{
            //    MainForm.configs.DownloadVideo(recodingPath, fileDownload, ipMayXuLy);
            //}

            //if (System.IO.File.Exists(fileDownload))
            //{
            //    System.Diagnostics.Process process = new System.Diagnostics.Process();
            //    process.StartInfo.FileName = fileDownload;
            //    process.Start();
            //}
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            panelXemAnh.Visible = true;
            chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        Int64 idFaceEvent = IDEvent;
                        string bangEvent = tblTenBang;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        if (frm.LyDo == lido)
                        {
                            string command = "update " + bangEvent + " set review_status = 2, reviewer = @reviewer where ID = " + idFaceEvent + "";
                            if (loaiBaoCao == 9 || loaiBaoCao == 10 || loaiBaoCao == 11)//tai nan, giao thong
                            {
                                if (MainForm.configs.databaseConnection.ExecuteCommand(command))
                                {

                                }
                            }
                            else
                            {
                                if (MainForm.configs.ExecuteCommand(command, new { reviewer = MainForm.configs.currentUser.Name }))
                                {

                                }
                            }
                        }
                        else
                        {
                            string command = "update " + bangEvent + " set review_status = 1, reviewer = @reviewer, review_note = @note where ID = " + idFaceEvent + "";
                            if (loaiBaoCao == 9)//tai nan, giao thong
                            {
                                if (MainForm.configs.databaseConnection.ExecuteCommand(command))
                                {

                                }
                            }
                            else
                            {
                                if (MainForm.configs.ExecuteCommand(command, new { reviewer = MainForm.configs.currentUser.Name, note = frm.LyDo }))
                                {

                                }
                            }
                        }

                        MainForm.configs.thongTinObjectKhongHienThi.idEvent = IDEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 3;
                        if (loaiBaoCao == 1)
                        {
                            lblTieuDe.Text = StaticPool.language != "en-US" ? "BIỂN SỐ" : "License plate number";
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";
                        }
                        else if (loaiBaoCao == 2)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DanhNhau";
                        }
                        else if (loaiBaoCao == 3)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VungCam";
                        }
                        else if (loaiBaoCao == 4)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "DamDong";
                        }
                        else if (loaiBaoCao == 5)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "VuKhi";
                        }
                        else if (loaiBaoCao == 6)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "Nga";
                        }
                        else if (loaiBaoCao == 7)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhoiChay";
                        }
                        else if (loaiBaoCao == 8)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "CamChe";
                        }
                        else if (loaiBaoCao == 9)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "TaiNan";
                        }
                        else if (loaiBaoCao == 10)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhongBienSo";
                        }
                        else if (loaiBaoCao == 11)
                        {
                            MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "QuaKho";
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
                Configuration.logger.Error(ex.ToString());
            }
            this.Close();
        }

        private void btnXemCamera_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    ObjectCamera objectCamera = new ObjectCamera();
            //    objectCamera.tenCam = tenCam;
            //    objectCamera.linkRTSP = rtspLink;
            //    frmViewCamera frm = new frmViewCamera();
            //    frm.objectCamera = objectCamera;
            //    frm.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }
    }
}
