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

namespace STM_KhaiThac_AnNinh
{
    public partial class ThongTinDoiTuongKhac : Form
    {
        public ThongTinDoiTuongKhac()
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
        public int loaiBaoCao = 0;//0-khuonmat; 1-bien so
        string imageFile = "";
        string imageFileToanCanh = "";
        string imageFileToanCanh_link = "";
        string fileAnhGoc = "";
        string maUID = "";
        //string imageFileDangKy = "";
        string currentFileAnhTrungKhop = "";
        string diemDoiChieuHienThi = "";
        string ipMayXuLy = "";
        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            int fontSize = 30;
            Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
      
            //btnDoiAnhGomNhom.Visible = true;
            btnAdd.Enabled = true;
            btnEdit.Enabled = true;

            //lay du lieu ảnh hiện tại
            string tblTenBang = "tblEvent_" + dtEvent.ToString("yyyy_MM");
            if(fileAnhAI != "" && fileAnhAI.Contains("Video"))
                tblTenBang = "tblEventVideo_" + dtEvent.ToString("yyyy_MM");

            string commandString = "select top 1 * from " + tblTenBang + " where ID = " + IDEvent + "";
            if (IDEvent == -1 && fileAnhAI != "")
                commandString = "select top 1 * from " + tblTenBang + " where FileAnh = N'" + fileAnhAI + "'";

