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

namespace STM_AnNinh
{
    public partial class ucCamera
    {
        #region Task nhan dang bien so

        ConcurrentQueue<ObjectBS_ElasticSearch> hangDoiLuuES = new ConcurrentQueue<ObjectBS_ElasticSearch>();
        ConcurrentDictionary<string, DateTime> DanhSachBienSoOkGanNhat = new ConcurrentDictionary<string, DateTime>();
        private int numOfANPRTask = 0;
        //bool isHienBienSoDebug = false;

        private async Task NhanDangBienSo(AnhChupNhanDang anhChupYeuCauNDBS, Rectangle recGioiHan)
        {
            try
            {
                Action myaction = () =>
                {

                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " start NDBS, " + anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                    Interlocked.Increment(ref numOfANPRTask);

                    // Đánh dấu ảnh đang được xử lý biển số ngay từ đầu để worker dọn file (xóa ảnh sau 10s)
                    // không xóa mất ảnh khi AI phản hồi chậm.
                    listFileCoDuLieu_BSs.TryAdd(anhChupYeuCauNDBS.pathAnhChup, anhChupYeuCauNDBS.pathAnhChup);

                    if (!File.Exists(anhChupYeuCauNDBS.pathAnhChup))
                    {
                        LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " NDBS bỏ qua, ảnh đã bị xóa: " + anhChupYeuCauNDBS.pathAnhChup);
                        return;
                    }

                    #region send request to ANPR server
                    string diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + MainForm.configs.apiBienSoPort.ToString();
                    if (hieuUngAIs.isChayAiBS2)
                        diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + (MainForm.configs.apiBienSoPort + 1).ToString();

                    var client = new RestSharp.RestClient(diaChiAPI);
                    client.Timeout = 60000;

                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + apiIndex.ToString(),
                        Method = RestSharp.Method.POST
                    };
                    //request.AddHeader("Content-Type", "application/json; charset=utf-8");
                    //request.RequestFormat = DataFormat.Json;

                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();

                    //if (MainForm.configs.isSuDungAnhBitmap)
                    //{
                    //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                    //}
                    //else
                    //{
                    //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                    //}

                    ttRequet.fileanh = anhChupYeuCauNDBS.pathAnhChup;
                    ttRequet.rec_gh_x = recGioiHan.X;
                    ttRequet.rec_gh_y = recGioiHan.Y;
                    ttRequet.rec_gh_w = recGioiHan.Width;
                    ttRequet.rec_gh_h = recGioiHan.Height;
                    ttRequet.plate_w_min = currentCamera.MinPlateWidth;
                    ttRequet.plate_w_max = currentCamera.MaxPlateWidth;
                    ttRequet.plate_h_min = currentCamera.MinPlateHeight;
                    ttRequet.plate_h_max = currentCamera.MaxPlateHeight;
                    //ttRequet.modexuly = 3;      // 0 - full, 1-Detection only, 2-OCR only, 3 - full va thêm nhận dạng màu xe, 4 chỉ nhận dạng màu xe
                    //ttRequet.crop_plate = 1;    // 0 - khong tra ve cropt bien so , 1 - tra ve cropt bien so
                    //ttRequet.crop_vehicle = 1;  // 0 - khong tra ve cropt phuong tien, 1 - tra ve cropt phuong tien
                    ttRequet.modexuly = 0;//AI_BienSo_Chien 0 - bienso + phanloai, 1 - Bien so only, 2 - OCR only, 3 - bienso + phanloai + mauxe, 4 - mauxe only (mau xe co dau xe, duoi xe)
                    ttRequet.key = MainForm.configs.apiBienSoKey;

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
                            //LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", response.Content = " + response.Content);

                            #region Loại bỏ danh sách biển số gần nhất cách hiện tại 60 giây
                            if (DanhSachBienSoOkGanNhat.Count > 0)
                            {
                                List<string> listKeyBSLoaiBos = new List<string>();

                                // Các biển số cách thời điểm hiện tại trên 60s sẽ được đưa vào loại bỏ

                                //listKeyBSLoaiBos =  DanhSachBienSoOkGanNhat.Where(ds =>ds.Value.AddSeconds(60)<=DateTime.Now).Select(ds => ds.Key).ToList();

                                foreach (KeyValuePair<string, DateTime> bsOKGanNhat in DanhSachBienSoOkGanNhat)
                                {
                                    if (bsOKGanNhat.Value.AddSeconds(MainForm.configs.tgGomNhom) <= DateTime.Now)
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
                                    LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " NDBS bỏ qua, ảnh gốc đã bị xóa trước khi xử lý kết quả: " + pathAnhGoc);
                                    return;
                                }
                                Bitmap bmpAnhGoc = MainForm.configs.NapAnhBanSao(pathAnhGoc);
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

                                    //float confidence_bs_format = listBSTraloi[i].confident_bs_format;// confident biển số đúng format
                                    //string plate_image = listBSTraloi[i].plate_image;// = "";

                                    //string vehicleType_loaixe = listBSTraloi[i].vehicle_type.loaixe; //car,truck, motor, bus

                                    //int vehicleType_rec_x = listBSTraloi[i].vehicle_type.rec_x;
                                    //int vehicleType_rec_y = listBSTraloi[i].vehicle_type.rec_y;
                                    //int vehicleType_rec_w = listBSTraloi[i].vehicle_type.rec_w;
                                    //int vehicleType_rec_h = listBSTraloi[i].vehicle_type.rec_h;
                                    //Rectangle rectPhuongTien = new Rectangle(vehicleType_rec_x, vehicleType_rec_y, vehicleType_rec_w, vehicleType_rec_h);

                                    //float vehicleType_confidence = listBSTraloi[i].vehicle_type.confident;//= 0;
                                    //string vehicleType_mauxe = listBSTraloi[i].vehicle_type.mauxe;//= "";
                                    //float vehicleType_confidence_mx = listBSTraloi[i].vehicle_type.confident_mx;//= 0;
                                    //string vehicleType_dauduoi = listBSTraloi[i].vehicle_type.dauduoi;//= "";
                                    //float vehicleType_confidence_dauduoi = listBSTraloi[i].vehicle_type.confident_dauduoi;//= 0;
                                    //string vehicleType_vehicle_image = listBSTraloi[i].vehicle_type.vehicle_image;//= "";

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

                                        //Rectangle rectPhuongTienEdit = rectPhuongTien;
                                        //string tempLoaiXe = listBSTraloi[i].vehicle_type.loaixe; //car,truck, motor, bus

                                        //if (rectPhuongTien.Width > rectPhuongTien.Height)
                                        //{
                                        //    rectPhuongTienEdit.X = rectPhuongTien.X;
                                        //    rectPhuongTienEdit.Width = rectPhuongTien.Width;

                                        //    rectPhuongTienEdit.Y = rectPhuongTien.Y - (rectPhuongTien.Width - rectPhuongTien.Height) / 2;
                                        //    rectPhuongTienEdit.Height = rectPhuongTien.Height + (rectPhuongTien.Width - rectPhuongTien.Height);

                                        //    if (rectPhuongTienEdit.Y < 0)
                                        //    {
                                        //        rectPhuongTienEdit.Y = 0;
                                        //    }
                                        //    if (rectPhuongTienEdit.Y + rectPhuongTienEdit.Height > max_height)
                                        //    {
                                        //        rectPhuongTienEdit.Y = max_height - rectPhuongTienEdit.Height;
                                        //    }
                                        //}
                                        //else if (rectPhuongTien.Width < rectPhuongTien.Height)
                                        //{
                                        //    rectPhuongTienEdit.Y = rectPhuongTien.Y;
                                        //    rectPhuongTienEdit.Height = rectPhuongTien.Height;

                                        //    rectPhuongTienEdit.X = rectPhuongTien.X - (rectPhuongTien.Height - rectPhuongTien.Width) / 2;
                                        //    rectPhuongTienEdit.Width = rectPhuongTien.Width + (rectPhuongTien.Height - rectPhuongTien.Width);

                                        //    if (rectPhuongTienEdit.X < 0)
                                        //    {
                                        //        rectPhuongTienEdit.X = 0;
                                        //    }
                                        //    if (rectPhuongTienEdit.X + rectPhuongTienEdit.Width > max_width)
                                        //    {
                                        //        rectPhuongTienEdit.X = max_width - rectPhuongTienEdit.Width;
                                        //    }
                                        //}

                                        //LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropBienSo, rectBienSo);
                                        //LuuAnhCropBienSo(bmpAnhGoc, pathAnhCropPhuongTien, rectPhuongTienEdit);
                                        #endregion

                                        #region Sử dụng AI python để lưu ảnh cropt Biển số & Phương tiện
                                        //// Ảnh cropt biển số & phương tiện từ Base64String của AI trả về
                                        //Bitmap plateImage = (Bitmap) GetImage(Convert.FromBase64String(listBSTraloi[i].plate_image));
                                        //Bitmap vehicleImage = (Bitmap)GetImage(Convert.FromBase64String(listBSTraloi[i].vehicle_type.vehicle_image));

                                        // Lưu ảnh cropt biển số & phương tiện từ Base64String của AI trả về
                                        //File.WriteAllBytes(pathAnhCropBienSo, Convert.FromBase64String(listBSTraloi[i].plate_image));
                                        //File.WriteAllBytes(pathAnhCropPhuongTien, Convert.FromBase64String(listBSTraloi[i].vehicle_type.vehicle_image));
                                        #endregion

                                        //bienSo = Fix_LD(bienSo);
                                        //bienSo = Fix_Province(bienSo);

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
                                        //objectLuuES.mauXe = vehicleType_mauxe;
                                        //objectLuuES.dauduoi = vehicleType_dauduoi;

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
                                        //objectLuuES.confidence_bs_format = confidence_bs_format;
                                        //objectLuuES.confidence_vehicletype = vehicleType_confidence;
                                        //objectLuuES.confidence_mx = vehicleType_confidence_mx;
                                        //objectLuuES.confidence_dauduoi = vehicleType_confidence_dauduoi;

                                        //objectLuuES.base64StringImgBienSo = plate_image;
                                        //objectLuuES.base64StringImgPhuongTien = vehicleType_vehicle_image;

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
                                XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                            }
                        }
                        else
                        {
                            XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                        }
                    }
                    else
                    {
                        XoaFileAnToan(anhChupYeuCauNDBS.pathAnhChup);
                    }
                    #endregion

                    LogInfo_Debug("CAM: " + currentCamera.ID + "-" + currentCamera.Name + " end NDBS, " + anhChupYeuCauNDBS.ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                };
                Task task = new Task(myaction);
                task.Start();

                await task;

                //// Làm gì đó sau khi chạy Task ở đây
                //Console.WriteLine("Async2: Làm gì đó sau khi task kết thúc");

                // Không cần trả về vì gốc đồng bộ trả về void, đồng bộ sẽ trả về Task
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", NDBS error: " + ex.ToString());
            }
            finally
            {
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
                //MessageBox.Show("An error occur while get image from byte array: " + ex.Message);
                return null;
            }
        }

        private void LuuAnhCropBienSo(Bitmap bmpAnhGoc, string pathAnhCropBienSo, Rectangle rectBienSo)
        {
            try
            {
                if (rectBienSo != null && rectBienSo != Rectangle.Empty)
                {
                    Bitmap bmpBienSo = MainForm.configs.CropImage(bmpAnhGoc, rectBienSo);
                    if (bmpBienSo != null)
                    {
                        MainForm.configs.SaveImage(bmpBienSo, pathAnhCropBienSo);
                        // CropImage gặp lỗi thì trả lại chính ảnh gốc, ảnh đó còn dùng tiếp
                        if (bmpBienSo != bmpAnhGoc)
                            bmpBienSo.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuAnhCropBienSo: " + ex.ToString());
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
                Configuration.logger.Error("TimLoaiXeTrungKhop " + ex.ToString());
            }
        }
        private void LuuAnhTCVeHinhBS(Bitmap bmpAnhGoc, string pathAnhVeHinh, List<BienSoAI> listBienSos)
        {
            try
            {
                Font arialFont = new Font("Arial", 20);
                Pen penRed = new Pen(Color.Red, 2);
                Pen penYelloư = new Pen(Color.Yellow, 2);

                //List<BienSoAI> listBienSos = traLoiFull_AI.listBienSos;
                List<Rectangle> listRecs = new List<Rectangle>();

                if (listBienSos.Count > 0)
                {
                    using (Bitmap _bmp = Configuration.SaoChepVung(bmpAnhGoc, new Rectangle(0, 0, bmpAnhGoc.Width, bmpAnhGoc.Height)))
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

                        MainForm.configs.SaveImage(_bmp, pathAnhVeHinh);
                        _bmp.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", VeBienSoLenAnh" + ex.ToString());
            }
        }

        private void SaveESTimer_Tick(object sender, EventArgs e)
        {
            if (!SaveBSDatabaseWorker.IsBusy)
                SaveBSDatabaseWorker.RunWorkerAsync();
        }

        private void SaveBSDatabaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            // xử lý hết hàng đợi trong một lượt, dừng giữa chừng nếu camera đang tắt
            ObjectBS_ElasticSearch objectLuuES = null;
            while (!worker.CancellationPending && !prepareToStop && hangDoiLuuES.TryDequeue(out objectLuuES))
            {
                try
                {
                    XuLyThongTinBS(objectLuuES);
                }
                catch (Exception ex)
                {
                    LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", SaveBSDatabaseWorker: " + ex.ToString());
                }
            }
        }

        private void XuLyThongTinBS(ObjectBS_ElasticSearch objectLuuES)
        {
            try
            {
                if (objectLuuES != null)
                {
                    DateTime ngayGio = objectLuuES.ngayGio;

                    #region Đọc các giá trị từ Object ra
                    BienSoLuuES bsLuuES = new BienSoLuuES();
                    bsLuuES.CamID = objectLuuES.CamID;
                    bsLuuES.EventDateTime = ngayGio.ToString("yyyy-MM-dd") + "T" + ngayGio.ToString("HH:mm:ss.fffffff") + "+07:00";
                    bsLuuES.PlateNumber = objectLuuES.plateNumber;

                    bsLuuES.VehicleTypeByAI = objectLuuES.VehicleTypeByAI; //LoaiXeOto = "";
                    bsLuuES.VehicleType = objectLuuES.VehicleType;

                    bsLuuES.MauBien = objectLuuES.mauBien;
                    bsLuuES.MauXe = objectLuuES.mauXe;
                    bsLuuES.DauXeDuoiXe = objectLuuES.dauduoi;

                    bsLuuES.LogoXe = 0;     // chưa có
                    bsLuuES.TocDoXe = 0;    // chưa có

                    bsLuuES.PathImageBienSo = objectLuuES.pathImageBienSo;
                    bsLuuES.PathImagePhuongTien = objectLuuES.pathImagePhuongTien;
                    bsLuuES.PathImageToanCanh = objectLuuES.pathImageToanCanh;
                    bsLuuES.PathImageToanCanh2 = objectLuuES.pathImageToanCanh2;
                    bsLuuES.PathImageToanCanhVeHinh = objectLuuES.pathImageToanCanhVeHinh;

                    bsLuuES.RecBienSo = objectLuuES.recBienSo.X + ";" + objectLuuES.recBienSo.Y + ";" + objectLuuES.recBienSo.Width + ";" + objectLuuES.recBienSo.Height;
                    bsLuuES.RecPhuongTien = objectLuuES.recPhuongTien.X + ";" + objectLuuES.recPhuongTien.Y + ";" + objectLuuES.recPhuongTien.Width + ";" + objectLuuES.recPhuongTien.Height;

                    bsLuuES.IsDungDinhDangBS = false;
                    bsLuuES.XacNhanXoa = false;
                    bsLuuES.LyDoBoBienSo = "";
                    bsLuuES.IsDoiChieuThanhCong = false; // Kiểm tra có trong danh sách ĐEN / VIP

                    bsLuuES.IDDoiTuong = 0;
                    bsLuuES.HoTenDoiTuong = "";
                    bsLuuES.DiaChiDoiTuong = "";
                    bsLuuES.GhiChuDoiTuong = "";
                    bsLuuES.CanBoLienHe = "";
                    bsLuuES.ChucVu = "";
                    bsLuuES.DonVi = "";
                    bsLuuES.DienThoai = "";
                    bsLuuES.NamSinhDoiTuong = "";
                    bsLuuES.BietDanhDoiTuong = "";
                    bsLuuES.VuViec = "";

                    bsLuuES.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                    bsLuuES.MaSoHuongGS = currentDiemGS.MaSoHuongGS;

                    bsLuuES.ViTri = tenCameras; // currentDiemGS.TenDiemGS; 
                    bsLuuES.KinhDo = currentDiemGS.KinhDo;
                    bsLuuES.ViDo = currentDiemGS.ViDo;

                    bsLuuES.IPMay = MainForm.configs.ipMayTinh;

                    bsLuuES.Confidence = objectLuuES.confidence;
                    bsLuuES.Confidence_bs_format = objectLuuES.confidence_bs_format;
                    bsLuuES.Confidence_mau_xe = objectLuuES.confidence_mx;
                    bsLuuES.Confidence_loai_xe = objectLuuES.confidence_vehicletype;
                    bsLuuES.Confidence_dau_duoi = objectLuuES.confidence_dauduoi;
                    bsLuuES.RecGioiHan = objectLuuES.recGioiHan.X + ";" + objectLuuES.recGioiHan.Y + ";" + objectLuuES.recGioiHan.Width + ";" + objectLuuES.recGioiHan.Height;

                    bsLuuES.RecognizeTime = objectLuuES.recognizeTime;
                    bsLuuES.ReCheckAIBB = 0;

                    bsLuuES.Base64StringImgBienSo = "";     // objectLuuES.base64StringImgBienSo;
                    bsLuuES.Base64StringImgPhuongTien = ""; // objectLuuES.base64StringImgPhuongTien;




                    #endregion

                    #region Kiểm tra biển số đen, biển số đặc biệt
                    if (bsLuuES.PlateNumber != "" && MainForm.configs.vehicles.Count > 0)
                    {
                        foreach (Vehicle vehicleCheck in MainForm.configs.vehicles)
                        {
                            if ((vehicleCheck.Status == 0) && (vehicleCheck.PlateNumber == bsLuuES.PlateNumber))
                            {
                                bsLuuES.IsDoiChieuThanhCong = true;

                                bsLuuES.IDDoiTuong = (int)vehicleCheck.ID;
                                bsLuuES.HoTenDoiTuong = vehicleCheck.OwnerName;
                                bsLuuES.DiaChiDoiTuong = vehicleCheck.OwnerAddress;
                                bsLuuES.GhiChuDoiTuong = vehicleCheck.VehicleDetailInfo;
                                bsLuuES.CanBoLienHe = vehicleCheck.DonViTruyTim;
                                bsLuuES.ChucVu = "";
                                bsLuuES.DonVi = vehicleCheck.DonViTruyTim;
                                bsLuuES.DienThoai = "";
                                bsLuuES.NamSinhDoiTuong = "";
                                bsLuuES.BietDanhDoiTuong = "";
                                bsLuuES.VuViec = "";

                                bsLuuES.RegVehicleID = (int)vehicleCheck.ID;
                                bsLuuES.RegVehicleType = vehicleCheck.VehicleType;
                                bsLuuES.RegVehicleColor = vehicleCheck.VehicleColor;
                                bsLuuES.RegVehicleBrand = vehicleCheck.VehicleBrand;
                                bsLuuES.RegVehicleModel = vehicleCheck.VehicleModel;
                                bsLuuES.RegVehicleGroup = vehicleCheck.VehicleGroup;
                                bsLuuES.RegVehicleDetailInfo = vehicleCheck.VehicleDetailInfo;
                                bsLuuES.RegOwnerCode = vehicleCheck.OwnerCode;
                                bsLuuES.RegOwnerName = vehicleCheck.OwnerName;
                                bsLuuES.RegOwnerBirthday = vehicleCheck.OwnerBirthday.ToString("yyyy-MM-dd") + "T" + vehicleCheck.OwnerBirthday.ToString("HH:mm:ss.fffffff") + "+07:00";
                                bsLuuES.RegOwnerSex = vehicleCheck.OwnerSex;
                                bsLuuES.RegOwnerPhone = vehicleCheck.OwnerPhone;
                                bsLuuES.RegOwnerAddress = vehicleCheck.OwnerAddress;
                                bsLuuES.RegOwnerGroup = vehicleCheck.OwnerGroup;
                                bsLuuES.RegOwnerCompany = vehicleCheck.OwnerCompany;
                                bsLuuES.RegOwnerDepartment = vehicleCheck.OwnerDepartment;
                                bsLuuES.RegOwnerDetailInfo = vehicleCheck.OwnerDetailInfo;
                                bsLuuES.RegNhom = vehicleCheck.Nhom;
                                bsLuuES.RegNgayPhatLenhTim = vehicleCheck.DatePhatLenhTruyTim.ToString("yyyy-MM-dd") + "T" + vehicleCheck.DatePhatLenhTruyTim.ToString("HH:mm:ss.fffffff") + "+07:00";
                                bsLuuES.RegDonViTruyTim = vehicleCheck.DonViTruyTim;
                                bsLuuES.RegLyDoTruyTim = vehicleCheck.LyDoTruyTim;
                                bsLuuES.RegDonViCanCanhBao = vehicleCheck.DonViCanCanhBao;
                                bsLuuES.RegBlackList = (int)vehicleCheck.BlackList;
                                bsLuuES.RegBlackListGroupName = vehicleCheck.BlackListGroupName;
                                bsLuuES.RegWhiteList = (int)vehicleCheck.WhiteList;
                                bsLuuES.RegWhiteListGroupName = vehicleCheck.WhiteListGroupName;
                                bsLuuES.RegStatus = (int)vehicleCheck.Status;
                                bsLuuES.RegDescription = vehicleCheck.Description;


                                //Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, objectLuuES.fileAnhGoc + ".mp4"));
                                break;
                            }
                        }
                    }
                    #endregion

                    #region Check biển số lưu
                    bool isLuuBienSo = false;

                    if (bsLuuES.PlateNumber == "")
                    {
                        // Không lưu biển số rỗng
                        isLuuBienSo = true;
                        bsLuuES.XacNhanXoa = false;
                        bsLuuES.LyDoBoBienSo = "bien so khong co";
                        bsLuuES.IsDungDinhDangBS = false;

                    }
                    else if (bsLuuES.PlateNumber.Length < 3)
                    {
                        // Không lưu biển số chỉ có 1, 2 ký tự
                        isLuuBienSo = true;
                        bsLuuES.XacNhanXoa = false;
                        bsLuuES.LyDoBoBienSo = "bien so co do dai < 3";
                        bsLuuES.IsDungDinhDangBS = false;
                    }
                    else
                    {
                        //bool isDungFormat_BienSo = MainForm.configs.IsLicensePlateNumber(bsLuuES.PlateNumber);
                        string vehicleCheckByFormatLicensePlate = MainForm.configs.IsLicensePlateNumberWithVehicleTyoe(bsLuuES.PlateNumber);
                        bool isDungFormat_BienSo = false;

                        if ((DanhSachBienSoOkGanNhat.Count > 0) && (DanhSachBienSoOkGanNhat.ContainsKey(bsLuuES.PlateNumber)))
                        {
                            // Xe có trong danh sách xe gần nhất => lưu xóa tạm
                            isLuuBienSo = true;
                            bsLuuES.XacNhanXoa = true;
                            bsLuuES.LyDoBoBienSo = "biển xe lập lại";
                            //cap nhat ngay giờ mới vào biển số
                            DanhSachBienSoOkGanNhat[bsLuuES.PlateNumber] = DateTime.Now;
                        }
                        else
                        {
                            // Danh sách xe gần nhất chưa có gì hoặc xe không có trong danh sách xe gần nhất thì thêm xe vào danh sách
                            DanhSachBienSoOkGanNhat.TryAdd(bsLuuES.PlateNumber, DateTime.Now);

                            if (vehicleCheckByFormatLicensePlate == "")
                            {
                                // nếu không đúng format biển số => lưu xóa tạm
                                isLuuBienSo = true;
                                bsLuuES.XacNhanXoa = false;
                                bsLuuES.LyDoBoBienSo = "sai định dạng biển số";
                                isDungFormat_BienSo = false;
                            }
                            else
                            {
                                bool isDoiChieuFormatBSoVoiLoaiPT = false;
                                if (!isDoiChieuFormatBSoVoiLoaiPT)
                                {
                                    isLuuBienSo = true;
                                    bsLuuES.XacNhanXoa = false;
                                    bsLuuES.LyDoBoBienSo = "";
                                    isDungFormat_BienSo = true;
                                }
                                else
                                {
                                    if (bsLuuES.VehicleTypeByAI == "")
                                    {
                                        // nếu AI không xác định được loại xe thì 
                                        // coi là đúng format biển số => lưu chính thức
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else if (bsLuuES.VehicleTypeByAI == "motor" && vehicleCheckByFormatLicensePlate.Contains("motor"))
                                    {
                                        // nếu AI xác định là motor và check định dạng biển số có chứa 'motor'
                                        // thì đúng định dạng xe máy
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;

                                    }
                                    else if ((bsLuuES.VehicleTypeByAI == "car" || bsLuuES.VehicleTypeByAI == "truck" || bsLuuES.VehicleTypeByAI == "bus")
                                              && vehicleCheckByFormatLicensePlate.Contains("car"))
                                    {
                                        // nếu AI xác định là car, truck,  bus và check định dạng biển số có chứa 'car'
                                        // thì đúng định dạng ô tô
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;

                                    }
                                    else
                                    {
                                        // nếu đúng format biển số => lưu chính thức
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "đúng định dạng biển số, nhưng không khớp với loại phương tiện";
                                        isDungFormat_BienSo = true;
                                    }
                                }


                            }
                        }

                        bsLuuES.IsDungDinhDangBS = isDungFormat_BienSo;

                    }
                    #endregion

                    if (isLuuBienSo)
                    {
                        string MauXe = "";
                        string DauXeDuoiXe = "";
                        if (objectLuuES.VehicleTypeByAI == "car" || objectLuuES.VehicleTypeByAI == "bus" || objectLuuES.VehicleTypeByAI == "truck")
                        {
                            NhanDangMauXe_DauDuoi(objectLuuES.pathImagePhuongTien, ref MauXe, ref DauXeDuoiXe);

                            bsLuuES.MauXe = MauXe;
                            bsLuuES.DauXeDuoiXe = DauXeDuoiXe;
                            Configuration.logger.Information("MauXe " + MauXe + "  DauXeDuoiXe " + DauXeDuoiXe);
                        }
                        string idElasticBienSo = "";
                        LuuBienSoVaoElasticSearch(bsLuuES, ref idElasticBienSo, ngayGio);

                        TaoEventRaMainForm(objectLuuES.chiTietJsonBienSoAI, bsLuuES, idElasticBienSo, ngayGio);


                    }
                }
                else
                {
                    LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuThongTinBS error: " + "objectLuuSQL is NULL");
                }

            }
            catch (Exception ex)
            {
                //if (ex.ToString().Contains("Object reference not set to an instance of an object") || ex.ToString().Contains("Index was outside the bounds of the array"))
                //{
                //    countLoiObject++;
                //}

                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuThongTinBS error: " + ex.ToString());
            }
        }
        private void NhanDangMauXe_DauDuoi(string pathAnhLoaiXe, ref string MauXe, ref string DauXeDuoiXe)
        {
            try
            {
                MauXe = "";
                DauXeDuoiXe = "";
                if (pathAnhLoaiXe != "" && File.Exists(pathAnhLoaiXe))
                {
                    string diaChiAPI = "http://" + MainForm.configs.apiBienSoIP + ":" + MainForm.configs.apiBienSoPort.ToString();
                    var client = new RestSharp.RestClient(diaChiAPI);

                    client.Timeout = 60000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + (apiIndex + 10).ToString(),
                        Method = RestSharp.Method.POST
                    };
                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();
                    ttRequet.fileanh = pathAnhLoaiXe;

                    ttRequet.modexuly = 4;

                    request.AddJsonBody(ttRequet);

                    var responseMauXe = client.Execute(request);


                    if (responseMauXe.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string retStr = responseMauXe.Content;

                        if (retStr != "" && retStr.Length > 3)
                        {
                            TraLoiFull_AI_BS traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(retStr);
                            //List<BienSoAI> listTraloi = traLoiFull_AI.listBienSos;
                            List<LoaiXeAI> listLoaiXe = traLoiFull_AI.listLoaiXes;

                            if (listLoaiXe != null && listLoaiXe.Count > 0)
                            {
                                for (int j = 0; j < listLoaiXe.Count; j++)
                                {
                                    MauXe = listLoaiXe[j].mauxe;
                                    DauXeDuoiXe = listLoaiXe[j].dauduoi;
                                    break;
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        private void TaoEventRaMainForm(List<BienSoAI> chiTietJsonBienSoAI, BienSoLuuES biensoluu, string idElasticBienSo, DateTime ngayGio)
        {
            try
            {
                List<KetQuaObjectAI> listKQBienSos = new List<KetQuaObjectAI>();
                KetQuaObjectAI kqBienSo = new KetQuaObjectAI();

                kqBienSo.idElasticBienSo = idElasticBienSo;
                kqBienSo.IndexCam = biensoluu.CamID;
                kqBienSo.TenCam = biensoluu.ViTri;//currentCamera.TextOverlay /*+ " - " + biensoluu.PlateNumber*/;
                kqBienSo.MaSoDiemGS = biensoluu.MaSoDiemGS;
                kqBienSo.KinhDo = biensoluu.KinhDo.ToString();
                kqBienSo.ViDo = biensoluu.ViDo.ToString();
                kqBienSo.IpMayXuLy = MainForm.configs.ipMayTinh;

                kqBienSo.BienSo = biensoluu.PlateNumber;
                kqBienSo.EventDateTime = ngayGio;
                //kqBienSo.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                kqBienSo.IsDoiChieuOK = biensoluu.IsDoiChieuThanhCong;
                kqBienSo.IsDungDinhDangBS = biensoluu.IsDungDinhDangBS;
                //kqKhuonMat.IDEvent = idEvent;
                kqBienSo.LoaiBaoCao = "bien_so";
                kqBienSo.TenDoiTuong = biensoluu.PlateNumber;
                if (biensoluu.HoTenDoiTuong != "")
                {
                    //kqKhuonMat.TenDoiTuong = biensoluu.PlateNumber + " " + HoTenDoiTuong;
                    kqBienSo.TenDoiTuong = biensoluu.HoTenDoiTuong;
                }
                kqBienSo.LoaiXeByAI = biensoluu.VehicleTypeByAI;
                kqBienSo.LoaiXe = biensoluu.VehicleType;
                kqBienSo.MauXe = biensoluu.MauXe;
                kqBienSo.MauBien = biensoluu.MauBien;

                kqBienSo.FileAnhTrungKhop = "";
                kqBienSo.IdDoiTuong = biensoluu.IDDoiTuong;
                //kqKhuonMat.dacdiemKM = kmtd.listDacDiemKM[i];
                kqBienSo.FileAnh = "";

                kqBienSo.PathImageAIObj = biensoluu.PathImageBienSo;
                kqBienSo.PathImagePhuongTien = biensoluu.PathImagePhuongTien;
                kqBienSo.PathImageToanCanh = biensoluu.PathImageToanCanh;
                kqBienSo.PathImageToanCanh2 = biensoluu.PathImageToanCanh2;

                kqBienSo.PathImageToanCanhVeHinh = biensoluu.PathImageToanCanhVeHinh;

                if (File.Exists(biensoluu.PathImagePhuongTien))
                {
                    kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImagePhuongTien);
                }
                else if (File.Exists(biensoluu.PathImageBienSo))
                {
                    kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImageBienSo);
                }

                kqBienSo.ChiTietJsonBienSoAI = chiTietJsonBienSoAI;
                kqBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                kqBienSo.DonViTruyTim = biensoluu.DonVi;
                kqBienSo.GhiChuBienSoDen = biensoluu.GhiChuDoiTuong;

                if (biensoluu.RecPhuongTien.Length > 6 && biensoluu.RecPhuongTien.Contains(";"))
                {
                    string[] recLoaiXe_split = biensoluu.RecPhuongTien.Split(';');
                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                    int.TryParse(recLoaiXe_split[0], out rec_x);
                    int.TryParse(recLoaiXe_split[1], out rec_y);
                    int.TryParse(recLoaiXe_split[2], out rec_w);
                    int.TryParse(recLoaiXe_split[3], out rec_h);
                    kqBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                }
                if (biensoluu.RecBienSo.Length > 6 && biensoluu.RecBienSo.Contains(";"))
                {
                    string[] recBienSo_split = biensoluu.RecBienSo.Split(';');
                    int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                    int.TryParse(recBienSo_split[0], out rec_x);
                    int.TryParse(recBienSo_split[1], out rec_y);
                    int.TryParse(recBienSo_split[2], out rec_w);
                    int.TryParse(recBienSo_split[3], out rec_h);
                    kqBienSo.RecBienSo = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                }


                //var client = new RestClient("http://localhost:3500");
                //var request = new RestRequest("upload", Method.POST);
                //request.AlwaysMultipartFormData = true;
                //request.AddHeader("Content-Type", "multipart/form-data");

                ////request.AddQueryParameter("key", "FielAnh");
                //if (kqBienSo.PathImageAIObj!="")
                //    request.AddFile("AnhObject_"+DateTime.Now.ToString("yyyyMMdd_HHmmssfff"), kqBienSo.PathImageAIObj);

                //if (kqBienSo.PathImageToanCanh != "")
                //    request.AddFile("AnhTC_" + DateTime.Now.ToString("YYYYMMDD_HHmmssfff"), kqBienSo.PathImageToanCanh);

                //if (kqBienSo.PathImageToanCanhVeHinh != "")
                //    request.AddFile("AnhTCVH_" + DateTime.Now.ToString("YYYYMMDD_HHmmssfff"), kqBienSo.PathImageToanCanhVeHinh);

                //var response = client.Execute(request);


                listKQBienSos.Add(kqBienSo);
                //Console.WriteLine("Day su kien ra form " + kqBienSo.BienSo);
                //if (indexHienTheoCam == 0 || (indexHienTheoCam == index + 1))
                if (!biensoluu.XacNhanXoa && NhanDangBSCompleteEvent != null)
                {
                    //HienThiBSLenGiaoDien(listKQBienSos);
                    NhanDangBSCompleteEvent(this, listKQBienSos);
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuBienSoLienTuc error: " + ex.ToString());
                //MessageBox.Show(ex.ToString());
            }
        }

        private void LuuBienSoVaoElasticSearch(BienSoLuuES biensoluu, ref string idElasticBienSo, DateTime ngayGio)
        {
            try
            {
                #region Luu vao elasticsearch
                string tenBangHangThang = "tbleventbs_" + ngayGio.ToString("yyyy_MM");
                LogInfo("Start lưu biển số vào Elastic : " + biensoluu.PlateNumber.ToString() + " , - " + tenBangHangThang);
                if (!MainForm.configs.clientES.Indices.Exists(tenBangHangThang).Exists)
                {
                    MainForm.configs.clientES.Indices.Create(tenBangHangThang, c => c
                         .Map<BienSoLuuES2>(m => m.AutoMap())
                     );
                }

                //var response = client.Index(tweet, idx => idx.Index("mytweetindex")); //or specify index via settings.DefaultIndex("mytweetindex");
                //MessageBox.Show(response.ToString());
                // returns a Task<IndexResponse>
                //// Or, in an async-context
                //var response = await client.IndexAsync(tweet, idx => idx.Index("mytweetindex")); // awaits a Task<IndexResponse>

                var response = MainForm.configs.clientES.IndexAsync(biensoluu, idx => idx.Index(tenBangHangThang));
                LogInfo("Lưu biển số vào Elastic : " + biensoluu.PlateNumber.ToString() + "--- Response:" + response.Result.ToString());
                //LogInfo("Lưu biển số vào Elastic 2 : " + biensoluu.PlateNumber.ToString() + "--- Response:" + response.Result.Id);
                idElasticBienSo = response.Result.Id;
                #endregion
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", LuuBienSoLienTuc error: " + ex.ToString());
                //MessageBox.Show(ex.ToString());
            }
        }

        #endregion
    }
}
