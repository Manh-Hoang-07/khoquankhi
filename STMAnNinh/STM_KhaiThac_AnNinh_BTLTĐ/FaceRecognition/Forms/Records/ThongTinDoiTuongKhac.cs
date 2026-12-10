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
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Forms.CameraView;
using STM_KhaiThac_AnNinh.Models;
using frmViewCamera = STM_KhaiThac_AnNinh.Forms.CameraView.frmViewCamera;

namespace STM_KhaiThac_AnNinh.Forms.Records
{
    public partial class ThongTinDoiTuongKhac : Form
    {
        public ThongTinDoiTuongKhac()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền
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
        string currentFileAnhTrungKhop = "";
        string diemDoiChieuHienThi = "";
        string ipMayXuLy = "";
        private async void ThongTinDoiTuong_Load(object sender, EventArgs e)
        {
            int fontSize = 30;
            Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
      
            btnAdd.Enabled = true;
            btnEdit.Enabled = true;

            //lay du lieu ảnh hiện tại
            string tblTenBang = EventTables.Face;   // (nhánh "tblEventVideo_" cũ không còn: PostgreSQL không có bảng này, đọc tbl_face_events)
            DataTable table = IDEvent == -1 && fileAnhAI != ""
                ? AppState.configs.Repo.Reports.EventByImage(tblTenBang, fileAnhAI, dtEvent)
                : AppState.configs.Repo.Reports.Event(tblTenBang, IDEvent, null, dtEvent);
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


                        imageFileToanCanh = dtr["FileAnhGoc"].ToString();
                        fileAnhGoc = dtr["FileAnhGoc"].ToString();

                        imageFileToanCanh_link = AppState.configs.ConvertPathImageToNetworkLink(imageFileToanCanh, ipMayXuLy);

                        await AppState.configs.hienAnh(imageFile, picMatDoiTuong0, ipMayXuLy);

                        await AppState.configs.hienAnh(imageFileToanCanh + ".VeHinhKM.jpg", picAnhDoiTuong, ipMayXuLy);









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
                    }
                }
            }
         
    

            if(picAnhDoiTuong.Image != null)
            {
                AppState.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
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
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    AppState.configs.SaveImage(bmp, copyAdrress);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {





        }

        private void btnEdit_Click(object sender, EventArgs e)
        {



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
                if (picAnhDoiTuong.Image != null && imageFileToanCanh_link != "")
                {
                    saveFileDialog1.FileName = imageFileToanCanh_link.Substring(imageFileToanCanh_link.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = AppState.configs.DownloadImage(imageFileToanCanh_link, "", "");
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            AppState.configs.SaveImage(currentPicAnh, copyAdrress);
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
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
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