            //Configuration.logger.Information(commandString);     
            DataTable table = MainForm.configs.GetTable(commandString);
            //Clipboard.SetText(commandString);
            //MessageBox.Show(commandString);
            if (table != null)
            {
                int numRows = table.Rows.Count;
                if (numRows > 0)
                {
                    try
                    {
                     
                        DataRow dtr = table.Rows[0];
                        DateTime dtTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                        dtEvent = dtTime;
                        if (maUID == "")
                            maUID = dtr["MaUID"].ToString();
                        if (IDEvent == -1)
                            IDEvent = Convert.ToInt64(dtr["ID"].ToString());

                        currentFileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                        diemDoiChieuHienThi = dtr["DiemDoiChieuHienThi"].ToString();

                        int indexCamera = Convert.ToInt32(dtr["IndexCamera"].ToString());
                        lblNgayGio.Text = dtr["TenCam"].ToString() + " " + dtTime.ToString("dd/MM/yyyy HH:mm:ss");

                        ipMayXuLy = dtr["IPMayXuLy"].ToString();
                        imageFile = dtr["FileAnh"].ToString();
                        //if (imageFile.Contains("100ID"))
                        //{
                        //    //D:\DuLieuAnhBS\2022_Thang_10\01_10_2022\Cam10\110642_384_TN_Cam10_View100ID_999_2_10BBAI.jpgTN0.jpg
                        //    int index_view100id = imageFile.IndexOf("100ID");
                        //    string imageFile_crop = imageFile.Substring(index_view100id + 6);
                        //    int index_ = imageFile_crop.IndexOf("_");
                        //    string CameraID = imageFile_crop.Substring(0, index_);

                        //    if (CameraID != "")
                        //    {
                        //        MainForm.configs.LoadDiemGiamSat_RTSP(MainForm.configs.databaseConnection_AN, CameraID, ref rtspLink, ref tenCam);
                        //    }
                        //}

                        imageFileToanCanh = dtr["FileAnhGoc"].ToString();
                        fileAnhGoc = dtr["FileAnhGoc"].ToString();

                        //Configuration.logger.Information("imageFile " + imageFile);
                        //Configuration.logger.Information("imageFileToanCanh " + imageFileToanCanh);
                        imageFileToanCanh_link = MainForm.configs.ConvertPathImageToNetworkLink(imageFileToanCanh, ipMayXuLy);

                        await MainForm.configs.hienAnh(imageFile, picMatDoiTuong0, ipMayXuLy);

                        await MainForm.configs.hienAnh(imageFileToanCanh + ".VeHinhKM.jpg", picAnhDoiTuong, ipMayXuLy);

                        //Image image = picAnhDoiTuong.Image;
                        //Font arialFont = new Font("Arial", 30);
                        //Pen penRed = new Pen(Color.Yellow, 2);
                        //Pen pen = new Pen(Color.Yellow, 2);

                        //using (Graphics g = Graphics.FromImage(image))
                        //{
                        //    string listRecString = dtr["ListRec"].ToString();
                        //    List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString);
                        //    Rectangle[] recs = listRecs.ToArray();
                        //    g.DrawRectangles(pen, recs);

                        //    if (listRecs.Count > 1)
                        //    {
                        //        string path = imageFile.Substring(0, imageFile.LastIndexOf('_'));
                        //        string path0 = path + "_0.jpgKM.jpg";
                        //        //string path1 = path + "_1.jpgKM.jpg";
                        //        //string path2 = path + "_2.jpgKM.jpg";
                        //        //string path3 = path + "_3.jpgKM.jpg";
                        //        //string path4 = path + "_4.jpgKM.jpg";
                        //        //string path5 = path + "_5.jpgKM.jpg";
                        //        //string ipMayXuLy = dtr["IPMayXuLy"].ToString();
                        //        await MainForm.configs.hienAnh(path0, picMatDoiTuong0, ipMayXuLy);


                        //        string commandTimTen = "select TenNhanVien, FaceRecX, FaceRecY, FaceRecHeight from " + tblTenBang + " where ID >= " + (IDEvent - 30) + " and ID <= " + (IDEvent + 30) + " and ListRec = N'" + listRecString + "'";
                        //        if (MainForm.configs.isTuoiGioiTinh)
                        //            commandTimTen = "select TenNhanVien, FaceRecX, FaceRecY, FaceRecHeight, GioiTinh, Tuoi from " + tblTenBang + " where ID >= " + (IDEvent - 30) + " and ID <= " + (IDEvent + 30) + " and ListRec = N'" + listRecString + "'";

                        //        DataTable dt2 = MainForm.configs.GetTable(commandTimTen);
                        //        if (dt2 != null && dt2.Rows.Count > 0)
                        //        {
                        //            for (int i = 0; i < dt2.Rows.Count; i++)
                        //            {
                        //                DataRow dtr2 = dt2.Rows[i];
                        //                string hoTen = dtr2["TenNhanVien"].ToString();
                        //                if (hoTen != "")
                        //                {
                        //                    int recx = Convert.ToInt32(dtr2["FaceRecX"].ToString());
                        //                    int recy = Convert.ToInt32(dtr2["FaceRecY"].ToString());
                        //                    g.DrawString(hoTen, font, Brushes.Yellow, recx, recy - fontSize);
                        //                }
                        //            }
                        //        }
                        //    }
                        //}


                        //btnDoiAnhGomNhom.Visible = File.Exists(imageFile + "DacDiemAI");

                        int countLapLai = Convert.ToInt32(dtr["CountLapLai"].ToString());
                        maUID = dtr["MaUID"].ToString();
                        if (maUID != "")
                            btnDoiAnhGomNhom.Visible = true;

                        #region thông tin thêm về tuoi, gioi tinh
                        string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                        string gioitinhsql = dtr["GioiTinh"].ToString();
                        if (gioitinhsql == "gioitinh")
                            gioiTinh = "...";
                        else if (gioitinhsql == "F")
                            gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";
                        int tuoiint = Convert.ToInt32(dtr["Tuoi"].ToString());

                        string tuoi = dtr["Tuoi"].ToString();
                        if (dtr["Tuoi"].ToString() == "0")
                            tuoi = "...";
                        //0-2,3 - 9,10 - 19,20 - 29,30 - 39,40 - 49,50 - 59,60 - 69,70 - 120
                        if (tuoiint <= 2)
                            tuoi = "0-2";
                        else if (tuoiint <= 9)
                            tuoi = "3-9";
                        else if (tuoiint <= 19)
                            tuoi = "10-19";
                        else if (tuoiint <= 29)
                            tuoi = "20-29";
                        else if (tuoiint <= 39)
                            tuoi = "30-39";
                        else if (tuoiint <= 49)
                            tuoi = "40-49";
                        else if (tuoiint <= 59)
                            tuoi = "50-59";
                        else if (tuoiint <= 69)
                            tuoi = "60-69";
                        else
                            tuoi = "70-";

                        string camXuc = dtr["CamXuc"].ToString();
                        if (camXuc == "buon")
                            camXuc = StaticPool.language != "en-US" ? "buồn" : "sad";
                        else if (camXuc == "tuc_gian")
                            camXuc = StaticPool.language != "en-US" ? "tức giận" : "angry";
                        else if (camXuc == "ngac_nhien")
                            camXuc = StaticPool.language != "en-US" ? "ngạc nhiên" : "surprised";
                        else
                            camXuc = StaticPool.language != "en-US" ? "không" : "";


                        var khauTrang = dtr["KhauTrang"].ToString();
                        var deoKinh = dtr["DeoKinh"].ToString();
                        var rauRia = dtr["RauRia"].ToString(); 
                        if (khauTrang == "khau_trang")
                            khauTrang = StaticPool.language != "en-US" ? "có" : "wear mask";
                        else
                            khauTrang = StaticPool.language != "en-US" ? "không" : "";

                        if (deoKinh == "kinh")
                            deoKinh = StaticPool.language != "en-US" ? "kính trắng" : "white glass";
                        else if (deoKinh == "kinh_ram")
                            deoKinh = StaticPool.language != "en-US" ? "kính râm" : "sunglass";
                        else
                            deoKinh = StaticPool.language != "en-US" ? "không" : "";

                        if (rauRia == "rau")
                            rauRia = StaticPool.language != "en-US" ? "có" : "have beard";
                        else
                            rauRia = StaticPool.language != "en-US" ? "không" : "";

                        lblGioiTinh.Text = StaticPool.language != "en-US" ? "Giới tính: " : "Gender: " + gioiTinh;
                        lblTuoi.Text = StaticPool.language != "en-US" ? "Tuổi: " : "Age: " + tuoi;
                        lblBieuCam.Text = StaticPool.language != "en-US" ? "Biểu cảm: " : "Emotion: " + camXuc;
                        lblKhauTrang.Text = StaticPool.language != "en-US" ? "Khẩu trang: " : "Mask: " + khauTrang;
                        lblRauRia.Text = StaticPool.language != "en-US" ? "Râu ria: " : "Beard: " + rauRia;
                        lblDeoKinh.Text = StaticPool.language != "en-US" ? "Đeo kính: " : "Glass: " + deoKinh;

                        #endregion
                    }
                    catch (Exception ex)
                    {
                        //Logger.ERROR("Lỗi truy cập CSDL/DisplayEventReport(): " + ex.ToString());
                    }
                }
            }
         
    

