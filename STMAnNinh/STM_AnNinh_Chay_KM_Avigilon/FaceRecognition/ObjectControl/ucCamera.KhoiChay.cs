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
        #region Task nhan dang AI khói cháy
        private int numOfFireSmokeTask = 0;

        // Mỗi camera chỉ có một lượt khói cháy đang chờ AI. AI trả lời chậm hơn tốc độ chụp thì lệnh dồn lại,
        // phần lớn hết 5s chờ mà không có kết quả, lại giữ luồng của thread pool mà việc khác đang cần.
        // Một lượt gồm 1 vùng (cả khung hình) hoặc 4 vùng chia nhỏ gửi cùng lúc trên cùng một ảnh.
        private void GuiNhanDangKhoiChay(string anh, DateTime ngayGio, Rectangle[] cacVung, bool reCheck, bool gioiHan, bool duocXoaAnh)
        {
            if (Interlocked.CompareExchange(ref khoiChayDangCho, 1, 0) != 0)
                return;
            Task.Run(async () =>
            {
                try
                {
                    bool[] duocXoa = await Task.WhenAll(cacVung.Select(vung => Task.Run(() => NhanDangAIKhoiChay(anh, ngayGio, vung, reCheck, gioiHan))));
                    // các vùng dùng chung một ảnh: chỉ xóa khi tất cả đã xong và không vùng nào thấy khói cháy
                    if (duocXoaAnh && duocXoa.All(x => x))
                        XoaFileAnToan(anh);
                }
                catch (Exception ex)
                {
                    LogError("CAM: " + currentCamera.ID + ", GuiNhanDangKhoiChay error: " + ex.ToString());
                }
                finally
                {
                    Interlocked.Exchange(ref khoiChayDangCho, 0);
                }
            });
        }

        private bool NhanDangAIKhoiChay(string anhChupYeuCauNDKhoiChay, DateTime ngayGio, Rectangle recGioiHan, bool reCheck, bool gioiHan)
        {
            bool khongCoGi = false;     // AI không trả về gì cần giữ ảnh
            bool coKhoiChay = false;
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfFireSmokeTask);


                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " start NDKhoiChay, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                #region send request to AI SERVER
                string diaChiAPI = "http://" + MainForm.configs.apiVuKhiIP + ":" + MainForm.configs.apiVuKhiPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = 5000;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangKhoiChayAI",
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestKhoiChay ttRequet = new ThongTinRequestKhoiChay();

                ttRequet.fileanh = anhChupYeuCauNDKhoiChay;

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                //ttRequet.object_w_min = currentCamera.MinPlateWidth;
                //ttRequet.object_w_max = currentCamera.MaxPlateWidth;
                //ttRequet.object_h_min = currentCamera.MinPlateHeight;
                //ttRequet.object_h_max = currentCamera.MaxPlateHeight;
                ttRequet.object_w_min = 0;
                ttRequet.object_w_max = 0;
                ttRequet.object_h_min = 0;
                ttRequet.object_h_max = 0;
                ttRequet.re_check = reCheck;
                ttRequet.key = MainForm.configs.apiVuKhiKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_KhoiChay>(retStr);
                        if (traLoiFull_AI_AnNinh == null || traLoiFull_AI_AnNinh.message != "ok")
                        {
                            LogError("CAM: " + currentCamera.ID + " AI khói cháy (" + diaChiAPI + ") trả message không phải ok: " + retStr);
                            khongCoGi = true;
                        }
                        else
                        {
                            List<VuKhiChayAI> listKhoiChays = traLoiFull_AI_AnNinh.ketquaNDKhoiChay;
                            if (listKhoiChays != null && listKhoiChays.Count > 0)
                            {
                                
                                //xoa file trong danh sach cach day 60 giay
                                //if (listDSCanhBaoKhoiChays.Count > 0)
                                //{
                                //    List<int> listIndexDeletes = new List<int>();
                                //    for (int i = 0; i < listDSCanhBaoKhoiChays.Count; i++)
                                //    {
                                //        DSRecAnNinh dsRecAnNinh = listDSCanhBaoKhoiChays[i];
                                //        if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBKhoiChayLienTiep) <= DateTime.Now)
                                //        {
                                //            listIndexDeletes.Add(i);
                                //        }
                                //    }
                                //    if (listIndexDeletes.Count > 0)
                                //    {
                                //        listIndexDeletes.Sort();
                                //        for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                                //        {
                                //            listDSCanhBaoKhoiChays.RemoveAt(listIndexDeletes[i]);
                                //        }
                                //    }
                                //}

                                //listFileCoDuLieu_DamDongs.TryAdd(anhChupYeuCauNDKhoiChay, anhChupYeuCauNDKhoiChay);

                                List<Rectangle> listRecKhoiChays = new List<Rectangle>();

                                for (int i = 0; i < listKhoiChays.Count; i++)
                                {
                                    if (listKhoiChays[i].tennhan == "fire" || listKhoiChays[i].tennhan == "smoke")
                                    {
                                        coKhoiChay = true;
                                        lastTimeCoChay = DateTime.UtcNow;
                                        listRecKhoiChays.Add(new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h));
                                    }
                                }

                                int countViPham = 0;
                                for (int i = 0; i < listKhoiChays.Count; i++)
                                {
                                    if (listKhoiChays[i].tennhan == "fire" || listKhoiChays[i].tennhan == "smoke")
                                    {
                                        countViPham++;
                                        Rectangle recKhoiChay = new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h);
                                        if (gioiHan)
                                        {
                                            if (check2Polygon(hieuUngAIs.polyVungChay, recKhoiChay))
                                            {
                                                XuLyKhoiChay(countViPham, ngayGio, recKhoiChay, recGioiHan, listRecKhoiChays, traLoiFull_AI_AnNinh, anhChupYeuCauNDKhoiChay, listKhoiChays[i]);
                                            }
                                        }
                                        else
                                        {
                                            XuLyKhoiChay(countViPham, ngayGio, recKhoiChay, recGioiHan, listRecKhoiChays, traLoiFull_AI_AnNinh, anhChupYeuCauNDKhoiChay, listKhoiChays[i]);
                                        }
                                        //luu tam vao du lieu
                                    }
                                    else
                                    {
                                        khongCoGi = true;
                                    }
                                }

                            }
                            else
                            {
                                khongCoGi = true;
                            }
                        }
                    }
                    else
                    {
                        khongCoGi = true;
                    }
                }
                else
                {
                    LogError("CAM: " + currentCamera.ID + " gọi AI khói cháy " + diaChiAPI + "/NhanDangKhoiChayAI thất bại, status=" + response.StatusCode + ", lỗi=" + response.ErrorMessage);
                    khongCoGi = true;
                }

                LogInfo_Debug("CAM " + currentCamera.ID + "-" + currentCamera.Name + " end NDNGUOI, " + ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff"));
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangAINguoi error: " + ex.ToString());
            }
            finally
            {
                Interlocked.Decrement(ref numOfFireSmokeTask);
            }
            // lỗi giữa chừng hoặc có khói cháy: không xóa, để worker dọn file xử lý sau
            return khongCoGi && !coKhoiChay;
        }

        //List<DSRecAnNinh> listDSCanhBaoKhoiChays = new List<DSRecAnNinh>();

        private void XuLyKhoiChay(int countViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecTaiNans, TraLoiFull_AI_KhoiChay traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI)
        {
            try
            {
                int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                if (recTN_x < 0)
                    recTN_x = 0;
                int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                if (recTN_y < 0)
                    recTN_y = 0;
                int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                //List<KetQuaKhuonMat> listKQViPhams = new List<KetQuaKhuonMat>();
                bool isXoaTam = false;
                string lyDoBoBienSo = "";
                //xử lý trùng lập toa do                
                //if (listDSCanhBaoKhoiChays.Count > 0)
                //{
                //    for (int i = 0; i < listDSCanhBaoKhoiChays.Count; i++)
                //    {
                //        DSRecAnNinh tainanKoBienSo = listDSCanhBaoKhoiChays[i];
                //        if (tainanKoBienSo.TenCanhBao == vuKhiChayAI.tennhan)
                //        {
                //            if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                //            {
                //                lyDoBoBienSo = "recAnNinh trung lap";
                //                listDSCanhBaoKhoiChays[i].EventDateTime = DateTime.Now;
                //                isXoaTam = true;
                //                break;
                //            }
                //        }
                //    }
                //}

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    //DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    //tainanKoBienSo.EventDateTime = eventDateTime;
                    //tainanKoBienSo.RecAnNinh = recCanhBao;
                    //tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    //tainanKoBienSo.TenCanhBao = vuKhiChayAI.tennhan;
                    //listDSCanhBaoKhoiChays.Add(tainanKoBienSo);
                }

                string fileAnhViPham = fileAnhGoc + "KhoiChay" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = MainForm.configs.NapAnhBanSao(fileAnhGoc);
                Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                if (bmpCropBienSo != null)
                    MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    //canvas.DrawPolygon(penRed, listPointVungCam.ToArray());
                    canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;
                viPham.FileAnh = fileAnhViPham;
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                var cols_commandString = new Dictionary<string, object>
                {
                    { "event_time", viPham.EventDateTime },
                    { "camera_index", viPham.indexCamera },
                    { "original_image_file", viPham.FileAnhGoc },
                    { "image_file", viPham.FileAnh },
                    { "recognize_time", viPham.RecognizeTime },
                    { "is_confirmed_delete", viPham.XacNhanXoa },
                    { "thumbnail_time", viPham.ThumbnailTime },
                    { "temp_delete_reason", viPham.LyDoXoaTam },
                    { "alert_coordinates", viPham.ToaDoCanhBao },
                    { "alert_content", viPham.NoiDungCanhBao },
                    { "point_code", viPham.MaSoDiemGS },
                    { "direction_code", viPham.MaSoHuongGS },
                    { "detect_confidence", viPham.Confidence },
                    { "ai_response_json", viPham.TraLoiFullAI },
                    { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                    { "rec_list_json", viPham.ListRecCanhBao },
                    { "" +
                    "camera_name", tenCameras },
                    { "processing_ip", MainForm.configs.ipMayTinh },
                    { "" +
                    "longitude", hieuUngAIs.kinhDo },
                    { "latitude", hieuUngAIs.viDo },
                };
                object ob = MainForm.configs.Try(() => (object)MainForm.configs.Repo.Events.InsertEvent(EventTypes.FireSmoke, cols_commandString), (object)null);

                Int64 idEvent = 0;
                if (ob != null)
                {
                    idEvent = Int64.Parse(ob.ToString());

                    //luu thong tin vao bang temp
                    var cols_commandTemp = new Dictionary<string, object>
                    {
                        { "id", idEvent },
                        { "event_time", viPham.EventDateTime },
                        { "camera_index", viPham.indexCamera },
                        { "original_image_file", viPham.FileAnhGoc },
                        { "image_file", viPham.FileAnh },
                        { "recognize_time", viPham.RecognizeTime },
                        { "is_confirmed_delete", viPham.XacNhanXoa },
                        { "thumbnail_time", viPham.ThumbnailTime },
                        { "temp_delete_reason", viPham.LyDoXoaTam },
                        { "alert_coordinates", viPham.ToaDoCanhBao },
                        { "alert_content", viPham.NoiDungCanhBao },
                        { "point_code", viPham.MaSoDiemGS },
                        { "direction_code", viPham.MaSoHuongGS },
                        { "detect_confidence", viPham.Confidence },
                        { "ai_response_json", viPham.TraLoiFullAI },
                        { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                        { "rec_list_json", viPham.ListRecCanhBao },
                        { "camera_name", tenCameras },
                        { "longitude", hieuUngAIs.kinhDo },
                        { "latitude", hieuUngAIs.viDo },
                    };

                    MainForm.configs.Try(() => { MainForm.configs.Repo.Events.InsertTemp(EventTypes.FireSmoke, cols_commandTemp); return true; });

                    //ghi hình
                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4"));

                    if (idEvent > 0)
                    {

                        #region đẩy dữ liệu về máy chủ quản lý tập trung
                        //if (Configuration.IPMayChu != "")
                        //{
                        //    isKhongDayVideoVeServers[index] = false;

                        //    DayDuLieuVeTrungTam ttRequet = new DayDuLieuVeTrungTam();
                        //    //string tenBang = "tblEventRL_" + ngayGio.Year.ToString() + "_" + ngayGio.Month.ToString();
                        //    //commandString = commandString.Replace("tblEvent", tenBang);
                        //    ttRequet.commandMaHoa = CryptorEngine.Encrypt(commandString, true);
                        //    ttRequet.vehicleImagePath = vehicleImagePath;
                        //    Task.Run(() => configs.InsertCommandTrungTam(ttRequet, hieuUngAIs.maSoDiemGS));
                        //}
                        #endregion

                        KetQuaObjectAI kqKhoiChay = new KetQuaObjectAI();
                        kqKhoiChay.IndexCam = currentCamera.ID;
                        kqKhoiChay.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqKhoiChay.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqKhoiChay.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqKhoiChay.ViDo = currentDiemGS.ViDo.ToString();
                        kqKhoiChay.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqKhoiChay.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqKhoiChay.IsDoiChieuOK = false;
                        //kqKhuonMat.recCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqKhoiChay.LoaiBaoCao = "khoi_chay";
                        kqKhoiChay.TenDoiTuong = "";
                        kqKhoiChay.FileAnhTrungKhop = "";
                        kqKhoiChay.FileAnh = fileAnhViPham;
                        if (File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqKhoiChay.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");

                        }
                        kqKhoiChay.PathImageAIObj = fileAnhViPham + ".jpg";
                        kqKhoiChay.PathImageToanCanh = fileAnhGoc;
                        kqKhoiChay.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqKhoiChay.LoiViPham = vuKhiChayAI.tennhan;
                        kqKhoiChay.IdEvent = idEvent;

                        if (NhanDangKhoiChayCompleteEvent != null)
                        {
                            NhanDangKhoiChayCompleteEvent(this, kqKhoiChay);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // trước đây nuốt lỗi im lặng -> AI báo có cháy nhưng không hiện lên giao diện mà không biết lý do
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyKhoiChay error: " + ex.ToString());
            }
        }
        #endregion
    }
}
