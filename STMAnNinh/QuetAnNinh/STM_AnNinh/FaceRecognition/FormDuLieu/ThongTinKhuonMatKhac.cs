//using GMap.NET.MapProviders;
//using GMap.NET.WindowsForms.Markers;
//using GMap.NET.WindowsForms;
//using GMap.NET;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Web.UI.WebControls;
using Image = System.Drawing.Image;
using SilverSea.Files;
using static SilverSea.Video.Tools.CHCNetSDK;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;

namespace STM_AnNinh
{
    public partial class ThongTinKhuonMatKhac : Form
    {
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;
            }
        }
        private int countDemNguoc = 0;
        public int CountDemNguoc
        {
            get { return countDemNguoc; }
            set
            {
                if (value > 0)
                {
                    lblCanhBao.Visible = true;
                    lblTime.Visible = true;
                }
                countDemNguoc = value;
                timer1.Start();
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (countDemNguoc > 0)
            {
                countDemNguoc--;
                lblTime.Text = countDemNguoc.ToString();
            }
            else
            {
                this.Close();
            }
        }
        public ThongTinKhuonMatKhac()
        {
            InitializeComponent();
            //this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        Bitmap bmpGoc = null;

        private void ThongTinKhuonMatKhac_Load(object sender, EventArgs e)
        {
            try
            {
               
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                lblNgayGio.Text = objectKM.TenCam + " " + objectKM.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                MainForm.configs.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong0);
                MainForm.configs.LoadAnh(objectKM.PathImageToanCanh, picAnhDoiTuong);
                #region Ve Hinh KM len Anh
                bmpGoc = new Bitmap(picAnhDoiTuong.Image);
                Image image = picAnhDoiTuong.Image;

                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                Pen pen = new Pen(Color.Yellow, 2);

                using (Graphics g = Graphics.FromImage(image))
                {
                    string listRecString = objectKM.ListFaceRecs;
                    List<Rectangle> listRecs = JsonConvert.DeserializeObject<List<Rectangle>>(listRecString);
                    Rectangle[] recs = listRecs.ToArray();
                    g.DrawRectangles(pen, recs);

                    if (listRecs.Count > 1)
                    {
                        string tblTenBang = "tblEvent_" + objectKM.EventDateTime.ToString("yyyy_MM");

                        string commandTimTen = "select TenNhanVien, FaceRecX, FaceRecY, FaceRecHeight from " + tblTenBang + " where ID >= " + (objectKM.IdEvent - 30) + " and ID <= " + (objectKM.IdEvent + 30) + " and ListRec = N'" + listRecString + "'";
                        if (MainForm.configs.isTuoiGioiTinh)
                            commandTimTen = "select TenNhanVien, FaceRecX, FaceRecY, FaceRecHeight, GioiTinh, Tuoi from " + tblTenBang + " where ID >= " + (objectKM.IdEvent - 30) + " and ID <= " + (objectKM.IdEvent + 30) + " and ListRec = N'" + listRecString + "'";

                        DataTable dt2 = MainForm.configs.GetTable(commandTimTen);
                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            for (int i = 0; i < dt2.Rows.Count; i++)
                            {
                                DataRow dtr2 = dt2.Rows[i];
                                string hoTen = dtr2["TenNhanVien"].ToString();
                                if (hoTen != "")
                                {
                                    int recx = Convert.ToInt32(dtr2["FaceRecX"].ToString());
                                    int recy = Convert.ToInt32(dtr2["FaceRecY"].ToString());
                                    g.DrawString(hoTen, font, Brushes.Green, recx, recy - fontSize);
                                }
                                //else
                                //{
                                //    int recx = objectKM.FaceRecX;
                                //    int recy = objectKM.FaceRecY;
                                //    g.DrawString("KM", font, Brushes.Green, recx, recy - fontSize);
                                //}
                            }
                        }
                    }
                }

                #endregion
                #region Ve Hinh KM len Anh
                Image image2 = picAnhDoiTuong.Image;
                int fontSize2 = 30;
                Font font2 = new Font("Arial", fontSize2, FontStyle.Bold, GraphicsUnit.Pixel);
                Pen pen2 = new Pen(Color.Red, 5);

                using (Graphics g2 = Graphics.FromImage(image2))
                {
                    Rectangle recCurrentFace = new Rectangle(objectKM.FaceRecX, objectKM.FaceRecY, objectKM.FaceRecWidth, objectKM.FaceRecHeight);
                    g2.DrawRectangle(pen2, recCurrentFace);
                    string hoTen = objectKM.TenDoiTuong.ToString();
                    if (hoTen != "")
                    {
                        int recx = objectKM.FaceRecX;
                        int recy = objectKM.FaceRecY;
                        g2.DrawString(hoTen, font2, Brushes.Red, recx, recy - fontSize);
                    }
                    //else
                    //{
                    //    int recx = objectKM.FaceRecX;
                    //    int recy = objectKM.FaceRecY;
                    //    g2.DrawString("KM", font2, Brushes.Red, recx, recy - fontSize);
                    //}
                }

                #endregion


                btnDoiAnhGomNhom.Visible = File.Exists(objectKM.PathAIDacTinhKM);

                if (countLapLai > 0)
                {
                    btnDoiAnhGomNhom.Visible = true;
                }
                else
                {
                    btnDoiAnhGomNhom.Visible = false;
                }

                #region thông tin thêm về tuoi, gioi tinh
                string gioiTinh = StaticPool.language != "en-US" ? "Nam" : "Male";
                string gioitinhsql = objectKM.GioiTinh;
                if (gioitinhsql == "gioitinh")
                    gioiTinh = "...";
                else if (gioitinhsql == "F")
                    gioiTinh = StaticPool.language != "en-US" ? "Nữ" : "Female";

                int tuoiInt = objectKM.Tuoi;
                string tuoiStr = "...";
                if (tuoiInt == 0)
                    tuoiStr = "...";
                else if (tuoiInt <= 2)
                    tuoiStr = "0-2";
                else if (tuoiInt <= 9)
                    tuoiStr = "3-9";
                else if (tuoiInt <= 19)
                    tuoiStr = "10-19";
                else if (tuoiInt <= 29)
                    tuoiStr = "20-29";
                else if (tuoiInt <= 39)
                    tuoiStr = "30-39";
                else if (tuoiInt <= 49)
                    tuoiStr = "40-49";
                else if (tuoiInt <= 59)
                    tuoiStr = "50-59";
                else if (tuoiInt <= 69)
                    tuoiStr = "60-69";
                else
                    tuoiStr = "70-";

                string camXuc = objectKM.CamXuc + "";
                if (camXuc == "buon")
                    camXuc = StaticPool.language != "en-US" ? "buồn" : "sad";
                else if (camXuc == "tuc_gian")
                    camXuc = StaticPool.language != "en-US" ? "tức giận" : "angry";
                else if (camXuc == "ngac_nhien")
                    camXuc = StaticPool.language != "en-US" ? "ngạc nhiên" : "surprised";
                else
                    camXuc = StaticPool.language != "en-US" ? "không" : "";


                var khauTrang = objectKM.KhauTrang + ""; 
                var deoKinh = objectKM.DeoKinh + "";
                var rauRia = objectKM.RauRia + "";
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
                lblTuoi.Text = StaticPool.language != "en-US" ? "Tuổi: " : "Age: " + tuoiStr;
                lblBieuCam.Text = StaticPool.language != "en-US" ? "Biểu cảm: " : "Emotion: " + camXuc;
                lblKhauTrang.Text = StaticPool.language != "en-US" ? "Khẩu trang: " : "Mask: " + khauTrang;
                lblRauRia.Text = StaticPool.language != "en-US" ? "Râu ria: " : "Beard: " + rauRia;
                lblDeoKinh.Text = StaticPool.language != "en-US" ? "Đeo kính: " : "Glass: " + deoKinh;

                #endregion

                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectKM.TenCam;

                if (!string.IsNullOrEmpty(objectKM.KinhDo) && objectKM.KinhDo != "0")
                {
                    khoiTaoMapControl();

                    hienViTriCamera();
                }
                else
                {
                    // Ẩn Panel2
                    splitContainer1.Panel2Collapsed = true;
                }

                //panelXemAnh.Width = panelXemAnh.Width + map.Width + 5;
                //picAnhDoiTuong.Width = picAnhDoiTuong.Width + map.Width + 5;

                if (picAnhDoiTuong.Image != null)
                {
                    btnBatZoom.Visible = true;
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

                MainForm.configs.isKichHienThongTinBS = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ThongTinKhuonMatKhac_Load: " + ex);
            }
        }
        #region Map
        GMapOverlay markers = new GMapOverlay("markers");

        private void khoiTaoMapControl()
        {
            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 100;//Maximum Zoom
            map.Zoom = 12;


            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;

            map.SetPositionByKeywords("Hanoi, Vietnam");
        }
        private void hienViTriCamera()
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();

                double _vido = 0;
                double _kinhDo = 0;
                double.TryParse(objectKM.ViDo + "", out _vido);
                double.TryParse(objectKM.KinhDo + "", out _kinhDo);

                if (_vido != 0 && _kinhDo != 0)
                {
                    txtTenDiemGS.Visible = true;
                    map.Visible = true;
                }
                else
                {
                    // Ẩn Panel2
                    splitContainer1.Panel2Collapsed = true;
                }
                PointLatLng pointCam = new PointLatLng(_vido, _kinhDo);
                Bitmap iconCam = Properties.Resources.blue;

                GMarkerGoogle marker = new GMarkerGoogle(pointCam, iconCam);
                marker.ToolTip = new GMapToolTip(marker);
                marker.ToolTip.Fill = new SolidBrush(Color.DarkOrange);
                marker.ToolTip.Foreground = new SolidBrush(Color.White);
                marker.ToolTip.Stroke = new Pen(new SolidBrush(Color.Red));
                marker.ToolTip.Offset = new Point(30, -30);

                marker.ToolTipMode = MarkerTooltipMode.Always;
                string bsText = StaticPool.language != "en-US" ? "Khuôn mặt" : "Object";
                string locationText = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: ";
                string viDoText = StaticPool.language != "en-US" ? "Vĩ độ" : "Lat";
                string kinhDoText = StaticPool.language != "en-US" ? "Kinh độ" : "Long";
                marker.ToolTipText = $"{bsText}\n - {locationText} {objectKM.TenCam}.\n - {viDoText}: {pointCam.Lat}.\n - {kinhDoText}: {pointCam.Lng}";

                markers.Markers.Add(marker);
                map.Overlays.Add(markers);

                map.Position = pointCam;

                map.Zoom--;
                map.Zoom++;

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        #endregion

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
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, copyAdrress);
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Them=True"))
                    {

                        string tienTo = "NV_";
                        DateTime now = MainForm.configs.GetDateTimeFromServer();
                        string pathFileAnh = "";
                        pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                        if (File.Exists(objectKM.PathAIDacTinhKM))
                        {
                            FileUploader fileUploader = new FileUploader(Configuration.ipSyncImageServer, Configuration.portSyncImage, Configuration.tokenSyncImage);

                            if (Configuration.IPMayChu != MainForm.configs.apiFaceIP)
                            {
                                fileUploader.UploadFilePro(objectKM.PathImageToanCanh, pathFileAnh);
                                fileUploader.UploadFilePro(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg");
                                fileUploader.UploadFilePro(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI");
                            }
                            else
                            {
                                File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                                File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                                File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);
                            }
                            

                            frmChiTietNguoiCB frm = new frmChiTietNguoiCB();
                            //frm.hienAnhDangKyNhanh(imageFile);
                            frm.hienAnhDangKyNhanh(pathFileAnh);

                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                if (MainForm.configs.AddNhanVien(frm.ThongTinNhanVien))
                                {
                                    MainForm.configs.LoadNhanviens();
                                    if (MainForm.configs.nhanViens.Count >= 10000)
                                    {
                                        frmQuestion frmNew = new frmQuestion();
                                        frmNew.Message = StaticPool.language != "en-US" ? "Do you want to synchronize face data??" : "";
                                        if (frmNew.ShowDialog() == DialogResult.OK)
                                        {
                                            MainForm.configs.UpdateCapNhapThongTinData();
                                            //gui lenh cap nhat du lieu sang FaceVerifyBienBac                                    
                                        }
                                    }
                                    else
                                        MainForm.configs.UpdateCapNhapThongTinData();
                                }
                            }
                        }
                        else
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
                            frm.ShowDialog();
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainForm.configs.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                { 
                    if (MainForm.configs.currentUser.QuanLyNhanVien.Contains("Sua=True"))
                    {
                        string tienTo = "NV_";
                        DateTime now = MainForm.configs.GetDateTimeFromServer();
                        string pathFileAnh = "";
                        pathFileAnh = MainForm.configs.CreateImageFolder_DKXeThang() + "\\" + tienTo + now.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";
                        if (File.Exists(objectKM.PathAIDacTinhKM))
                        {
                            FileUploader fileUploader = new FileUploader(Configuration.ipSyncImageServer, Configuration.portSyncImage, Configuration.tokenSyncImage);

                            if (Configuration.IPMayChu != MainForm.configs.apiFaceIP)
                            {
                                fileUploader.UploadFilePro(objectKM.PathImageToanCanh, pathFileAnh);
                                fileUploader.UploadFilePro(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg");
                                fileUploader.UploadFilePro(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI");
                            }
                            else
                            {
                                File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                                File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                                File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);
                            }

                            frmDanhSachNguoiCB frm = new frmDanhSachNguoiCB();

                            //frm.fileAnhBoSungNhanh = imageFile;
                            frm.fileAnhBoSungNhanh = pathFileAnh;
                            frm.ShowDialog();

                        }
                        else
                        {
                            frmMessage frm = new frmMessage();
                            frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ chất lượng đăng ký mẫu" : "The face image is not of good enough quality for sample registration";
                            frm.ShowDialog();
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = this.MaUID;
                frm.EVDateTime = objectKM.EventDateTime;
                frm.IDEventMin = objectKM.IdEvent;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            btnAdd.Visible = true;
            btnEdit.Visible = true;
        }

        private void btnBatZoom_Click(object sender, EventArgs e)
        {

            if (panelXemAnh.Visible == false)
            {
                panelXemAnh.Visible = true;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Off Zoom";
                return;
            }
            else
            {
                panelXemAnh.Visible = false;
                chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
                btnBatZoom.Text = "Zoom";
                return;
            }
        }

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    MainForm.configs.SaveImage(bmpGoc, copyAdrress);
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                //if (MainForm.configs.currentUser.BCSuKien.Contains("Sua=True"))
                if (MainForm.configs.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string bangEvent = "tblEvent_" + objectKM.EventDateTime.ToString("yyyy_MM");
                        Int64 idFaceEvent = objectKM.IdEvent;
                        string lido = StaticPool.language != "en-US" ? "Bỏ qua" : "Skip";
                        if (frm.LyDo == lido)
                        {
                            string command = "update " + bangEvent + " set TrangThaiKiemDuyet = 2, NguoiKiemDuyet = N'" + MainForm.configs.currentUser.Name + "' where ID = " + idFaceEvent + "";
                            if (MainForm.configs.ExecuteCommand(command))
                            {

                            }
                        }
                        else
                        {
                            string command = "update " + bangEvent + " set TrangThaiKiemDuyet = 1, NguoiKiemDuyet = N'" + MainForm.configs.currentUser.Name + "', GhiChuKiemDuyet = N'" + frm.LyDo + "' where ID = " + idFaceEvent + "";
                            if (MainForm.configs.ExecuteCommand(command))
                            {
                            }
                        }

                        MainForm.configs.thongTinObjectKhongHienThi.idEvent = objectKM.IdEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        MainForm.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 1;
                        MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhuonMat";
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    //frm.Message = "Tài khoản của bạn không được quyền thao tác này";
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                }

                this.Close();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

    }
}
