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
using STM_AnNinh.Data.Repository;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region xuly Nga
        List<DSRecAnNinh>[] listDSCanhBaoNgas = new List<DSRecAnNinh>[] { new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>() };
        // ảnh đang chờ AI ngã (tới 60s): worker chưa được dọn. Chỉ ảnh có người ngã mới vào listFileCoDuLieu_Ngas
        private readonly ConcurrentDictionary<string, string> fallPendingFrames = new ConcurrentDictionary<string, string>();

        private async Task nhanDangNga(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                fallPendingFrames.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                string fileAnh = anhChupYeuCauNDNga;

                string diaChiAPI = "http://" + AppState.configs.apiPoseIP + ":" + AppState.configs.apiPosePort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangPoseAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestPose ttRequet = new ThongTinRequestPose();
                ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiPoseIP, fileAnh);
                ttRequet.fileanhluu = fileAnh;
                //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                ttRequet.modexuly = 1;
                ttRequet.key = AppState.configs.apiPoseKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose_Nga>(retStr);
                        List<PoseAI_Nga> listNgas = traLoiFull_AI_AnNinh.listPoses;
                        if (listNgas != null && listNgas.Count > 0)
                        {
                            //xoa file trong danh sach cach day 60 giay
                            if (listDSCanhBaoNgas[index].Count > 0)
                            {
                                List<int> listIndexDeletes = new List<int>();
                                for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                                {
                                    DSRecAnNinh dsRecAnNinh = listDSCanhBaoNgas[index][i];
                                    if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBNgaLienTiep) <= DateTime.Now)
                                    {
                                        listIndexDeletes.Add(i);
                                    }
                                }
                                if (listIndexDeletes.Count > 0)
                                {
                                    listIndexDeletes.Sort();
                                    for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                                    {
                                        listDSCanhBaoNgas[index].RemoveAt(listIndexDeletes[i]);
                                    }
                                }
                            }

                            listFileCoDuLieu_Ngas.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);

                            List<Rectangle> listRecNgas = new List<Rectangle>();

                            for (int i = 0; i < listNgas.Count; i++)
                            {
                                listRecNgas.Add(new Rectangle(listNgas[i].recx, listNgas[i].recy, listNgas[i].recw, listNgas[i].rech));
                            }

                            int countViPham = 0;
                            for (int i = 0; i < listNgas.Count; i++)
                            {
                                countViPham++;
                                Rectangle recNga = new Rectangle(listNgas[i].recx, listNgas[i].recy, listNgas[i].recw, listNgas[i].rech);
                                //luu tam vao du lieu
                                await XuLyNga(index, countViPham, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh, fileAnh, listNgas[i]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong nhanDangNga", ex);
            }
            finally
            {
                fallPendingFrames.TryRemove(anhChupYeuCauNDNga, out _);
            }
        }
        private async Task nhanDangNga_Nguoi_Only(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                fallPendingFrames.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                string fileAnh = anhChupYeuCauNDNga;

                string diaChiAPI = "http://" + AppState.configs.apiHeadIP + ":" + AppState.configs.apiHeadPort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangHeadNguoiColorAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestVuKhiChay ttRequet = new ThongTinRequestVuKhiChay();
                ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiHeadIP, fileAnh);

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                //modexuly : 0-head + nguoi, 1-Head only, 2-Nguoi only, 3-ColorAI only
                ttRequet.modexuly = 2;
                ttRequet.key = AppState.configs.apiHeadKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_HeadNguoiColor traLoiFull_AI_AnNinh = JsonConvert.DeserializeObject<TraLoiFull_AI_HeadNguoiColor>(retStr);
                        List<VuKhiChayAI> listNguois = traLoiFull_AI_AnNinh.listNguois;
                        if (listNguois != null && listNguois.Count > 0)
                        {
                            Bitmap anhGoc = ImageService.NapAnhBanSao(fileAnh);
                            int countanhluu = 1;
                            //loai bỏ các trường hợp người đứng tỷ lệ height > 2*width
                            for (int j = 0; j < listNguois.Count; j++)
                            {
                                if (listNguois[j].rec_h > 2 * listNguois[j].rec_w)
                                {
                                }
                                else
                                {
                                    double delta_w = listNguois[j].rec_w * 0.15;
                                    double delta_h = listNguois[j].rec_h * 0.15;

                                    Rectangle rec = new Rectangle((int)(listNguois[j].rec_x - delta_w), (int)(listNguois[j].rec_y - delta_h), (int)(listNguois[j].rec_w + 2 * delta_w), (int)(listNguois[j].rec_h + 2 * delta_h));
                                    //loai bo các trường hợp sát khung ảnh                              
                                    if (rec.X > 0 && rec.Y > 0 && (rec.X + rec.Width < anhGoc.Width) && (rec.Y + rec.Height < anhGoc.Height))
                                    {
                                        //đưa vào nhận dạng ngã
                                        Bitmap anhNguoiOnly = ImageService.CropImage(anhGoc, rec);

                                        if (anhNguoiOnly != null)
                                        {
                                            ImageService.SaveImage(anhNguoiOnly, fileAnh + "_Nga" + countanhluu.ToString() + ".jpg.jpg");
                                            //kiem tra nguoi giao nhau
                                            string diaChiAPI_KT = "http://" + AppState.configs.apiPoseIP + ":" + AppState.configs.apiPosePort.ToString();

                                            var client_KT = new RestSharp.RestClient(diaChiAPI_KT);

                                            client_KT.Timeout = 60000;
                                            var request_KT = new RestSharp.RestRequest
                                            {
                                                Resource = "/NhanDangPoseAI" + index.ToString(),
                                                Method = RestSharp.Method.POST
                                            };

                                            ThongTinRequestPose ttRequet_KT = new ThongTinRequestPose();
                                            ttRequet_KT.fileanhluu = fileAnh + "Nga" + countanhluu.ToString() + ".jpg.jpg";
                                            ttRequet_KT.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(anhNguoiOnly)); // Get Base64

                                            //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                                            ttRequet_KT.modexuly = 2;
                                            ttRequet_KT.key = AppState.configs.apiPoseKey;

                                            request_KT.AddJsonBody(ttRequet_KT);
                                            var response_KT = client_KT.Execute(request_KT);

                                            if (response_KT.StatusCode == System.Net.HttpStatusCode.OK)
                                            {
                                                string retStr_KT = response_KT.Content;
                                                if (retStr_KT != "" && retStr_KT.Length > 3)
                                                {
                                                    TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh_KT = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose_Nga>(retStr_KT);
                                                    List<PoseAI_Nga> listNgas = traLoiFull_AI_AnNinh_KT.listPoses;
                                                    if (listNgas != null && listNgas.Count > 0)
                                                    {
                                                        //xoa file trong danh sach cach day 60 giay
                                                        if (listDSCanhBaoNgas[index].Count > 0)
                                                        {
                                                            List<int> listIndexDeletes = new List<int>();
                                                            for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                                                            {
                                                                DSRecAnNinh dsRecAnNinh = listDSCanhBaoNgas[index][i];
                                                                if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBNgaLienTiep) <= DateTime.Now)
                                                                {
                                                                    listIndexDeletes.Add(i);
                                                                }
                                                            }
                                                            if (listIndexDeletes.Count > 0)
                                                            {
                                                                listIndexDeletes.Sort();
                                                                for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                                                                {
                                                                    listDSCanhBaoNgas[index].RemoveAt(listIndexDeletes[i]);
                                                                }
                                                            }
                                                        }

                                                        listFileCoDuLieu_Ngas.TryAdd(anhChupYeuCauNDNga, anhChupYeuCauNDNga);

                                                        List<Rectangle> listRecNgas = new List<Rectangle>();

                                                        listRecNgas.Add(rec);
                                                        Rectangle recNga = rec;
                                                        //luu tam vao du lieu
                                                        await XuLyNga(index, countanhluu, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh_KT, fileAnh, listNgas[0]);

                                                        countanhluu = countanhluu + 1;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong nhanDangNga_Nguoi_Only", ex);
            }
            finally
            {
                fallPendingFrames.TryRemove(anhChupYeuCauNDNga, out _);
            }
        }

        private async Task XuLyNga(int index, int countViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, List<Rectangle> listRecNgas, TraLoiFull_AI_Pose_Nga traLoiFull_AI_AnNinh, string fileAnhGoc, PoseAI_Nga poseChayAI)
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

                List<KetQuaKhuonMat> listKQViPhams = new List<KetQuaKhuonMat>();
                bool isXoaTam = false;
                string lyDoBoBienSo = "";
                //xử lý trùng lập toa do                
                if (listDSCanhBaoNgas[index].Count > 0)
                {
                    for (int i = 0; i < listDSCanhBaoNgas[index].Count; i++)
                    {
                        DSRecAnNinh tainanKoBienSo = listDSCanhBaoNgas[index][i];
                        if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                        {
                            lyDoBoBienSo = "recNga trung lap";
                            listDSCanhBaoNgas[index][i].EventDateTime = DateTime.Now;
                            isXoaTam = true;
                            break;
                        }
                    }
                }

                if (!isXoaTam && recGioiHan.Width > 0)
                {
                    if (recGioiHan.Contains(new Point(recCanhBao.X, recCanhBao.Y)) && recGioiHan.Contains(new Point(recCanhBao.X + recCanhBao.Width, recCanhBao.Y + recCanhBao.Height)))
                    {
                    }
                    else
                    {
                        isXoaTam = true;
                        lyDoBoBienSo += "ngoai vung giam sat";
                    }
                }

                if (hieuUngAIs.thuatToanNga == 1 && !isXoaTam)
                {
                    if (poseChayAI.countdoituong > 1)
                    {
                        isXoaTam = true;
                        lyDoBoBienSo += "thuật toán ngã = 1 và Count đối tượng > 1";
                    }
                    else
                    {
                        //kiểm tra theo toa do x_min_max y_min_max
                        if (2 * poseChayAI.min_toado_x < recCanhBao.Width && recCanhBao.Width < 2 * poseChayAI.max_toado_x && 2 * poseChayAI.min_toado_y < recCanhBao.Height && recCanhBao.Height < 2 * poseChayAI.max_toado_y)
                        {
                            //ok
                        }
                        else
                        {
                            isXoaTam = true;
                            lyDoBoBienSo += "lọc theo toa do x_min_max y_min_max";
                        }
                    }
                }

                if (!isXoaTam)
                {
                    //them mới vào danh sách
                    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    tainanKoBienSo.EventDateTime = eventDateTime;
                    tainanKoBienSo.RecAnNinh = recCanhBao;
                    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    listDSCanhBaoNgas[index].Add(tainanKoBienSo);
                }

                string fileAnhViPham = fileAnhGoc + "Nga" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = ImageService.NapAnhBanSao(fileAnhGoc);

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    canvas.DrawRectangles(penYellow, listRecNgas.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                ImageService.SaveImage(bmpNew, fileAnhViPham);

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
                viPham.NoiDungCanhBao = "Nga";
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.NoiDungCanhBao = "Nga";
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecNgas, Formatting.Indented);
                viPham.GocTrai = poseChayAI.goctrai;
                viPham.GocPhai = poseChayAI.gocphai;
                viPham.GocGioiHan = poseChayAI.gocgioihan;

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
                    { "point_code", hieuUngAIs.maSoDiemGS },
                    { "direction_code", hieuUngAIs.maSoHuongGS },
                    { "detect_confidence", viPham.Confidence },
                    { "ai_response_json", viPham.TraLoiFullAI },
                    { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                    { "rec_list_json", viPham.ListRecCanhBao },
                    { "left_angle", viPham.GocTrai },
                    { "right_angle", viPham.GocPhai },
                    { "limit_angle", viPham.GocGioiHan },
                    { "camera_name", tenCameras },
                    { "longitude", hieuUngAIs.kinhDo },
                    { "latitude", hieuUngAIs.viDo },
                };
                object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.InsertEvent(EventTypes.Fall, cols_commandString), (object)null);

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
                        { "point_code", hieuUngAIs.maSoDiemGS },
                        { "direction_code", hieuUngAIs.maSoHuongGS },
                        { "detect_confidence", viPham.Confidence },
                        { "ai_response_json", viPham.TraLoiFullAI },
                        { "monitoring_limit_area", viPham.VungGioiHanGiamSat },
                        { "rec_list_json", viPham.ListRecCanhBao },
                        { "left_angle", viPham.GocTrai },
                        { "right_angle", viPham.GocPhai },
                        { "limit_angle", viPham.GocGioiHan },
                        { "camera_name", tenCameras },
                        { "longitude", hieuUngAIs.kinhDo },
                        { "latitude", hieuUngAIs.viDo },
                    };

                    AppState.Database.Try(() => { AppState.configs.Repo.Events.InsertTemp(EventTypes.Fall, cols_commandTemp); return true; });

                    //ghi hình: chạy nền có chủ đích, không chặn việc đẩy sự kiện
#pragma warning disable CS4014 // Task.Run chạy nền có chủ đích, không chờ kết quả
                    Task.Run(() => GhiVideoCanhBao(viPham.FileAnh + ".mp4", eventDateTime));
#pragma warning restore CS4014

                    if (idEvent > 0 && !isXoaTam)
                    {
                        #region đẩy dữ liệu về máy chủ quản lý tập trung

                        #endregion

                        KetQuaObjectAI kqNga = new KetQuaObjectAI();
                        kqNga.IndexCam = currentCamera.ID;
                        kqNga.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqNga.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqNga.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqNga.ViDo = currentDiemGS.ViDo.ToString();
                        kqNga.IpMayXuLy = AppState.configs.ipMayTinh;
                        kqNga.EventDateTime = eventDateTime;
                        kqNga.IsDoiChieuOK = false;
                        kqNga.LoaiBaoCao = "nga";
                        kqNga.TenDoiTuong = "";
                        kqNga.FileAnhTrungKhop = "";
                        kqNga.FileAnh = fileAnhViPham;
                        if (File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqNga.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }
                        kqNga.PathImageAIObj = fileAnhViPham + ".jpg";
                        kqNga.PathImageToanCanh = fileAnhGoc;
                        kqNga.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqNga.LoiViPham = "nga";
                        kqNga.IdEvent = idEvent;
                        kqNga.RecSuKien = recCanhBao;

                        if (NhanDangNgaCompleteEvent != null)
                        {
                            NhanDangNgaCompleteEvent(this, kqNga);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong XuLyNga", ex);
            }
        }

        #endregion
    }
}
