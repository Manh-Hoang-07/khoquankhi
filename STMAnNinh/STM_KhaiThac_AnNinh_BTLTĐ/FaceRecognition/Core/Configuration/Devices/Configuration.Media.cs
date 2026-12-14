
using Newtonsoft.Json;
using Pg;
using System.ServiceProcess;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;
using SilverSea.IODevice;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SilverSea.AccessControl;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using Serilog;
using Nest;
using System.Collections;
using Renci.SshNet;
using System.Security.Policy;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Mqtt;
using RestSharp;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Services;

namespace STM_KhaiThac_AnNinh.Core
{
    /// <summary>Ảnh, video, thư mục lưu ảnh, ổ đĩa.</summary>
    public partial class Configuration
    {
        #region create image folder & save image
        #region save image
        public bool SaveImage(Bitmap bmp, string path)
        {
            try
            {
                if (bmp != null)
                {
                    // JPEG chất lượng cao nhất: ảnh này dùng để phóng to xem chi tiết, mức nén mặc định (75) làm ảnh bị vỡ khối khi zoom
                    var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    using (var ep = new EncoderParameters(1))
                    {
                        ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 100L);
                        bmp.Save(path, jpeg, ep);
                    }

                    //// thay vì việc lưu ảnh trực tiếp và ổ đĩa mạng
                    //// thì lưu tạm vào ổ local sau đó copy vào ổ đĩa mạng


                    return true;
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong SaveImage", ex);
            }
            return false;
        }
        #endregion

        #region tạo thư mục lưu trữ ảnh theo các làn
        public string CreateImageFolder()
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder", ex);
            }

