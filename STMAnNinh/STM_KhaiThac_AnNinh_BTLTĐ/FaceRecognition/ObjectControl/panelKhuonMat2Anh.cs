using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO;

namespace STM_KhaiThac_AnNinh
{
    public partial class panelKhuonMat2Anh : UserControl

    {

        private bool isChoPhepKichDup = false;
        public bool IsChoPhepKichDup
        {
            get { return isChoPhepKichDup; }
            set { isChoPhepKichDup = value; }
        }

        public string MaUID = "";
        public Int64 countLapLai = 0;
        public bool isDaLuuUIDLanDau = false;

        private KetQuaObjectAI objectKM = null;
        public KetQuaObjectAI ObjectKM
        {
            get { return objectKM; }
            set
            {
                objectKM = value;

                if (objectKM.Nhom.ToUpper().Contains("NHÂN VIÊN") || objectKM.Nhom.ToUpper().Contains("EMPLOYEE"))
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Black);
                }
                else if (objectKM.Nhom == "VIP")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(230, 26, 35));
                }
                else
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.FromArgb(170, 128, 0));
                }
                MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", objectKM.TenDoiTuong + "\n" + objectKM.TenCam + " - " + objectKM.EventDateTime.ToString("HH:mm:ss"));

                //if (File.Exists(value.FileAnhTrungKhop))
                //{

                //}

                //if (File.Exists(value.PathImageAIObj))
                //{
                //}

                Configuration.logger.Information("km TK " + value.FileAnhTrungKhop + "KM.jpg");
                Configuration.logger.Information("km " + value.PathImageAIObj);

                MainForm.configs.LoadAnh(value.FileAnhTrungKhop + "KM.jpg", picDangKy);
                MainForm.configs.LoadAnh(value.PathImageAIObj, pictureBoxFaceImage);

                if (value.IsGiaMao)
                {
                    MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);

                }
            }
        }

        public panelKhuonMat2Anh()
        {
            InitializeComponent();

            picGiaMao.Parent = pictureBoxFaceImage;
        }


        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (ObjectKM.IdEvent > -1 && pictureBoxFaceImage.Image != null)
            {
                if (ObjectKM.IsDoiChieuOK)
                {
                    ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
                else
                {
                    ThongTinKhuonMatKhac2 frm = new ThongTinKhuonMatKhac2();

                    frm.MaUID = this.MaUID;
                    frm.countLapLai = this.countLapLai;
                    frm.ObjectKM = this.objectKM;

                    frm.ShowDialog();
                }
            }
        }
    }

    //public partial class panelKhuonMat2Anh : UserControl
    //{
    //    public panelKhuonMat2Anh()
    //    {
    //        InitializeComponent();
    //        picGiaMao.Parent = pictureBoxFaceImage;
    //    }

    //    private string tenCam = "CAM ";
    //    public string TenCam
    //    {
    //        get { return tenCam; }
    //        set { tenCam = value; }
    //    }

    //    public bool IsChon
    //    {
    //        get { return chkChon.Checked; }
    //        set { chkChon.Checked = value; }
    //    }
    //    public bool IsGiaMao
    //    {
    //        set
    //        {
    //            if (value)
    //                MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
    //        }
    //    }
    //    public string ipMayXuLy = "";
    //    public string FileAnhTrungKhop
    //    {
    //        set
    //        {

    //            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
    //            {
    //                string path = value;
    //                string path1 = path.Substring(13);
    //                string path2 = path.Substring(15);

    //                if (char.IsDigit(path1[0]))
    //                    path2 = path1;

    //                //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
    //                path2 = "http://" + ipMayXuLy + ":85/" + path2;
    //                //pictureBoxFaceImage.LoadAsync(path2);
    //                //MessageBox.Show(path2);
    //                picDangKy.Load(path2 + "KM.jpg");
    //            }
    //            else
    //            {         
    //                picDangKy.Load(value + "KM.jpg");
    //                //if (File.Exists(value + "KM.jpg"))
    //                //    picDangKy.Load(value + "KM.jpg");
    //                //else
    //                //    picDangKy.Load(value);
    //                //MainForm.configs.SetControlPropertyValue(picDangKy, "Image", value);
    //            }
    //        }
    //    }
    //    public bool HienLuaChon
    //    {
    //        set { chkChon.Visible = value; }
    //    }
    //    public Int64 IDEvent = -1;
    //    public bool isDoiChieuOK = false;

    //    private DateTime faceDateTime = DateTime.Now;
    //    public DateTime FaceDateTime
    //    {
    //        get { return faceDateTime; }
    //        set
    //        {
    //            faceDateTime = value;
    //            //labelDateTime.Text = faceDateTime.ToString("HH:mm:ss");
    //            //if (tenCam != "")
    //            //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", tenCam + "-" + faceDateTime.ToString("HH:mm:ss"));
    //            //else
    //            //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", faceDateTime.ToString("HH:mm:ss"));
    //        }
    //    }
    //    public string MaDuyNhat = "";
    //    public string ThongTin
    //    {
    //        set
    //        {
    //            MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", value);
    //        }
    //    }
    //    public string fileAnh = "";
    //    public string fileAnhGoc = "";
    //    public string FaceImageFile
    //    {
    //        set {
    //            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
    //            {
    //                string path = value;
    //                string path1 = path.Substring(13);
    //                string path2 = path.Substring(15);

    //                if (char.IsDigit(path1[0]))
    //                    path2 = path1;

    //                //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
    //                path2 = "http://" + ipMayXuLy + ":85/" + path2;      

    //                pictureBoxFaceImage.LoadAsync(path2);
    //            }
    //            else
    //            {      
    //                pictureBoxFaceImage.LoadAsync(value);
    //            }
    //        }
    //        // set { pictureBoxFaceImage.Load(value); }

    //    }

    //    private void kichDupChuot(object sender, EventArgs e)
    //    {
    //        if (pictureBoxFaceImage.Image != null)
    //        {
    //            if (isDoiChieuOK)
    //            {
    //                ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
    //                frm.IDEvent = IDEvent;
    //                frm.dtEvent = faceDateTime;
    //                frm.ShowDialog();
    //            }
    //            else
    //            {
    //                ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
    //                frm.IDEvent = IDEvent;
    //                frm.dtEvent = faceDateTime;
    //                frm.fileAnhAI = fileAnh;
    //                frm.ShowDialog();
    //            }
    //        }
    //    }

    //    public void StopFlash()
    //    {

    //        if (isDoiChieuOK)
    //            MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
    //    }

    //    private int count = 0;

    //    public void setColor(Color color)
    //    {
    //        labelThongTin.BackColor = color;
    //    }

    //    private void pictureBoxFaceImage_Click(object sender, EventArgs e)
    //    {
    //        try
    //        {
    //            if (chkChon.Visible)
    //            {
    //                chkChon.Checked = !chkChon.Checked;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Configuration.logger.Error(ex.ToString());
    //        }
    //    }
    //}

    //public partial class panelKhuonMat2Anh : UserControl
    //{
    //    public panelKhuonMat2Anh()
    //    {
    //        InitializeComponent();
    //        picGiaMao.Parent = pictureBoxFaceImage;
    //    }

    //    private string tenCam = "CAM ";
    //    public string TenCam
    //    {
    //        get { return tenCam; }
    //        set { tenCam = value; }
    //    }

    //    public bool IsChon
    //    {
    //        get { return chkChon.Checked; }
    //        set { chkChon.Checked = value; }
    //    }
    //    public bool IsGiaMao
    //    {
    //        set
    //        {
    //            if (value)
    //                MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
    //        }
    //    }
    //    public string ipMayXuLy = "";
    //    public string FileAnhTrungKhop
    //    {
    //        set
    //        {

    //            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
    //            {
    //                string path = value;
    //                string path1 = path.Substring(13);
    //                string path2 = path.Substring(15);

    //                if (char.IsDigit(path1[0]))
    //                    path2 = path1;

    //                //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
    //                path2 = "http://" + ipMayXuLy + ":85/" + path2;
    //                //pictureBoxFaceImage.LoadAsync(path2);
    //                //MessageBox.Show(path2);
    //                picDangKy.Load(path2 + "KM.jpg");
    //            }
    //            else
    //            {
    //                picDangKy.Load(value + "KM.jpg");
    //                //if (File.Exists(value + "KM.jpg"))
    //                //    picDangKy.Load(value + "KM.jpg");
    //                //else
    //                //    picDangKy.Load(value);
    //                //MainForm.configs.SetControlPropertyValue(picDangKy, "Image", value);
    //            }
    //        }
    //    }
    //    public bool HienLuaChon
    //    {
    //        set { chkChon.Visible = value; }
    //    }
    //    public Int64 IDEvent = -1;
    //    public bool isDoiChieuOK = false;

    //    private DateTime faceDateTime = DateTime.Now;
    //    public DateTime FaceDateTime
    //    {
    //        get { return faceDateTime; }
    //        set
    //        {
    //            faceDateTime = value;
    //            //labelDateTime.Text = faceDateTime.ToString("HH:mm:ss");
    //            //if (tenCam != "")
    //            //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", tenCam + "-" + faceDateTime.ToString("HH:mm:ss"));
    //            //else
    //            //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", faceDateTime.ToString("HH:mm:ss"));
    //        }
    //    }
    //    public string MaDuyNhat = "";
    //    public string ThongTin
    //    {
    //        set
    //        {
    //            MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", value);
    //        }
    //    }
    //    public string fileAnh = "";
    //    public string fileAnhGoc = "";
    //    public string FaceImageFile
    //    {
    //        set
    //        {
    //            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
    //            {
    //                string path = value;
    //                string path1 = path.Substring(13);
    //                string path2 = path.Substring(15);

    //                if (char.IsDigit(path1[0]))
    //                    path2 = path1;

    //                //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
    //                path2 = "http://" + ipMayXuLy + ":85/" + path2;

    //                pictureBoxFaceImage.LoadAsync(path2);
    //            }
    //            else
    //            {
    //                pictureBoxFaceImage.LoadAsync(value);
    //            }
    //        }
    //        // set { pictureBoxFaceImage.Load(value); }

    //    }

    //    private void kichDupChuot(object sender, EventArgs e)
    //    {
    //        if (pictureBoxFaceImage.Image != null)
    //        {
    //            if (isDoiChieuOK)
    //            {
    //                ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
    //                frm.ObjectKM = dbjectKM;
    //                frm.dtEvent = faceDateTime;
    //                frm.ShowDialog();
    //            }
    //            else
    //            {
    //                ThongTinKhuonMatKhac frm = new ThongTinKhuonMatKhac();
    //                //frm.IDEvent = IDEvent;
    //                //frm.dtEvent = faceDateTime;
    //                //frm.fileAnhAI = fileAnh;
    //                frm.ShowDialog();
    //            }
    //        }
    //    }

    //    public void StopFlash()
    //    {

    //        if (isDoiChieuOK)
    //            MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
    //    }

    //    private int count = 0;

    //    public void setColor(Color color)
    //    {
    //        labelThongTin.BackColor = color;
    //    }

    //    private void pictureBoxFaceImage_Click(object sender, EventArgs e)
    //    {
    //        try
    //        {
    //            if (chkChon.Visible)
    //            {
    //                chkChon.Checked = !chkChon.Checked;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Configuration.logger.Error(ex.ToString());
    //        }
    //    }
    //}

}
