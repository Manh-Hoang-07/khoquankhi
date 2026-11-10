using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;
using Newtonsoft.Json;
using SilverSea.Video.Tools;
using static SilverSea.Video.Tools.CHCNetSDK;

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
using System.Runtime.InteropServices;
using SilverSea.Untilities;

namespace STM_KhaiThac_AnNinh
{
    public partial class ThongTinKhuonMatKhac2 : Form
    {
        public string MaUID = "";// Ulid.NewUlid().ToString();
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

        public ThongTinKhuonMatKhac2()
        {
            InitializeComponent();

            lblTieuDe.BackColor = lblNgayGio.BackColor = btnCopyAnh.BackColor =  StaticPool.SilverSeaColors.Color_PanelTop;

        }




        Bitmap bmpAnhGoc = null;
        private void ThongTinKhuonMatKhac_Load(object sender, EventArgs e)
        {
            try
            {
                lblNgayGio.Text = objectKM.TenCam + " " + objectKM.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                btnAdd.Enabled = true;
                btnEdit.Enabled = true;

                string commandString = "select top(1) * from tblEvent_" + objectKM.EventDateTime.ToString("yyyy_MM") + " where ID = " + objectKM.IdEvent;

                DataTable table = MainForm.configs.GetTable(commandString);
                if (table != null)
                {

                    DataRow dtr = table.Rows[0];

                    objectKM.LoaiBaoCao = "khuon_mat";
                    objectKM.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                    //objectKM.TenCam = dtr["TenCam"].ToString();

                    //objectKM.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                    objectKM.MaSoDiemGS = Convert.ToInt32(dtr["CameraID"].ToString());

                    objectKM.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());
                    //objectKM.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                    //objectKM.TenDoiTuong = dtr["TenNhanVien"].ToString();
                    objectKM.IdDoiTuong = Convert.ToInt32(dtr["IDNhanVien"].ToString());

                    objectKM.PhongBan = dtr["PhongBan"].ToString();
                    objectKM.ChucVu = dtr["ChucVu"].ToString();

                    objectKM.NamSinh = dtr["NamSinh"].ToString();
                    objectKM.VuViec = dtr["VuViec"].ToString();
                    objectKM.BietDanh = dtr["BietDanh"].ToString();
                    objectKM.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                    objectKM.DiaChi = dtr["DiaChi"].ToString(); ;
                    objectKM.Nhom = "";
                    objectKM.GhiChu = dtr["GhiChu"].ToString();




                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                    //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI
                    if (MainForm.configs.localReport)
                    {
                        objectKM.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                        objectKM.FileAnh = dtr["FileAnh"].ToString();

                        objectKM.PathImageAIObj = dtr["FileAnh"].ToString();
                        objectKM.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                        objectKM.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                        objectKM.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                    }
                    else
                    {
                        objectKM.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), MainForm.configs.ipMayCATP);
                        objectKM.FileAnh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());

