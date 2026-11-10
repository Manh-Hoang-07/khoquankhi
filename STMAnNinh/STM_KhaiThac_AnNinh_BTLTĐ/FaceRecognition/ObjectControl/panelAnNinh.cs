using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class panelAnNinh : UserControl
    {
        private KetQuaObjectAI objectAN = null;
        public KetQuaObjectAI ObjectAN
        {
            get { return objectAN; }
            set
            {
                objectAN = value;

                if (objectAN.LoaiBaoCao == "vung_cam")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM \n" : "PROHIBITED ZONE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "dam_dong")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "ĐÁM ĐÔNG \n" : "CROWD \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "khoi_chay")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkRed);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHÓI CHÁY \n" : "FIRE SMOKE \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "khautrang_kinhram")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Purple);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    //MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", "KHẨU TRANG & KÍNH RÂM \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "KHẨU TRANG & KÍNH RÂM \n" : "MASKS & SUNGLASSES \n" + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "nga")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "NGƯỜI NẰM \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
                }
                else if (objectAN.LoaiBaoCao == "vung_cam_km")
                {
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.DarkOrange);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "ForeColor", Color.White);
                    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", StaticPool.language != "en-US" ? "VÙNG CẤM (KM) \n" : "FALL \n" + objectAN.TenCam + " - " + objectAN.EventDateTime.ToString("HH:mm:ss"));
                    MainForm.configs.LoadAnh(objectAN.PathImageAIObj.Substring(0, objectAN.PathImageAIObj.Length - 4) + "KM.jpg", pictureBoxFaceImage);
                }
                Configuration.logger.Information(objectAN.PathImageAIObj);

                //MainForm.configs.LoadAnh(objectAN.PathImageAIObj, pictureBoxFaceImage);
            }
        }
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        public panelAnNinh()
        {
            InitializeComponent();
        }
        private void panelAnNinh_Load(object sender, EventArgs e)
        {

        }

        private void hienThiChiTiet(object sender, EventArgs e)
        {
            if (pictureBoxFaceImage.Image != null)
            {
                ThongTinAnNinh frm = new ThongTinAnNinh();
                frm.countLapLai = this.countLapLai;
                frm.ObjectAN = this.objectAN;

                frm.ShowDialog();
            }

        }


    }


    //public partial class panelAnNinh : UserControl
    //{
    //    public panelAnNinh()
    //    {
    //        InitializeComponent();

    //        picGiaMao.Parent = pictureBoxFaceImage;
    //    }
    //    public int indexCam = 0;
    //    private string tenCam = "CAM ";
    //    public string TenCam
    //    {
    //        get { return tenCam; }
    //        set { tenCam = value; }
    //    }

    //    private string kinhDo = "0.0";
    //    public string KinhDo
    //    {
    //        get { return kinhDo; }
    //        set { kinhDo = value; }
    //    }

    //    private string viDo = "0.0";
    //    public string ViDo
    //    {
    //        get { return viDo; }
    //        set { viDo = value; }
    //    }

    //    private bool isDoiMau = false;
    //    public bool IsDoiMau
    //    {
    //        get { return isDoiMau; }
    //        set { isDoiMau = value; }
    //    }
    //    private Color setcolor = Color.Red;
    //    public void SetColor(Color color)
    //    {
    //        labelThongTin.BackColor = color;
    //    }
    //    public bool IsGiaMao
    //    {
    //        set
    //        {
    //            if (value)
    //                MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
    //        }
    //    }
    //    private bool isChoPhepKichDup = false;
    //    public bool IsChoPhepKichDup
    //    {
    //        get { return isChoPhepKichDup; }
    //        set { isChoPhepKichDup = value; }
    //    }

    //    public Int64 countLapLai = 0;
    //    public Int64 IDEvent = -1;
    //    public Int64 indexCamera = 0;

    //    private string loaiBaoCao = "";
    //    public string LoaiBaoCao
    //    {
    //        get { return loaiBaoCao; }
    //        set
    //        {

    //            loaiBaoCao = value;

    //            if (loaiBaoCao == "vungcam")
    //            {
    //                labelThongTin.BackColor = Color.DarkViolet;
    //                labelThongTin.ForeColor = Color.White;
    //            }
    //            else if (loaiBaoCao == "damdong")
    //            {
    //                labelThongTin.BackColor = Color.Purple;
    //                labelThongTin.ForeColor = Color.White;
    //            }
    //        }

    //    }

    //    private string pathImageAIObj = "";
    //    public string PathImageAIObj
    //    {
    //        get { return pathImageAIObj; }
    //        set { pathImageAIObj = value; }
    //    }

    //    private string pathImageToanCanh = "";
    //    public string PathImageToanCanh
    //    {
    //        get { return pathImageToanCanh; }
    //        set { pathImageToanCanh = value; }
    //    }

    //    private string pathImageToanCanhVeHinh = "";
    //    public string PathImageToanCanhVeHinh
    //    {
    //        get { return pathImageToanCanhVeHinh; }
    //        set { pathImageToanCanhVeHinh = value; }
    //    }

    //    public bool isDoiChieuOK = false;
    //    public Int64 idDoiTuong = -1;
    //    public bool isDaLuuUIDLanDau = false;

    //    private DateTime eventDateTime = DateTime.Now;
    //    public DateTime EventDateTime
    //    {
    //        get { return eventDateTime; }
    //        set { eventDateTime = value; }
    //    }
    //    public string ThongTin
    //    {
    //        set { labelThongTin.Text = value; }
    //    }




    //    private void panelAnNinh_Load(object sender, EventArgs e)
    //    {
    //        if (File.Exists(pathImageToanCanhVeHinh))
    //        {
    //            pictureBoxFaceImage.Load(pathImageToanCanhVeHinh);
    //        }
    //        else
    //        {
    //            if (File.Exists(pathImageToanCanh))
    //            {
    //                pictureBoxFaceImage.Load(pathImageToanCanh);
    //            }
    //        }
    //    }
    //}
}