            if(picAnhDoiTuong.Image != null)
            {
                MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (MainForm.configs.currentUser == null)
            //    {
            //        frmMessage frm = new frmMessage();
            //        frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
            //        frm.ShowDialog();
            //        return;
            //    }
            //    else
            //    {
            //        MessageBox.Show(imageFileToanCanh);
            //        MessageBox.Show(imageFile);

            //        if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
            //        {

            //            string tienTo = "NV_";
            //            DateTime now = MainForm.configs.GetDateTimeFromServer();
            //            string pathFileAnh = "";
            //            pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
            //            if (File.Exists(imageFile + "DacDiemAI"))
            //            {
            //                File.Copy(imageFileToanCanh, pathFileAnh, true);
            //                File.Copy(imageFile + "KM.jpg", pathFileAnh + "KM.jpg", true);
            //                File.Copy(imageFile + "DacDiemAI", pathFileAnh + "DacDiemAI", true);

            //                frmThongTinDoiTuongTruyNa frm = new frmThongTinDoiTuongTruyNa();
            //                //frm.hienAnhDangKyNhanh(imageFile);
            //                frm.hienAnhDangKyNhanh(pathFileAnh);

            //                if (frm.ShowDialog() == DialogResult.OK)
            //                {
            //                    if (MainForm.configs.AddNhanVien(frm.ThongTinNhanVien))
            //                    {
            //                        MainForm.configs.LoadNhanviens();
            //                        if (MainForm.configs.nhanViens.Count >= 10000)
            //                        {
            //                            frmQuestion frmNew = new frmQuestion();
            //                            frmNew.Message = "Bạn có muốn đồng bộ dữ liệu không?";
            //                            if (frmNew.ShowDialog() == DialogResult.OK)
            //                            {
            //                                MainForm.configs.UpdateCapNhapThongTin();
            //                                //gui lenh cap nhat du lieu sang FaceVerifyBienBac                                    
            //                            }
            //                        }
            //                        else
            //                            MainForm.configs.UpdateCapNhapThongTin();
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                frmMessage frm = new frmMessage();
            //                frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
            //                frm.ShowDialog();
            //            }

            //        }
            //        else
            //        {
            //            frmMessage frm = new frmMessage();
            //            frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
            //            frm.ShowDialog();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (MainForm.configs.currentUser == null)
            //    {
            //        frmMessage frm = new frmMessage();
            //        frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
            //        frm.ShowDialog();
            //        return;
            //    }
            //    else
            //    { 
            //        if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
            //        {
            //            string tienTo = "NV_";
            //            DateTime now = MainForm.configs.GetDateTimeFromServer();
            //            string pathFileAnh = "";
            //            pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
            //            if (File.Exists(imageFile + "DacDiemAI"))
            //            {
            //                File.Copy(imageFileToanCanh, pathFileAnh, true);
            //                File.Copy(imageFile + "KM.jpg", pathFileAnh + "KM.jpg", true);
            //                File.Copy(imageFile + "DacDiemAI", pathFileAnh + "DacDiemAI", true);

            //                frmDanhSachDoiTuongTruyNa frm = new frmDanhSachDoiTuongTruyNa();

            //                //frm.fileAnhBoSungNhanh = imageFile;
            //                frm.fileAnhBoSungNhanh = pathFileAnh;
            //                frm.ShowDialog();

            //            }
            //            else
            //            {
            //                frmMessage frm = new frmMessage();
            //                frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
            //                frm.ShowDialog();
            //            }
            //        }
            //        else
            //        {
            //            frmMessage frm = new frmMessage();
            //            frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
            //            frm.ShowDialog();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = maUID;
                MessageBox.Show(maUID);
                frm.EVDateTime = dtEvent;
                frm.IDEventMin = IDEvent;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
  
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {
            panelXemAnh.Visible = true;
            chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
        }

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                //string tenFile = Path.GetFileName(fileAnhGoc);
                //Bitmap bmp = MainForm.configs.taiAnh(fileAnhGoc, ipMayXuLy);
                //if (bmp != null)
                //{
                //    string filePath = fileAnhGoc;
                //    //CopyFileAnh(filePath);
                //    saveFileDialog1.FileName = filePath.Substring(filePath.LastIndexOf("\\") + 1);
                //    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                //    {
                //        // create video source
                //        string copyAdrress = saveFileDialog1.FileName;
                //        MainForm.configs.SaveImage(bmp, copyAdrress);
                //        //System.IO.File.Copy(filePath, copyAdrress);
                //    }
                //}
                if (picAnhDoiTuong.Image != null && imageFileToanCanh_link != "")
                {
                    saveFileDialog1.FileName = imageFileToanCanh_link.Substring(imageFileToanCanh_link.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = MainForm.configs.DownloadImage(imageFileToanCanh_link, "", "");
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
        string tenCam = "";
        string rtspLink = "";
        private void btnXemCamera_Click(object sender, EventArgs e)
        {
            try
            {
                ObjectCamera objectCamera = new ObjectCamera();
                objectCamera.tenCam = tenCam;
                objectCamera.linkRTSP = rtspLink;
                frmViewCamera frm = new frmViewCamera();
                frm.objectCamera = objectCamera;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
