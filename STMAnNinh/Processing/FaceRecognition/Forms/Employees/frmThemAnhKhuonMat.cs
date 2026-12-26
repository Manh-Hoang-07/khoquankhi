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
using STM_AnNinh.Core;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Models.Settings;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;
using STM_AnNinh.Integration.Api;

namespace STM_AnNinh.Forms.Employees
{
    public partial class frmThemAnhKhuonMat : Form
    {
        public frmThemAnhKhuonMat()
        {
            InitializeComponent();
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
                if (!radChonTheoFileAnh.Checked || openFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                    return;
                string file = openFileDialog.FileName;
                picAnhKM.Image = null;
                picFileAnh.Image = null;
                if (!File.Exists(file))
                    return;

                using (Image img = Image.FromFile(file))
                    picFileAnh.Image = new Bitmap(img);

                btnMoFile.Enabled = false;
                List<ExtractedFace> faces = await Task.Run(() => FaceExtractionClient.Extract(file, tienTo));
                if (IsDisposed)
                    return;

                if (faces.Count == 0)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Ảnh không đủ điều kiện để đăng ký" : "Image are not eligible for registration";
                    frm.ShowDialog();
                    return;
                }
                int index = 0;
                if (faces.Count > 1)
                {
                    frmChonAnhKhuonMat frm = new frmChonAnhKhuonMat();
                    frm.ListAnhKM = faces.Select(f => (Bitmap)Image.FromFile(f.CropFile)).ToList();
                    if (frm.ShowDialog() != DialogResult.OK)
                        return;
                    index = frm.IndexAnhKM;
                }

                picAnhKM.Image = Image.FromFile(faces[index].CropFile);
                dacDiemKM = File.ReadAllBytes(faces[index].FeatureFile);
                currentFileAnhDangKy = faces[index].File;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnMoFile_Click", ex);
                MessageBox.Show((StaticPool.language != "en-US" ? "Lỗi service nhận dạng khuôn mặt:\n" : "Face recognition service error:\n") + UserError.Text(ex));
            }
            finally
            {
                if (!IsDisposed)
                    btnMoFile.Enabled = true;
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

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
