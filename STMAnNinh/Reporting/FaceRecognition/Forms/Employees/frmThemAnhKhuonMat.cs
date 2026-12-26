using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using System.Drawing.Imaging;
using SilverSea.Untilities;
using Newtonsoft.Json;
using System.Net;
using System.Text.RegularExpressions;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Imaging;

namespace STM_KhaiThac_AnNinh.Forms.Employees
{
    public partial class frmThemAnhKhuonMat : Form
    {
        public frmThemAnhKhuonMat()
        {
            InitializeComponent();
            Lang.Apply(this);
        }
        public string tienTo = "KM_";    

        public Int64 idTheThang = -1;

        private bool isThemMoi = false;
        public bool IsThemMoi
        {
            get { return isThemMoi; }
            set { isThemMoi = value; }
        }

        private JsonAnhKhuonMat jsonAnhKhuonMat = new JsonAnhKhuonMat();
        public JsonAnhKhuonMat JsonAnhKhuonMat
        {
            get { return jsonAnhKhuonMat; }
            set { jsonAnhKhuonMat = value; }
        }

        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                if (isThemMoi)
                {

                }
                else //trường hợp là sửa, load lên các thông tin
                {
                    if (jsonAnhKhuonMat.fileAnh != "")
                    {
                        ImageService.LoadAnh(jsonAnhKhuonMat.fileAnh, picFileAnh);
                        ImageService.LoadAnh(jsonAnhKhuonMat.fileAnh + "KM.jpg", picAnhKM);
                        ImageService.layDacDiem(jsonAnhKhuonMat.fileAnh + "DacDiemAI", ref dacDiemKM);

                    }
                    chkDatLamAnhChinh.Checked = jsonAnhKhuonMat.anhChinh;
                }
            }
            catch(Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong frmEditPlateNumber_Load", ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                ////string fileAnh_Old = "";
                ////if (!isThemMoi && jsonAnhXeThang.fileAnh != "")
                ////    fileAnh_Old = jsonAnhXeThang.fileAnh;
                
                ////luu anh Khuon mat

                jsonAnhKhuonMat.fileAnh = currentFileAnhDangKy;
                jsonAnhKhuonMat.anhChinh = chkDatLamAnhChinh.Checked;

            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnOK_Click", ex);
            }
        }

        private async void btnMoFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (radChonTheoFileAnh.Checked)
                {
                    DialogResult dr = openFileDialog.ShowDialog();
                    if (dr == System.Windows.Forms.DialogResult.OK)
                    {
                        // Create a PictureBox.

                        string file = openFileDialog.FileName;

                        picAnhKM.Image = null;
                        picFileAnh.Image = null;

                        if (File.Exists(file))
                        {

                            Bitmap bmp = ImageHelper.LoadNoLock(file);
                            ImageHelper.SetImage(picFileAnh, new Bitmap(bmp));
                               
                       
                            string fileAnh = "";
              
                            DateTime ngayGio = DateTime.Now;
                            //// create image folder
                            //// get vehicle & owner image
                            fileAnh = ImageService.CreateImageFolder_DKXeThang() + "\\" + tienTo + ngayGio.ToString("HH_mm_ss_tttt") + "_KhuonMat.jpg";

                            bmp.Save(fileAnh, ImageFormat.Jpeg);
                            string base64String = Convert.ToBase64String(SilverSea.Untilities.ByteUntils.GetByteArray(bmp));
                            #region su dung Post
                            string diaChi = "http://" + AppState.configs.apiFaceIP + ":" + AppState.configs.apiFacePort.ToString();

                            var client = new RestSharp.RestClient(diaChi);

                            client.Timeout = 60000;
                            var request = new RestSharp.RestRequest
                            {
                                Resource = "/NhanDangKhuonMatAI0",
                                Method = RestSharp.Method.POST
                            };

                            ObjectRequestAIFace ttRequet = new ObjectRequestAIFace();
                            ttRequet.input_img_path = base64String;
                            ttRequet.output_img_path = fileAnh;
                            ttRequet.faceAI_mode = 0;
                            ttRequet.save_database = 0;
                            ttRequet.key = AppState.configs.apiFaceKey;
                            request.AddJsonBody(ttRequet);

                            var response = client.Execute(request);

                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {

                                List<Bitmap> listAnhDoiTuongCrops = new List<Bitmap>();
                                List<string> listFileVectors = new List<string>();
                                List<string> listFileAnh = new List<string>();

                                List<ObjectResponseAIFace> ob = JsonConvert.DeserializeObject<List<ObjectResponseAIFace>>(response.Content);
                                if (ob.Count > 0)
                                {
                                    for (int i = 0; i < ob.Count; i++)
                                    {

                                        string fileanhxuly = ob[i].face_img_path;
                                        //tai file anh + dacdiem
                                        var taiAnhVaLuu_ = ImageService.DownloadFileAsync(fileanhxuly, Configuration.IPMayChu);
                                        var taiAnhVaLuu_km = ImageService.DownloadFileAsync(fileanhxuly + "KM.jpg", Configuration.IPMayChu);
                                        var taiAnhVaLuu_dacdiem = ImageService.DownloadFileAsync(fileanhxuly + "DacDiemAI", Configuration.IPMayChu);
                                        await taiAnhVaLuu_;
                                        await taiAnhVaLuu_km;
                                        await taiAnhVaLuu_dacdiem;

                                        {
                                            Bitmap bmpCrop1 = ImageHelper.LoadNoLock(fileanhxuly + "KM.jpg");
                                            listFileVectors.Add(fileanhxuly + "DacDiemAI");
                                            listFileAnh.Add(fileanhxuly);
                                            listAnhDoiTuongCrops.Add(bmpCrop1);
                                        }
                                    }


                                    if (listAnhDoiTuongCrops.Count > 1)
                                    {
                                        frmChonAnhKhuonMat frm = new frmChonAnhKhuonMat();
                                        frm.ListAnhKM = listAnhDoiTuongCrops;
                                        if (frm.ShowDialog() == DialogResult.OK)
                                        {
                                            picAnhKM.Image = listAnhDoiTuongCrops[frm.IndexAnhKM];
                                            dacDiemKM = File.ReadAllBytes(listFileVectors[frm.IndexAnhKM]);
                                            currentFileAnhDangKy = listFileAnh[frm.IndexAnhKM];
                                        }
                                    }
                                    else if (listAnhDoiTuongCrops.Count > 0)
                                    {
                                        picAnhKM.Image = listAnhDoiTuongCrops[0];
                                        dacDiemKM = File.ReadAllBytes(listFileVectors[0]);
                                        currentFileAnhDangKy = listFileAnh[0];

                                    }
                                    else
                                    {
                                        frmMessage frm = new frmMessage();
                                        frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photos are not eligible for registration";
                                        frm.ShowDialog();
                                    }

                                }
                                else
                                {
                                    frmMessage frm = new frmMessage();
                                    frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Photos are not eligible for registration";
                                    frm.ShowDialog();
                                }

                            }
                            else
                            {
                                frmMessage frm = new frmMessage();
                                frm.Message = StaticPool.language != "en-US" ? "Lỗi service nhận dạng khuôn mặt" : "AI Face service error";
                                frm.ShowDialog();
                            }
                            #endregion
                        }

                    }                
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnMoFile_Click", ex);
            }
        }

        // Ham goi HTTP Get len server
        public string sendGet(string uri)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
                request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi sendGet", ex);
                return "";
            }
        }

        // Ham chuyen Image thanh Base 64
        public string ConvertImageToBase64String()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Image image = picFileAnh.Image;
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        byte[] dacDiemKM = null;
        string currentFileAnhDangKy = "";
        private void picAnhKM_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                frmQuestion frm = new frmQuestion();
                frm.Message = StaticPool.language != "en-US" ? "Bạn muốn đổi ảnh Khuôn Mặt?" : "Do you want to change your Face image?";
                if (frm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (picFileAnh.Image != null)
                    {
                        Bitmap currentImage = (Bitmap)picFileAnh.Image;
                        currentImage = ImageService.resizeImage(currentImage, 1000, 660);
                        if (currentImage != null)
                        {
                            frmReplatePlateImage form = new frmReplatePlateImage();
                            form.VehicleImage = currentImage;
                            // show the dialog
                            if (form.ShowDialog() == DialogResult.OK && form.ImageOut != null)
                            {
                                picAnhKM.Image = new Bitmap(form.ImageOut);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong picAnhKM_DoubleClick", ex);
            }
        }

    }
}