                        objectKM.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), dtr["IPMayXuLy"].ToString());
                        objectKM.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), dtr["IPMayXuLy"].ToString());
                        objectKM.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", dtr["IPMayXuLy"].ToString());
                        objectKM.PathAIDacTinhKM = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), dtr["IPMayXuLy"].ToString());

                    }


                    objectKM.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                    objectKM.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                    objectKM.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                    objectKM.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                    objectKM.ListFaceRecs = dtr["ListRec"].ToString();

                    //objectKM.MaKhongMoCua = dtr["MaKhongMoCua"].ToString();

                    //if (dtr["IsMoCua"].ToString() != "")
                    //{
                    //    objectKM.IsMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());

                    //}

                    objectKM.GioiTinh = dtr["GioiTinh"].ToString();
                    objectKM.Tuoi = Convert.ToInt32(dtr["Tuoi"].ToString());
                    objectKM.CamXuc = dtr["CamXuc"].ToString();
                    objectKM.KhauTrang = dtr["KhauTrang"].ToString();
                    objectKM.DeoKinh = dtr["DeoKinh"].ToString();
                    objectKM.RauRia = dtr["RauRia"].ToString();

                    objectKM.IpMayXuLy = dtr["IPMayXuLy"].ToString();


                    objectKM.RecBienSo = new Rectangle(objectKM.FaceRecX, objectKM.FaceRecY, objectKM.FaceRecWidth, objectKM.FaceRecHeight);

                    objectKM.KinhDo = dtr["KinhDo"].ToString();
                    objectKM.ViDo = dtr["ViDo"].ToString();
                    objectKM.MaUID = dtr["MaUID"].ToString();
                    countLapLai = Convert.ToInt32(dtr["CountLapLai"].ToString());
                    //dsChiTietKhuonMat.Add(objectKM);
                }
                table.Dispose();

                MainForm.configs.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong0);
                MainForm.configs.LoadAnh(objectKM.PathImageToanCanh, picAnhDoiTuong);

                bmpAnhGoc = new Bitmap(picAnhDoiTuong.Image);
                #region Ve Hinh KM len Anh
                Image image = picAnhDoiTuong.Image;

                int fontSize = 30;
                Font font = new Font("Arial", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
                Pen pen = new Pen(Color.Yellow, 2);
                if (objectKM.ListFaceRecs != "")
                {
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

                if (MaUID != "")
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
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ: " : "Longitude: " + objectKM.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectKM.ViDo;

                //khoiTaoMapControl();

                //hienViTriCamera();

                //panelXemAnh.Width = panelXemAnh.Width + map.Width + 5;
                //picAnhDoiTuong.Width = panelXemAnh.Width;

                if (picAnhDoiTuong.Image != null)
                {
                    btnBatZoom.Visible = true;
                    MainForm.configs.SaveImage((Bitmap)picAnhDoiTuong.Image, Application.StartupPath + "/XemAnh/XemAnh.jpg");
                }

            }
            catch (Exception ex)
            {
                //Logger.ERROR("Lỗi truy cập CSDL/DisplayEventReport(): " + ex.ToString());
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

                double _vido = Convert.ToDouble(objectKM.ViDo);
                double _kinhDo = Convert.ToDouble(objectKM.KinhDo);

                PointLatLng pointCam = new PointLatLng(_vido, _kinhDo);
                Bitmap iconCam = Properties.Resources.blue;

                GMarkerGoogle marker = new GMarkerGoogle(pointCam, iconCam);
                marker.ToolTip = new GMapToolTip(marker);
                marker.ToolTip.Fill = new SolidBrush(Color.DarkOrange);
                marker.ToolTip.Foreground = new SolidBrush(Color.White);
                marker.ToolTip.Stroke = new Pen(new SolidBrush(Color.Red));
                marker.ToolTip.Offset = new Point(30, -30);

                marker.ToolTipMode = MarkerTooltipMode.Always;
                marker.ToolTipText = $" - Tên điểm GS: {objectKM.TenCam}.\n - Vĩ độ: {pointCam.Lat}.\n - Kinh độ: {pointCam.Lng}";




                markers.Markers.Add(marker);
                map.Overlays.Add(markers);

                //map.ZoomAndCenterMarkers("markers");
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
                saveFileDialog1.FileName = objectKM.PathImageToanCanh;
                //saveFileDialog1.FileName = "anh" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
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
                            File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                            File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                            File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);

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
                                        frmNew.Message = StaticPool.language != "en-US" ? "Bạn có muốn đồng bộ dữ liệu không?" : "Do you want to synchronize data?";
                                        if (frmNew.ShowDialog() == DialogResult.OK)
                                        {
                                            MainForm.configs.UpdateCapNhapThongTin();
                                            //gui lenh cap nhat du lieu sang FaceVerifyBienBac                                    
                                        }
                                    }
                                    else
                                        MainForm.configs.UpdateCapNhapThongTin();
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
                        frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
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
                            File.Copy(objectKM.PathImageToanCanh, pathFileAnh, true);
                            File.Copy(objectKM.PathImageAIObj, pathFileAnh + "KM.jpg", true);
                            File.Copy(objectKM.PathAIDacTinhKM, pathFileAnh + "DacDiemAI", true);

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
                        frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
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
            panelXemAnh.Visible = true;
            chromiumWebBrowser1.LoadUrl("file:///" + Application.StartupPath + "/XemAnh/XemAnh.html");
        }

        private void btnDacTinh_Click(object sender, EventArgs e)
        {
            panelDacTinh.Visible = !panelDacTinh.Visible;
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh;
                //saveFileDialog1.FileName = "anh" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // create video source
                    string copyAdrress = saveFileDialog1.FileName;
                    MainForm.configs.SaveImage(bmpAnhGoc, copyAdrress);
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.ToString());
            }
        }

        private void btnVideo_Click(object sender, EventArgs e)
        {
            try
            {
                string commandGetinfor_GhiHinh = "select top(1) * from tblRecordingFile where CameraID = " + objectKM.MaSoDiemGS + " and CreationTime <= '" + objectKM.EventDateTime + "' order by id desc";
                //MessageBox.Show(commandGetinfor_GhiHinh);
                DataTable dt = MainForm.configs.databaseConnection_Cam.GetTable(commandGetinfor_GhiHinh);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dtr = dt.Rows[0];
                    string fileGhiHinh = dtr["Location"].ToString();
                    DateTime CreationTime = Convert.ToDateTime(dtr["CreationTime"].ToString());
                    double deltatime = (objectKM.EventDateTime - CreationTime).TotalSeconds;
                    MainForm.configs.MoVideoTuView100(deltatime, fileGhiHinh);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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
                    //frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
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
    }
}
