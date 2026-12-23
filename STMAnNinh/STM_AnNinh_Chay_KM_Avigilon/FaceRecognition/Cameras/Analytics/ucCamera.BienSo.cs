using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using AForge.Vision.Motion;
using CefSharp.DevTools.SystemInfo;
using ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using Newtonsoft.Json;
using RestSharp;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;
using STM_AnNinh.Core;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Task nhan dang bien so

        ConcurrentQueue<ObjectBS_ElasticSearch> hangDoiLuuES = new ConcurrentQueue<ObjectBS_ElasticSearch>();
        ConcurrentDictionary<string, DateTime> DanhSachBienSoOkGanNhat = new ConcurrentDictionary<string, DateTime>();
        private int numOfANPRTask = 0;
        // ảnh đang chờ AI biển số: worker chưa được dọn. Chỉ ảnh đọc ra biển số mới vào listFileCoDuLieu_BSs
        private readonly ConcurrentDictionary<string, string> platePendingFrames = new ConcurrentDictionary<string, string>();

        private async Task NhanDangBienSo(AnhChupNhanDang anhChupYeuCauNDBS, Rectangle recGioiHan, bool canDeleteFrame)
        {
            try
            {
                // đánh dấu ngay từ đầu để worker dọn file (xóa ảnh sau 10s) không xóa mất ảnh khi AI phản hồi chậm
                platePendingFrames.TryAdd(anhChupYeuCauNDBS.pathAnhChup, anhChupYeuCauNDBS.pathAnhChup);

                Action myaction = () =>
                {
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    AppLog.Add(LogType.Debug, LogModule.AI, "start NDBS", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                    Interlocked.Increment(ref numOfANPRTask);

                    if (!File.Exists(anhChupYeuCauNDBS.pathAnhChup))
                    {
                        AppLog.Add(LogType.Debug, LogModule.AI, "NDBS bỏ qua, ảnh đã bị xóa", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, pathAnhChup = anhChupYeuCauNDBS.pathAnhChup });
                        return;
                    }

                    #region send request to ANPR server
                    string diaChiAPI = "http://" + AppState.configs.apiBienSoIP + ":" + AppState.configs.apiBienSoPort.ToString();
                    if (hieuUngAIs.isChayAiBS2)
                        diaChiAPI = "http://" + AppState.configs.apiBienSoIP + ":" + (AppState.configs.apiBienSoPort + 1).ToString();

                    var client = new RestSharp.RestClient(diaChiAPI);
                    client.Timeout = 60000;

                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + apiIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };

                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();

                    ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiBienSoIP, anhChupYeuCauNDBS.pathAnhChup);
                    ttRequet.rec_gh_x = recGioiHan.X;
                    ttRequet.rec_gh_y = recGioiHan.Y;
                    ttRequet.rec_gh_w = recGioiHan.Width;
                    ttRequet.rec_gh_h = recGioiHan.Height;
                    ttRequet.plate_w_min = currentCamera.MinPlateWidth;
                    ttRequet.plate_w_max = currentCamera.MaxPlateWidth;
                    ttRequet.plate_h_min = currentCamera.MinPlateHeight;
                    ttRequet.plate_h_max = currentCamera.MaxPlateHeight;
                    ttRequet.modexuly = 0;//AI_BienSo_Chien 0 - bienso + phanloai, 1 - Bien so only, 2 - OCR only, 3 - bienso + phanloai + mauxe, 4 - mauxe only (mau xe co dau xe, duoi xe)
                    ttRequet.key = AppState.configs.apiBienSoKey;

                    request.AddJsonBody(ttRequet);

                    // Gửi Request tới server nhận dạng Biển số
                    var response = client.Execute(request);
                    #endregion

                    stopwatch.Stop();

                    #region Xử lý Response & đẩy kết quả vào hàng đợi để xử lý lưu vào CSDL thông qua BackGroundWoker
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (response.Content != "" && response.Content.Length > 3)
                        {
                            #region Loại bỏ danh sách biển số gần nhất cách hiện tại 60 giây
                            if (DanhSachBienSoOkGanNhat.Count > 0)
                            {
                                List<string> listKeyBSLoaiBos = new List<string>();

                                // Các biển số cách thời điểm hiện tại trên 60s sẽ được đưa vào loại bỏ

                                foreach (KeyValuePair<string, DateTime> bsOKGanNhat in DanhSachBienSoOkGanNhat)
                                {
                                    if (bsOKGanNhat.Value.AddSeconds(AppState.configs.tgGomNhom) <= DateTime.Now)
                                    {
                                        listKeyBSLoaiBos.Add(bsOKGanNhat.Key);
                                    }
                                }
                                // Duyệt trong danh sách các biển số gần đây, biển số nào thuộc danh sách loại bỏ sẽ được remove khỏi "DanhSachBienSoOkGanNhat"
                                if (listKeyBSLoaiBos.Count > 0)
                                {
                                    for (int k = 0; k < listKeyBSLoaiBos.Count; k++)
                                    {
                                        DanhSachBienSoOkGanNhat.TryRemove(listKeyBSLoaiBos[k], out DateTime outDateTimeRemove);
                                    }
                                }
                            }
                            #endregion

                            // List đối tượng trong kết quả trả về từ server AI Biển Số
                            TraLoiFull_AI_BS traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(response.Content);
                            List<BienSoAI> listBSTraloi = traLoiFull_AI.listBienSos;

                            if (listBSTraloi != null && listBSTraloi.Count > 0)
                            {
                                List<RecAI> XeMayRecs = new List<RecAI>();
                                List<RecAI> XeConRecs = new List<RecAI>();
                                List<RecAI> XeTaiRecs = new List<RecAI>();
                                List<RecAI> XeKhachRecs = new List<RecAI>();
                                for (int i = 0; i < traLoiFull_AI.listLoaiXes.Count; i++)
                                {
                                    LoaiXeAI loaiXeAI = traLoiFull_AI.listLoaiXes[i];
                                    RecAI recAI = new RecAI();
                                    recAI.rec_x = loaiXeAI.rec_x;
                                    recAI.rec_y = loaiXeAI.rec_y;
                                    recAI.rec_w = loaiXeAI.rec_w;
                                    recAI.rec_h = loaiXeAI.rec_h;

                                    if (loaiXeAI.loaixe == "motor")
                                    {
                                        XeMayRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "car")
                                    {
                                        XeConRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "truck")
                                    {
                                        XeTaiRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "bus")
                                    {
                                        XeKhachRecs.Add(recAI);
                                    }
                                }
                                for (int i = 0; i < traLoiFull_AI.listLoaiXeNgoaiVungs.Count; i++)
                                {
                                    LoaiXeAI loaiXeAI = traLoiFull_AI.listLoaiXeNgoaiVungs[i];
                                    RecAI recAI = new RecAI();
                                    recAI.rec_x = loaiXeAI.rec_x;
                                    recAI.rec_y = loaiXeAI.rec_y;
                                    recAI.rec_w = loaiXeAI.rec_w;
                                    recAI.rec_h = loaiXeAI.rec_h;

                                    if (loaiXeAI.loaixe == "motor")
                                    {
                                        XeMayRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "car")
                                    {
                                        XeConRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "truck")
                                    {
                                        XeTaiRecs.Add(recAI);
                                    }
                                    else if (loaiXeAI.loaixe == "bus")
                                    {
                                        XeKhachRecs.Add(recAI);
                                    }
                                }

                                listFileCoDuLieu_BSs.TryAdd(anhChupYeuCauNDBS.pathAnhChup, anhChupYeuCauNDBS.pathAnhChup);

                                string pathAnhGoc = anhChupYeuCauNDBS.pathAnhChup;
                                string pathAnhTC2 = anhChupYeuCauNDBS.pathAnhChupTC;
                                string pathAnhVeHinh = pathAnhGoc + string.Format(".VeHinhBS.jpg");
                                if (!File.Exists(pathAnhGoc))
                                {
                                    AppLog.Add(LogType.Debug, LogModule.AI, "NDBS bỏ qua, ảnh gốc đã bị xóa trước khi xử lý kết quả", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, pathAnhGoc = pathAnhGoc });
                                    return;
                                }
                                Bitmap bmpAnhGoc = ImageService.NapAnhBanSao(pathAnhGoc);
                                int max_width = bmpAnhGoc.Width;
                                int max_height = bmpAnhGoc.Height;

                                if (!File.Exists(pathAnhVeHinh))
                                {
                                    LuuAnhTCVeHinhBS(bmpAnhGoc, pathAnhVeHinh, listBSTraloi);
                                }

                                #region Duyệt từng biển số trong kết quả server AI Biển số trả về
                                for (int i = 0; i < listBSTraloi.Count; i++)
                                {
                                    #region thông tin đọc được từ [listBienSos] trong response AI
                                    string bienSo = listBSTraloi[i].bienso;   //= "";
                                    int loaiXe = listBSTraloi[i].loaixe;      //(-1)- xe may dien, 0-xe gan may, 1-xe moto, 2-xe oto
                                    int maubien_int = listBSTraloi[i].maubien;//0-biển trắng 1-biển xanh 2-biển đỏ 3-biển vàng
                                    double gocnghieng = listBSTraloi[i].gocnghieng;// = 0;

                                    int rec_x = listBSTraloi[i].rec_x;
                                    int rec_y = listBSTraloi[i].rec_y;
                                    int rec_w = listBSTraloi[i].rec_w;
                                    int rec_h = listBSTraloi[i].rec_h;
                                    Rectangle rectBienSo = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                                    float confidence = listBSTraloi[i].confident; // confident biển số 
                                    int idNhanVien = listBSTraloi[i].idNhanVien; // = -1;
                                    string tenNhanVien = listBSTraloi[i].tenNhanvien; // = "";

                                    #endregion

                                    long tgNhanDang = stopwatch.ElapsedMilliseconds;

                                    if (bienSo != "" && bienSo.Length >= 3)
                                    {
                                        string pathAnhCropBienSo = pathAnhGoc + string.Format("{0}.jpgBS.jpg", (i + 1).ToString());
                                        string pathAnhCropPhuongTien = pathAnhGoc + string.Format("{0}.jpgPT.jpg", (i + 1).ToString());

                                        #region Sử dụng C# để lưu ảnh cropt Biển số & Phương tiện

                                        LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropBienSo, rectBienSo);
                                        //tìm loại xe trùng khớp
                                        Rectangle recLoaiXeTrungKhop = Rectangle.Empty;
                                        string VehicleTypeByAI = "";
                                        TimLoaiXeTrungKhop(rectBienSo, XeMayRecs, XeConRecs, XeTaiRecs, XeKhachRecs, ref recLoaiXeTrungKhop, ref VehicleTypeByAI);
                                        if (recLoaiXeTrungKhop == Rectangle.Empty)
                                        {
                                            int rec_x_ = rectBienSo.X;
                                            int rec_y_ = rectBienSo.Y;
                                            int rec_w_ = rectBienSo.Width;
                                            int rec_h_ = rectBienSo.Height;
                                            rec_x_ = Convert.ToInt32(rec_x_ - rec_w_ * 0.5);
                                            rec_y_ = Convert.ToInt32(rec_y_ - 1.3 * rec_h_);
                                            rec_w_ = 2 * rec_w_;
                                            rec_h_ = Convert.ToInt32(2 * 1.3 * rec_h_);
                                            if (rec_x_ < 0)
                                                rec_x_ = 0;
                                            if (rec_y_ < 0)
                                                rec_y_ = 0;
                                            recLoaiXeTrungKhop = new Rectangle(rec_x_, rec_y_, rec_w_, rec_h_);
                                        }

                                        LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropPhuongTien, recLoaiXeTrungKhop);

                                        #endregion

                                        #region Sử dụng AI python để lưu ảnh cropt Biển số & Phương tiện
                                        //// Ảnh cropt biển số & phương tiện từ Base64String của AI trả về

                                        // Lưu ảnh cropt biển số & phương tiện từ Base64String của AI trả về
                                        #endregion

                                        bool isBlackOnWhite = true;

                                        ObjectBS_ElasticSearch objectLuuES = new ObjectBS_ElasticSearch();

                                        objectLuuES.fileAnhGoc = anhChupYeuCauNDBS.pathAnhChup;
                                        objectLuuES.ngayGio = anhChupYeuCauNDBS.ngayGio;
                                        objectLuuES.CamID = anhChupYeuCauNDBS.CamID;
                                        objectLuuES.recGioiHan = recGioiHan;// vùng giới hạn nhân dạng biển số được đưa vào khi request tới AI NDBS

                                        objectLuuES.plateNumber = bienSo;

                                        objectLuuES.VehicleTypeByAI = VehicleTypeByAI;
                                        objectLuuES.VehicleType = loaiXe;

                                        objectLuuES.mauBien = maubien_int;

                                        objectLuuES.isBlackOnWhite = isBlackOnWhite;
                                        objectLuuES.recognizeTime = (int)tgNhanDang;
                                        objectLuuES.lyDoBoBienSo = "";

                                        objectLuuES.recBienSo = rectBienSo;
                                        objectLuuES.recPhuongTien = recLoaiXeTrungKhop;

                                        objectLuuES.pathImageBienSo = pathAnhCropBienSo;
                                        objectLuuES.pathImagePhuongTien = pathAnhCropPhuongTien;
                                        objectLuuES.pathImageToanCanh = pathAnhGoc;
                                        objectLuuES.pathImageToanCanhVeHinh = pathAnhVeHinh;
                                        objectLuuES.pathImageToanCanh2 = pathAnhTC2;

                                        objectLuuES.confidence = confidence;

                                        objectLuuES.chiTietJsonBienSoAI = traLoiFull_AI.listBienSos;
                                        objectLuuES.chiTietJsonLoaiXeAI = traLoiFull_AI.listLoaiXes;
                                        objectLuuES.traLoiFull_AI = JsonConvert.SerializeObject(traLoiFull_AI, Formatting.Indented);

                                        objectLuuES.countViPham = i + 1;

                                        // Đẩy thông tin biển số vào hàng đợi ConcurrentQueue và sử dụng backgroundworker để lưu vào CSDL
                                        hangDoiLuuES.Enqueue(objectLuuES);
                                        if (!SaveBSDatabaseWorker.IsBusy)
                                        {
                                            SaveBSDatabaseWorker.RunWorkerAsync();
                                        }
                                    }
                                }
                                #endregion
                                bmpAnhGoc.Dispose();
                            }
                            else
                            {
                                if (canDeleteFrame)
                                    XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                            }
                        }
                        else
                        {
                            if (canDeleteFrame)
                                XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                        }
                    }
                    else
                    {
                        if (canDeleteFrame)
                            XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                    }
                    #endregion

                    AppLog.Add(LogType.Debug, LogModule.AI, "end NDBS", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
                };
                Task task = new Task(myaction);
                task.Start();

                await task;

                //// Làm gì đó sau khi chạy Task ở đây

                // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi NDBS", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            finally
            {
                platePendingFrames.TryRemove(anhChupYeuCauNDBS.pathAnhChup, out _);
                Interlocked.Decrement(ref numOfANPRTask);
            }
        }

        public Image GetImage(byte[] bytearray)
        {
            try
            {
                MemoryStream mem = new MemoryStream();
                mem.Write(bytearray, 0, bytearray.Length);
                Image image = Image.FromStream(mem);
                return image;
            }
            catch// (Exception ex)
            {
                return null;
            }
        }

        private void LuuAnhCropBienSo(Bitmap bmpAnhGoc, string pathAnhCropBienSo, Rectangle rectBienSo)
        {
            try
            {
                if (rectBienSo != null && rectBienSo != Rectangle.Empty)
                {
                    Bitmap bmpBienSo = ImageService.CropImage(bmpAnhGoc, rectBienSo);
                    if (bmpBienSo != null)
                    {
                        ImageService.SaveImage(bmpBienSo, pathAnhCropBienSo);
                        // CropImage gặp lỗi thì trả lại chính ảnh gốc, ảnh đó còn dùng tiếp
                        if (bmpBienSo != bmpAnhGoc)
                            bmpBienSo.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi LuuAnhCropBienSo", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        private void TimLoaiXeTrungKhop(Rectangle recBS, List<RecAI> XeMayRecs, List<RecAI> XeConRecs, List<RecAI> XeTaiRecs, List<RecAI> XeKhachRecs, ref Rectangle recLoaiXe, ref string LoaiXeOto)
        {
            try
            {
                bool isOK = false;
                //tim voi xe may truoc           
                List<RecAI> recAIs = XeMayRecs;
                if (recAIs.Count > 0)
                {
                    for (int i = 0; i < recAIs.Count; i++)
                    {
                        Rectangle rec_phuongtien = new Rectangle(recAIs[i].rec_x, recAIs[i].rec_y, recAIs[i].rec_w, recAIs[i].rec_h);
                        if (rec_phuongtien.Contains(recBS))
                        {
                            recLoaiXe = rec_phuongtien;
                            LoaiXeOto = "motor";
                            isOK = true;
                            break;
                        }
                    }
                }
                if (isOK)
                {
                    return;
                }
                else//oto
                {
                    //check voi xe con
                    List<RecAI> recAIs_ = XeConRecs;
                    if (recAIs_.Count > 0)
                    {
                        for (int i = 0; i < recAIs_.Count; i++)
                        {
                            Rectangle rec_phuongtien = new Rectangle(recAIs_[i].rec_x, recAIs_[i].rec_y + (int)(recAIs_[i].rec_h * 0.3), recAIs_[i].rec_w, recAIs_[i].rec_h - (int)(recAIs_[i].rec_h * 0.3));
                            if (rec_phuongtien.Contains(recBS))
                            {
                                recLoaiXe = new Rectangle(recAIs_[i].rec_x, recAIs_[i].rec_y, recAIs_[i].rec_w, recAIs_[i].rec_h);
                                LoaiXeOto = "car";
                                isOK = true;
                                break;
                            }
                        }
                    }
                    if (isOK)
                    {
                        return;
                    }
                    else //check voi xe tai
                    {
                        List<RecAI> recAIs_xetai = XeTaiRecs;
                        if (recAIs_xetai.Count > 0)
                        {
                            for (int i = 0; i < recAIs_xetai.Count; i++)
                            {
                                Rectangle rec_phuongtien = new Rectangle(recAIs_xetai[i].rec_x, recAIs_xetai[i].rec_y + (int)(recAIs_xetai[i].rec_h * 0.3), recAIs_xetai[i].rec_w, recAIs_xetai[i].rec_h - (int)(recAIs_xetai[i].rec_h * 0.3));
                                if (rec_phuongtien.Contains(recBS))
                                {
                                    recLoaiXe = new Rectangle(recAIs_xetai[i].rec_x, recAIs_xetai[i].rec_y, recAIs_xetai[i].rec_w, recAIs_xetai[i].rec_h);
                                    LoaiXeOto = "truck";
                                    isOK = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (isOK)
                    {
                        return;
                    }
                    else //check voi xe khach
                    {
                        List<RecAI> recAIs_xekhach = XeKhachRecs;
                        if (recAIs_xekhach.Count > 0)
                        {
                            for (int i = 0; i < recAIs_xekhach.Count; i++)
                            {
                                Rectangle rec_phuongtien = new Rectangle(recAIs_xekhach[i].rec_x, recAIs_xekhach[i].rec_y + (int)(recAIs_xekhach[i].rec_h * 0.3), recAIs_xekhach[i].rec_w, recAIs_xekhach[i].rec_h - (int)(recAIs_xekhach[i].rec_h * 0.3));
                                if (rec_phuongtien.Contains(recBS))
                                {
                                    recLoaiXe = new Rectangle(recAIs_xekhach[i].rec_x, recAIs_xekhach[i].rec_y, recAIs_xekhach[i].rec_w, recAIs_xekhach[i].rec_h);
                                    LoaiXeOto = "bus";
                                    isOK = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi TimLoaiXeTrungKhop", ex);
            }
        }
        private void LuuAnhTCVeHinhBS(Bitmap bmpAnhGoc, string pathAnhVeHinh, List<BienSoAI> listBienSos)
        {
            try
            {
                Font arialFont = new Font("Arial", 20);
                Pen penRed = new Pen(Color.Red, 2);
                Pen penYelloư = new Pen(Color.Yellow, 2);

                List<Rectangle> listRecs = new List<Rectangle>();

                if (listBienSos.Count > 0)
                {
                    using (Bitmap _bmp = ImageService.SaoChepVung(bmpAnhGoc, new Rectangle(0, 0, bmpAnhGoc.Width, bmpAnhGoc.Height)))
                    {
                        using (Graphics g = Graphics.FromImage(_bmp))
                        {
                            for (int i = 0; i < listBienSos.Count; i++)
                            {
                                Rectangle rec = new Rectangle(listBienSos[i].rec_x, listBienSos[i].rec_y, listBienSos[i].rec_w, listBienSos[i].rec_h);
                                listRecs.Add(rec);

                                string bienSo_ = listBienSos[i].bienso;
                                if (bienSo_ != "")
                                {
                                    g.DrawString(bienSo_, arialFont, Brushes.Yellow, rec.X, rec.Y - 30);
                                }
                            }

                            if (listRecs.Count > 0)
                            {
                                Rectangle[] recs = listRecs.ToArray();
                                g.DrawRectangles(penYelloư, recs);
                            }
                            g.Dispose();
                        }

                        ImageService.SaveImage(_bmp, pathAnhVeHinh);
                        _bmp.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi VeBienSoLenAnh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