            return "";
        }
        public string GetFolder(string tenFolder)
        {
            try
            {
                string imageFolder_save = imageFolder + @"\" + tenFolder;

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong GetFolder", ex);
            }

            return "";
        }
        public string CreateImageFolderC(string tenFolder)
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\" + DateTime.Now.ToString("yyyy") + "_Thang_" + DateTime.Now.ToString("MM") + @"\" + DateTime.Now.ToString("dd_MM_yyyy");

                    if (CreateDirectory(imageFolder_save))
                    {
                        CreateDirectory(imageFolder_save + "\\" + tenFolder);
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolderC", ex);
            }

            return "";
        }

        public string CreateImageFolder_DKXeThang()
        {
            try
            {
                string imageFolder_save = imageFolder;

                if (Directory.Exists(imageFolder_save))
                {
                    DateTime now = DateTime.Now;
                    // create source directory
                    imageFolder_save += @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");
                    if (CreateDirectory(imageFolder_save))
                    {
                        return imageFolder_save;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateImageFolder_DKXeThang", ex);
            }

            return "";
        }
        public string GetImageFolder_DKXeThang()
        {
            try
            {
                DateTime now = DateTime.Now;
                string imageFolder_save = imageFolder + @"\AnhDangKy\" + now.ToString("yyyy") + "_Thang_" + now.ToString("MM") + @"\" + now.ToString("dd_MM_yyyy");

                return imageFolder_save;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong GetImageFolder_DKXeThang", ex);
            }

            return "";
        }
        #endregion

        #region create directory
        public bool CreateDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while create data directory: " + ex.Message);
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CreateDirectory", ex);
            }
            return false;
        }
        #endregion
        #endregion


        public Bitmap CropImage(Bitmap img, Rectangle cropArea)
        {
            try
            {
                Bitmap bmpCrop = null;
                if (img != null && cropArea != Rectangle.Empty)
                {
                    using (Bitmap imgNew = new Bitmap(img))
                    {
                        if (cropArea.Width <= img.Width && cropArea.Height <= img.Height)
                        {
                            bmpCrop = new Bitmap(cropArea.Width, cropArea.Height);
                            using (Graphics gph = Graphics.FromImage(bmpCrop))
                            {
                                gph.DrawImage(imgNew, new Rectangle(0, 0, bmpCrop.Width, bmpCrop.Height), cropArea, GraphicsUnit.Pixel);
                                gph.Dispose();
                            }
                        }
                        imgNew.Dispose();
                    }
                }
                return bmpCrop;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong CropImage", ex);
                return img;
            }
        }
        public string layLinkAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 13)
                {
                    string path2 = path.Substring(13);


                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong layLinkAnh", ex);
                return path;
            }

        }

        public string ConvertPathImageToNetworkLink(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (path != "" && path.Length > 15)
                {
                    string path2 = path.Substring(13);

                    path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                    return path2;
                }
                else
                    return path;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong ConvertPathImageToNetworkLink", ex);
                return path;
            }

        }
        public bool DoesImageExistRemotely(string uriToImage)
        {
            return true;



        }

        public void LoadAnhTuanTu(string imgURL, PictureBox pic)
        {
            try
            {

                bool useLoaddAsync = false;
                if (imgURL.Length > 10)
                {
                    if (isMayNoiBoCATP && imgURL.Contains(ipMayThuDuc))
                    {
                        string path = @"D:\DuLieuAnh\" + imgURL.Substring(11 + ipMayThuDuc.Length);
                        string ipMayXuLy = ipMayThuDuc;
                        string path2 = path;
                        if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                        {
                            path2 = path.Substring(13);



                            path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                        }

                        string diaChi = "http://" + AppState.configs.ipMayCATP + ":5500";


                        var client = new RestSharp.RestClient(diaChi);

                        client.Timeout = 6000;
                        var request = new RestSharp.RestRequest
                        {
                            Resource = "/api/taiAnhMayThuDuc",
                            Method = RestSharp.Method.POST
                        };


                        TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                        ttRequet.fileAnhLocal = path;
                        ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                        ttRequet.linkAnhHttp = path2;

                        request.AddJsonBody(ttRequet);

                        var response = client.Execute(request);
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            if (response.Content == "ok")
                            {
                                pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                            }
                        }
                        else
                        {
                            pic.Image = null;
                        }
                    }
                    else
                    {
                        if (!useLoaddAsync)
                        {
                            pic.Load(imgURL);
                        }
                        else
                        {
                            pic.WaitOnLoad = false;
                            pic.LoadAsync(imgURL);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnhTuanTu", ex);
            }
        }

        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object> picDaGanLog = new System.Runtime.CompilerServices.ConditionalWeakTable<PictureBox, object>();

        /// <summary>Tải ảnh nền (không chặn giao diện) và ghi log nếu tải lỗi.</summary>
        static void LoadAnhNen(PictureBox pic, string url)
        {
            object daGan;
            if (!picDaGanLog.TryGetValue(pic, out daGan))
            {
                picDaGanLog.Add(pic, new object());   // chỉ gắn handler một lần cho mỗi PictureBox
                pic.LoadCompleted += (s, e) =>
                {
                    if (e.Error != null)
                        AppLog.Add(LogType.Error, LogModule.Camera, "Tải ảnh lỗi", e.Error, new { url = (s as PictureBox)?.ImageLocation });
                };
            }
            pic.WaitOnLoad = false;
            pic.LoadAsync(url);
        }

        public void LoadAnh(string imgURL, PictureBox pic)
        {
            try
            {
                // tải nền, không chặn giao diện
                if (imgURL.Length > 10)
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnh", ex);
            }
        }
        public void LoadAnh(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                if (ipMayXuLy == IPMayChu)
                {
                    string path = imgURL;
                    string path2 = path;
                    if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                    {
                        path2 = path.Substring(13);



                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                    else
                    {
                        pic.WaitOnLoad = false;
                        LoadAnhNen(pic, path2);
                    }
                }
                else
                {
                    pic.WaitOnLoad = false;
                    LoadAnhNen(pic, imgURL);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnh", ex);
            }
        }
        public async Task hienAnhMangLan(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {

                        string path1 = path.Substring(13);
                        string path2 = path.Substring(15);

                        if (char.IsDigit(path1[0]) || path.Contains("BienSoVideo"))
                            path2 = path1;


                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;

                        AppLog.Add(LogType.Info, LogModule.Camera, "Lỗi trong hienAnhMangLan", data: new { path2 = path2 });
                        pic.Load(path2);                  
                    }
                    else
                        UiHelper.SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi hienAnh", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }

        public void LoadAnhByWebClient(string imgURL, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                WebClient client = new WebClient();
                Stream stream = client.OpenRead(imgURL);
                Image img = Image.FromStream(stream);

                UiHelper.SetImagePictureBox(pic, img);

                stream.Flush();
                stream.Close();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LoadAnhByWebClient", ex);
            }
        }

        public Bitmap taiAnh(string path, string ipMayXuLy = "127.0.0.1")
        {
            try
            {
                Bitmap bmp = null;
                if (path != "")
                {
                    bmp = ImageHelper.LoadNoLock(path);

                    ////path = "D:\DuLieuAnhKM\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";
                    ////path = "D:\DuLieuAnh\2022_Thang_07\13_07_2022\Cam5\214441_889_Cam5BBAI.jpg0.jpg";



                    ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");
                    ////pic.LoadAsync(path2);
                    ////MessageBox.Show(path2);
                    ////pic.Load(path2);
                    ////MessageBox.Show(path2);

                    ////UiHelper.SetImagePictureBox(pic, bmp);

                    bmp = DownloadImage(path, "", "");
                }
                return bmp;
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong taiAnh", ex);
                return null;
            }
        }
        public void DownloadVideo(string url, string path, string ipMayXuLy)
        {
            try
            {
                File.Copy(url, path);


                ////string path2 = path.Replace("\\DuLieuAnh\\", ":85/");


            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadVideo", ex);
            }
        }
        public async Task DownloadFileAsync(string path, string ipMayXuLy)
        {
            Action myaction = () => {
                try
                {
                    if (!File.Exists(path))
                    {
                        //D:\DuLieuAnh\2023_Thang_03\13_03_2023\Cam4\044053_000_Cam4_50_1BBAIBS1.jpg
                        string url = path;
                        string path2 = url.Substring(13);


                        path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;

                        WebRequest req = WebRequest.Create(path2);
                        req.Credentials = new System.Net.NetworkCredential("", "");
                        WebResponse response = req.GetResponse();
                        Stream stream = response.GetResponseStream();

                        using (FileStream outputFileStream = new FileStream(path, FileMode.Create))
                        {
                            stream.CopyTo(outputFileStream);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadFileAsync", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;
        }
        public void layDacDiem(string path, ref byte[] dacDiemKM)
        {
            try
            {
                dacDiemKM = null;
                if (path != "" && File.Exists(path))
                {
                    dacDiemKM = File.ReadAllBytes(path);
                    ////MessageBox.Show(vehicleImagePath);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong layDacDiem", ex);
            }
        }

        public Bitmap resizeImage(Bitmap img, int width, int height)
        {
            try
            {
                Bitmap b = new Bitmap(width, height);
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.DrawImage(img, 0, 0, width, height);
                    g.Dispose();
                }
                return b;
            }
            catch
            {
                return null;
            }
        }

        public void LayThongTinKhaiBao()
        {
            try
            {
                LoadAppSettingFile();
                LoadOptions();
                AccessManager.LoadUsers();
                EmployeeService.LoadNhanviens();
                LoadCompanyInfo();
                DoorScheduleService.LoadLichMoCuas();
                MonitorPointService.LoadDiemGS();
                LoadTuKyThuat();
                LoadMayTinhGiamSat();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong LayThongTinKhaiBao", ex);
            }
        }

        public Bitmap DownloadImage(string url, string dangNhap, string matKhau)
        {
            try
            {
                WebRequest req = WebRequest.Create(url);
                req.Credentials = new System.Net.NetworkCredential(dangNhap, matKhau);
                WebResponse response = req.GetResponse();
                Stream stream = response.GetResponseStream();
                return new Bitmap(stream);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DownloadImage", ex);
            }
            return null;
        }

        public bool CheckDungLuongFreeOCung(string tenOCung, ref double freespace)
        {
            try
            {
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    freespace = di.TotalFreeSpace / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }
        public bool CheckDungLuongFullOCung(string tenOCung, ref double fullspace)
        {
            try
            {
                DriveInfo di = new DriveInfo(tenOCung);

                if (di.IsReady)
                {
                    fullspace = di.TotalSize / 1024.00 / 1024.00 / 1024.00; //don vi Gb
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch { return false; }
        }


        public void DisplaySummary(DataGridView dataGridView, DataTable dt, string gioBatDau, string gioKetThuc)
        {
            try
            {
                dataGridView.SafeInvoke(d => d.DataSource = null);

                if (dt != null)
                {
                    int n = dt.Rows.Count;
                    if (n > 0)
                    {
                        DataColumn column_Stt = new DataColumn();
                        column_Stt.ColumnName = "SrNo";
                        column_Stt.AutoIncrement = true;
                        column_Stt.AutoIncrementSeed = 1;
                        column_Stt.AutoIncrementStep = 1;
                        dt.Columns.Add(column_Stt);

                        DataColumn column_Date = new DataColumn();
                        column_Date.ColumnName = "Ngay1";
                        dt.Columns.Add(column_Date);

                        DataColumn column_GioDen = new DataColumn();
                        column_GioDen.ColumnName = "GioDen1";
                        dt.Columns.Add(column_GioDen);

                        DataColumn column_GioVe = new DataColumn();
                        column_GioVe.ColumnName = "GioVe1";
                        dt.Columns.Add(column_GioVe);

                        DataColumn column_TongThoiGian = new DataColumn();
                        column_TongThoiGian.ColumnName = "TongThoiGian";
                        dt.Columns.Add(column_TongThoiGian);

                        DataColumn column_DiMuon = new DataColumn();
                        column_DiMuon.ColumnName = "DiMuon";
                        dt.Columns.Add(column_DiMuon);

                        DataColumn column_VeSom = new DataColumn();
                        column_VeSom.ColumnName = "VeSom";
                        dt.Columns.Add(column_VeSom);

                        for (int i = 0; i < n; i++)
                        {
                            dt.Rows[i]["SrNo"] = i + 1;

                            DateTime ngay = Convert.ToDateTime(dt.Rows[i]["Ngay"].ToString());
                            dt.Rows[i]["Ngay1"] = ngay.ToString("dd/MM/yyyy");

                            DateTime startTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioBatDau + ":01");
                            DateTime endTime = Convert.ToDateTime(ngay.ToString("yyyy/MM/dd") + " " + gioKetThuc + ":01");

                            DateTime gioDen = Convert.ToDateTime(dt.Rows[i]["GioDen"].ToString());
                            dt.Rows[i]["GioDen1"] = gioDen.ToString("HH:mm:ss");
                            if (gioDen > startTime)
                                dt.Rows[i]["DiMuon"] = gioDen.Subtract(startTime).ToString(@"hh\:mm\:ss");// String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["DiMuon"] = "";

                            DateTime gioVe = Convert.ToDateTime(dt.Rows[i]["GioVe"].ToString());
                            dt.Rows[i]["GioVe1"] = gioVe.ToString("HH:mm:ss");
                            if (gioVe < endTime)
                                dt.Rows[i]["VeSom"] = endTime.Subtract(gioVe).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                            else
                                dt.Rows[i]["VeSom"] = "";

                            dt.Rows[i]["TongThoiGian"] = gioVe.Subtract(gioDen).ToString(@"hh\:mm\:ss"); //String.Format("{0}:{1}", t.Hours, t.Minutes);
                        }

                        dataGridView.SafeInvoke(d => d.AutoGenerateColumns = false);
                        dataGridView.SafeInvoke(d => d.DataSource = dt);
                        dataGridView.SafeInvoke(d => d.Columns[0].DataPropertyName = "SrNo");
                        dataGridView.SafeInvoke(d => d.Columns[1].DataPropertyName = "TenNhanVien");
                        dataGridView.SafeInvoke(d => d.Columns[2].DataPropertyName = "PhongBan");
                        dataGridView.SafeInvoke(d => d.Columns[3].DataPropertyName = "Ngay1");
                        dataGridView.SafeInvoke(d => d.Columns[4].DataPropertyName = "GioDen1");
                        dataGridView.SafeInvoke(d => d.Columns[5].DataPropertyName = "Giove1");
                        dataGridView.SafeInvoke(d => d.Columns[6].DataPropertyName = "TongThoiGian");
                        dataGridView.SafeInvoke(d => d.Columns[7].DataPropertyName = "DiMuon");
                        dataGridView.SafeInvoke(d => d.Columns[8].DataPropertyName = "VeSom");
                    }

                    dt.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi trong DisplaySummary", ex);
            }
        }

        public void cropAnhRestService(Bitmap bmp, List<KetQuaChonAnh> listKQChonAnh, ref List<Bitmap> listBimaps)
        {
            try
            {
                for (int i = 0; i < listKQChonAnh.Count; i++)
                {
                    int recX = listKQChonAnh[i].recKM.X;
                    int recY = listKQChonAnh[i].recKM.Y;
                    int recWidth = listKQChonAnh[i].recKM.Width;
                    int recHeight = listKQChonAnh[i].recKM.Height;

                    #region mở rộng vùng cắt gương mặt
                    int newRecX = recX - recWidth / 2;
                    int newRecY = recY - recHeight / 2;
                    int newRecWidth = 2 * recWidth;
                    int newRecHeight = 2 * recHeight;
                    if (newRecX < 0)
                        newRecX = 0;
                    if (newRecY < 0)
                        newRecY = 0;
                    if (newRecX + newRecWidth > bmp.Width)
                        newRecWidth = bmp.Width - newRecX;
                    if (newRecY + newRecHeight > bmp.Height)
                        newRecHeight = bmp.Height - newRecY;
                    #endregion

                    Bitmap bmpNew = AppState.configs.CropImage(bmp, new Rectangle(newRecX, newRecY, newRecWidth, newRecHeight));
                    if (bmpNew != null)
                        listBimaps.Add(bmpNew);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public int MatchingThresholdFromString(string value)
        {
            double p = Math.Log10(Math.Max(double.Epsilon, Math.Min(1, double.Parse(value.Replace(CultureInfo.CurrentCulture.NumberFormat.PercentSymbol, "")) / 100)));
            return Math.Max(0, (int)Math.Round(-12 * p));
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
                AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi sendGet", ex);
                return "";
            }
        }

        public Image RotateImage(Image img, float rotationAngle)
        {
            //create an empty Bitmap image
            Bitmap bmp = new Bitmap(img.Width, img.Height);

            //turn the Bitmap into a Graphics object
            Graphics gfx = Graphics.FromImage(bmp);

            //now we set the rotation point to the center of our image
            gfx.TranslateTransform((float)bmp.Width / 2, (float)bmp.Height / 2);

            //now rotate the image
            gfx.RotateTransform(rotationAngle);

            gfx.TranslateTransform(-(float)bmp.Width / 2, -(float)bmp.Height / 2);

            //set the InterpolationMode to HighQualityBicubic so to ensure a high
            //quality image once it is transformed to the specified size
            gfx.InterpolationMode = InterpolationMode.HighQualityBicubic;

            //now draw our new image onto the graphics object
            gfx.DrawImage(img, new Point(0, 0));

            //dispose of our Graphics object
            gfx.Dispose();

            return bmp;
        }



        ////public string ipMayCATP = "192.168.0.19";
        public string ipMayCATP = "127.0.0.1";
        public string ipMayThuDuc = "127.0.0.1";
        public async Task hienAnh(string path, PictureBox pic, string ipMayXuLy = "127.0.0.1")
        {
            Action myaction = () => {
                try
                {
                    if (path != "" && path.Length > 15)
                    {
                        if (isMayNoiBoCATP && ipMayXuLy != ipMayThuDuc)
                        {
                            string path2 = path;
                            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                            {
                                path2 = path.Substring(13);



                                path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                            }

                            string diaChi = "http://" + AppState.configs.ipMayCATP + ":5500";
                            var client = new RestSharp.RestClient(diaChi);
                         
                            client.Timeout = 6000;
                            var request = new RestSharp.RestRequest
                            {
                                Resource = "/api/taiAnhMayThuDuc",
                                Method = RestSharp.Method.POST
                            };

                            TaiAnhMayThuDucObject ttRequet = new TaiAnhMayThuDucObject();
                            ttRequet.fileAnhLocal = path;
                            ttRequet.tenThuMucAnh = System.IO.Path.GetDirectoryName(path);
                            ttRequet.linkAnhHttp = path2;
                            request.AddJsonBody(ttRequet);

                            var response = client.Execute(request);
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {                           
                                if (response.Content == "ok")
                                {
                                    pic.Load(path2.Replace(ipMayThuDuc, ipMayCATP));
                                }
                            }
                            else
                            {                       
                                pic.Image = null;
                            }
                        }
                        else
                        {                
                            string path2 = path;
                            if (ipMayXuLy != "" && ipMayXuLy != "127.0.0.1")
                            {
                                path2 = path.Substring(13);



                                path2 = "http://" + ipMayXuLy + ":" + Configuration.imageServerPort + "/" + path2;
                                AppLog.Add(LogType.Info, LogModule.Camera, "Lỗi trong hienAnh", data: new { path2 = path2 });
                                pic.Load(path2);
                            }
                            else
                                pic.Load(path2);


                        }
                    }
                    else
                        UiHelper.SetImagePictureBox(pic, null);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Camera, "Lỗi hienAnh", ex);
                }
            };
            Task task = new Task(myaction);
            task.Start();

            await task;

        }
    }
}
