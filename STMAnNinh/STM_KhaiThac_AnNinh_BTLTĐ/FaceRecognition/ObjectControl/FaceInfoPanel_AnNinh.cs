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

namespace STM_KhaiThac_AnNinh
{
    public partial class FaceInfoPanel_AnNinh : UserControl
    {
        public FaceInfoPanel_AnNinh()
        {
            InitializeComponent();
            picGiaMao.Parent = pictureBoxFaceImage;
        }

        private List<string> listFileAnhs = new List<string>();
        public List<string> ListFileAnhs
        {
            get { return listFileAnhs; }
            set { listFileAnhs = value; }
        }

        public string TieuDe
        {
            set { 
                lblTieuDe.Text = value;
                if (lblTieuDe.Text == "Đánh nhau")
                    lblTieuDe.BackColor = Color.Brown;
                else if (lblTieuDe.Text == "Vùng cấm")
                    lblTieuDe.BackColor = Color.DarkOrange;
                else if (lblTieuDe.Text == "Đám đông")
                    lblTieuDe.BackColor = Color.Violet;
                else if (lblTieuDe.Text == "Vũ khí")
                    lblTieuDe.BackColor = Color.Red;
                else if (lblTieuDe.Text == "Cảnh báo Ngã")
                    lblTieuDe.BackColor = Color.DeepPink;
                else if (lblTieuDe.Text == "Khói cháy")
                    lblTieuDe.BackColor = Color.Orange;
                else if (lblTieuDe.Text == "Cam che")
                    lblTieuDe.BackColor = Color.Blue;
                else if (lblTieuDe.Text == "Tai nạn")
                    lblTieuDe.BackColor = Color.LightCoral;
            }
        }

        

        private string tenCam = "CAM ";
        public string TenCam
        {
            get { return tenCam; }
            set { tenCam = value; }
        }

        public bool IsChon
        {
            get { return chkChon.Checked; }
            set { chkChon.Checked = value; }
        }
        public bool IsGiaMao
        {
            set
            {
                if (value)
                    MainForm.configs.SetControlPropertyValue(picGiaMao, "Image", Properties.Resources.giamao);
            }
        }
        public bool HienLuaChon
        {
            set { chkChon.Visible = value; }
        }
        public Int64 IDEvent = -1;
        public string tblTenBang = "";
        public string ipMayXuLy = "";
        public int loaiBaoCao = 0;//0-khuon mat;1-Bien so
        public bool isDoiChieuOK = false;

        private DateTime faceDateTime = DateTime.Now;
        public DateTime FaceDateTime
        {
            get { return faceDateTime; }
            set
            {
                faceDateTime = value;
                //labelDateTime.Text = faceDateTime.ToString("HH:mm:ss");
                //if (tenCam != "")
                //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", tenCam + "-" + faceDateTime.ToString("HH:mm:ss"));
                //else
                //    MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", faceDateTime.ToString("HH:mm:ss"));
            }
        }
        public string ThongTin
        {
            set
            {
                MainForm.configs.SetControlPropertyValue(labelThongTin, "Text", value);
            }
        }
        public string fileAnh = "";
        public string fileAnhGoc = "";
        public string MaDuyNhat = "";
        public string FaceImageFile
        {
            set {
                if (ipMayXuLy != "")
                {
                    string path = value;
                    string path1 = path.Substring(13);
                    string path2 = path.Substring(15);

                    if (char.IsDigit(path1[0]))
                        path2 = path1;

                    //string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    
                    path2 = "http://" + ipMayXuLy + ":85/" + path2;              
                    pictureBoxFaceImage.LoadAsync(path2);
                }
                else
                {
                    Configuration.logger.Information(value);
                    pictureBoxFaceImage.LoadAsync(value);
                }
            }
            // set { pictureBoxFaceImage.Load(value); }

        }

        //public Bitmap FaceImage
        //{
        //    //get
        //    //{
        //    //    if (pictureBoxFaceImage.Image != null)
        //    //        return (Bitmap)pictureBoxFaceImage.Image;
        //    //    return null;
        //    //}
        //    set { MainForm.configs.SetControlPropertyValue(pictureBoxFaceImage, "Image", value); }
        //}

        public string idElasticBienSo = "";
        private void kichDupChuot(object sender, EventArgs e)
        {
            //if (listFileAnhs.Count == 0)
            //{
                if (pictureBoxFaceImage.Image != null)
                {
                    //if (isDoiChieuOK)
                    //{
                    //    ThongTinDoiTuongGiong frm = new ThongTinDoiTuongGiong();
                    //    frm.IDEvent = IDEvent;
                    //    frm.dtEvent = faceDateTime;
                    //    frm.loaiBaoCao = loaiBaoCao;
                    //    frm.ShowDialog();
                    //}
                    //else
                    //{
                    //    if (loaiBaoCao == 0)
                    //    {
                    //        ThongTinDoiTuongKhac frm = new ThongTinDoiTuongKhac();
                    //        frm.IDEvent = IDEvent;
                    //        frm.dtEvent = faceDateTime;
                    //        frm.fileAnhAI = fileAnh;
                    //        frm.loaiBaoCao = loaiBaoCao;
                    //        frm.ShowDialog();
                    //    }
                    //    else if(loaiBaoCao == 1)//bien so xe
                    //    {
                    //        ThongTinBienSo frm = new ThongTinBienSo();

                    //        frm.thongtin = labelThongTin.Text;
                    //        //frm.chiTietJsonBienSoAI = new List<BienSoAI>();
                    //        //frm.recBienSo = new Rectangle();
                    //        //frm.ChiTietJsonLoaiXes = "";
                    //        //frm.imageFile = "";
                    //        frm.loaiBaoCao = "bs";
                    //        frm.tenBang = tblTenBang;
                    //        frm.idElasticBienSo = idElasticBienSo;
                    //        frm.bienso = idElasticBienSo;
                    //        frm.vehicleImagePath = fileAnh;
                    //        frm.ShowDialog();
                    //    }
                    //    else
                    //    {                  
                            ThongTinChiTietCanhBao frm = new ThongTinChiTietCanhBao();
                         
                            frm.IDEvent = IDEvent;
                            frm.dtEvent = faceDateTime;
                            frm.fileAnhAI = fileAnh;
                            frm.loaiBaoCao = loaiBaoCao;
                            frm.tblTenBang = tblTenBang;
                            frm.ShowDialog();
                    //    }    
                    //}
                }
            //}
            //else
            //{
            //    frmHienAnhGomNhomTiepXuc frm = new frmHienAnhGomNhomTiepXuc();
            //    frm.TenCam = tenCam;
            //    frm.FaceDateTime = faceDateTime;
            //    frm.FileAnh = fileAnh;
            //    frm.ListFileAnhs = listFileAnhs;
            //    frm.ShowDialog();
            //}   
        }

        public void StopFlash()
        {
          
            if (isDoiChieuOK)
                MainForm.configs.SetControlPropertyValue(labelThongTin, "BackColor", Color.Red);
        }

        private int count = 0;
        public List<ObjectChiTietJson> listChiTietJsons = new List<ObjectChiTietJson>();
        public void setColor(Color color)
        {
            labelThongTin.BackColor = color;
        }

        private void pictureBoxFaceImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkChon.Visible)
                {
                    chkChon.Checked = !chkChon.Checked;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
    }
}
