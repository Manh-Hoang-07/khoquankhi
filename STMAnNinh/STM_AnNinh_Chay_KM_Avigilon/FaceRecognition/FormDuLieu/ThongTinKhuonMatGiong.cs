using Newtonsoft.Json;
using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Nest;

namespace STM_AnNinh
{
    public partial class ThongTinKhuonMatGiong : Form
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

        public ThongTinKhuonMatGiong()
        {
            InitializeComponent();
        }

        Bitmap bmpAnhGoc = null;
        private void ThongTinKhuonMatGiong_Load(object sender, EventArgs e)
        {
            try
            {
                btnDoiAnhGomNhom.Visible = true;
                btnBatZoom.Visible = true;
                lblTieuDe.Text = StaticPool.language != "en-US" ? "KHUÔN MẶT PHÁT HIỆN " : "FACE:  " + $"-{objectKM.TenCam}";
                lblNgayGio.Text = objectKM.TenCam + " " + objectKM.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                MainForm.configs.LoadAnh(objectKM.PathImageAIObj, picMatDoiTuong);
                MainForm.configs.LoadAnh(objectKM.FileAnhTrungKhop + "KM.jpg", picKhuonMatTemp); ;
                MainForm.configs.LoadAnh(objectKM.PathImageToanCanh, picAnhDoiTuong);
                bmpAnhGoc = new Bitmap(picAnhDoiTuong.Image);
                //Clipboard.SetText(commandString);
                //MessageBox.Show(commandString);
                

                #region Ve Hinh KM len Anh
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
                                    g.DrawString(hoTen, font, Brushes.Yellow, recx, recy - fontSize);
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

                using (Graphics g2= Graphics.FromImage(image2))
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

                txtTenNhanVien.Text = objectKM.TenDoiTuong;
                txtChucVu.Text = objectKM.ChucVu + "";
                txtDiaChi.Text = objectKM.DiaChi + "";
                txtNamSinh.Text = objectKM.NamSinh + "";
                txtPhongBan.Text = objectKM.PhongBan + "";
                txtNhom.Text = objectKM.Nhom + "";
                txtGhiChu.Text = objectKM.GhiChu + "";
                //txtDienThoai.Text = objectKM.DienThoai + "";
                //txtEmail.Text = objectKM.Email + "";
                //txtCCCD.Text = objectKM.MaDinhDanh + "";

                double diemso = Convert.ToDouble(objectKM.DiemDoiChieuHienThi);
                double diemsoGH = Convert.ToDouble(objectKM.NguongChonTrackbarDoiChieu);
                lblNguong.Text = diemso.ToString("n2") + " / " + diemsoGH.ToString();

                #region Hiện ảnh các ảnh đã đăng ký của đối tượng lên 
                Int64 idNhanVien = objectKM.IdDoiTuong;
                if (idNhanVien > -1)
                {
                    NhanVien nhanVien = MainForm.configs.nhanViens.GetNhanVienByID(idNhanVien);
                    if (nhanVien != null)
                    {
                        if (nhanVien.ThongTinKhuonMat.Count > 0)
                        {
                            for (int i = 0; i < nhanVien.ThongTinKhuonMat.Count; i++)
                            {
                                JsonAnhKhuonMat json = nhanVien.ThongTinKhuonMat[i];
                                //MessageBox.Show(json.fileAnh + "KM.jpg");
                                //if (File.Exists(json.fileAnh + "KM.jpg"))
                                {
                                    PictureBox pic = new PictureBox();
                                    //pic.Image = Image.FromFile(json.fileAnh + "KM.jpg");
                                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                                    pic.Height = picKhuonMatTemp.Height;
                                    pic.Width = picKhuonMatTemp.Width;
                                    MainForm.configs.LoadAnh(json.fileAnh + "KM.jpg", pic);
                                    flowLayoutPanel1.Controls.Add(pic);
                                }
                            }
                        }
                    }
                }
                #endregion

                string maKhongMoCua = objectKM.MaKhongMoCua;
                if (maKhongMoCua.Contains("999"))
                {
                    lblTieuDe.Text += StaticPool.language != "en-US" ? " - NGHI NGỜ GIẢ MẠO" : " - SPOOFING";
                }


                btnDoiAnhGomNhom.Visible = File.Exists(objectKM.PathAIDacTinhKM);

                if (countLapLai > 0)
                {
                    btnDoiAnhGomNhom.Visible = true;
                }
                else
                {
                    btnDoiAnhGomNhom.Visible = false;
                }    
                txtTenDiemGS.Text = StaticPool.language != "en-US" ? "Tên điểm GS: " : "Location: " + objectKM.TenCam;
                txtKinhDo.Text = StaticPool.language != "en-US" ? "Kinh độ : " : "Longitude: " + objectKM.KinhDo;
                txtViDo.Text = StaticPool.language != "en-US" ? "Vĩ độ : " : "Latitude: " + objectKM.ViDo;

                //khoiTaoMapControl();
                //hienViTriCamera();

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

        private void btnDoiAnhGomNhom_Click(object sender, EventArgs e)
        {
            try
            {
                frmHienAnhGomNhom frm = new frmHienAnhGomNhom();
                frm.MaUID = MaUID;
                frm.EVDateTime = objectKM.EventDateTime;
                frm.IDEventMin = objectKM.IdEvent;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void picKhuonMatTemp_DoubleClick(object sender, EventArgs e)
        {
            //string fileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
            //if (File.Exists(fileAnhTrungKhop + "KM.jpg"))
            //{
            //currentKMTemp = fileAnhTrungKhop + "KM.jpg";
            //currentDacDiemTemp = fileAnhTrungKhop + "DacDiemAI";

            //try
            //{

            //    File.Copy(currentDacDiemTemp, "c:\\temp");
            //    File.Copy(currentKMTemp, "c:\\temp.jpg");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}


        }


        private int countDemNguoc = 0;
        public int CountDemNguoc
        {
            get { return countDemNguoc; }
            set
            {
                countDemNguoc = value;
                timer1.Start();
                lblTime.Visible = true;
                lblTime.Text = countDemNguoc.ToString();
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (countDemNguoc > 0)
            {
                lblTime.Text = countDemNguoc.ToString();
                countDemNguoc--;
            }
            else
            {
                this.Close();
            }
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCopyAnhGoc_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.FileName = objectKM.PathImageToanCanh.Substring(objectKM.PathImageToanCanh.LastIndexOf("\\") + 1);
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string copyAdrress = saveFileDialog1.FileName;
                    MainForm.configs.SaveImage(bmpAnhGoc, copyAdrress);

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
                if(MainForm.configs.currentUser != null)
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
                        MainForm.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "KhuonMatCanhBao";
                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    //frm.Message = "Tài khoản của bạn không được quyền thao tác này";
                    frm.Message = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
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
