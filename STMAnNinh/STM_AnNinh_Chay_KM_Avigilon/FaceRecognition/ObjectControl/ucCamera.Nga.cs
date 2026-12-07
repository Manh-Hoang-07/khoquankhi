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
        #region xuly Nga
        List<DSRecAnNinh>[] listDSCanhBaoNgas = new List<DSRecAnNinh>[] { new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>(), new List<DSRecAnNinh>() };

        private async Task nhanDangNga(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                //KhuonMatTuDong kmtd = new KhuonMatTuDong();

                //kmtd.index = index;
                //kmtd.ngayGio = bienSoInfor.ngayGio;
                //kmtd.cameraidTruyenveView100 = configs.cameras[index].ID;
                string fileAnh = anhChupYeuCauNDNga;
                //kmtd.fileAnhAI = fileAnh;

                string diaChiAPI = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangPoseAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestPose ttRequet = new ThongTinRequestPose();
                //if (configs.isSuDungAnhBitmap)
                //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                //else
                //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                ttRequet.fileanh = fileAnh;
                ttRequet.fileanhluu = fileAnh;
                //ttRequet.rec_gh_x = recGioiHan.X;
                //ttRequet.rec_gh_y = recGioiHan.Y;
                //ttRequet.rec_gh_w = recGioiHan.Width;
                //ttRequet.rec_gh_h = recGioiHan.Height;
                //ttRequet.plate_w_min = configs.cameras[index].MinPlateWidth;
                //ttRequet.plate_w_max = configs.cameras[index].MaxPlateWidth;
                //ttRequet.plate_h_min = configs.cameras[index].MinPlateHeight;
                //ttRequet.plate_h_max = configs.cameras[index].MaxPlateHeight;
                //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                ttRequet.modexuly = 1;
                ttRequet.key = MainForm.configs.apiPoseKey;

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
                                XuLyNga(index, countViPham, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh, fileAnh, listNgas[i]);

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }
        private async Task nhanDangNga_Nguoi_Only(string anhChupYeuCauNDNga, DateTime ngayGio, Rectangle recGioiHan)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                int index = 0;

                //KhuonMatTuDong kmtd = new KhuonMatTuDong();

                //kmtd.index = index;
                //kmtd.ngayGio = bienSoInfor.ngayGio;
                //kmtd.cameraidTruyenveView100 = configs.cameras[index].ID;
                string fileAnh = anhChupYeuCauNDNga;
                //kmtd.fileAnhAI = fileAnh;

                string diaChiAPI = "http://" + MainForm.configs.apiHeadIP + ":" + MainForm.configs.apiHeadPort.ToString();

                var client = new RestSharp.RestClient(diaChiAPI);

                client.Timeout = 60000;
                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangHeadNguoiColorAI" + index.ToString(),
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestVuKhiChay ttRequet = new ThongTinRequestVuKhiChay();
                //if (configs.isSuDungAnhBitmap)
                //    ttRequet.fileanh = Convert.ToBase64String(ByteUntils.GetByteArray(lprInfo.vehicleImage)); // Get Base64
                //else
                //    ttRequet.fileanh = lprInfo.vehicleImagePath;
                ttRequet.fileanh = fileAnh;

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                //ttRequet.plate_w_min = configs.cameras[index].MinPlateWidth;
                //ttRequet.plate_w_max = configs.cameras[index].MaxPlateWidth;
                //ttRequet.plate_h_min = configs.cameras[index].MinPlateHeight;
                //ttRequet.plate_h_max = configs.cameras[index].MaxPlateHeight;
                //modexuly : 0-head + nguoi, 1-Head only, 2-Nguoi only, 3-ColorAI only
                ttRequet.modexuly = 2;
                ttRequet.key = MainForm.configs.apiHeadKey;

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
                            Bitmap anhGoc = MainForm.configs.NapAnhBanSao(fileAnh);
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
                                        Bitmap anhNguoiOnly = MainForm.configs.CropImage(anhGoc, rec);

                                        if (anhNguoiOnly != null)
                                        {
                                            MainForm.configs.SaveImage(anhNguoiOnly, fileAnh + "_Nga" + countanhluu.ToString() + ".jpg.jpg");
                                            //kiem tra nguoi giao nhau
                                            string diaChiAPI_KT = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();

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
                                                                                                                                 // ttRequet_KT.fileanh = fileAnh + "_Nga" + countanhluu.ToString() + ".jpg.jpg";

                                            //modexuly : 0 - pose dung cho vung cam, 1 - phat hien nguoi nga/nam (trên ảnh lớn), 2- phát hiện ngã/nằm sử dụng ảnh người only đã crop
                                            ttRequet_KT.modexuly = 2;
                                            ttRequet_KT.key = MainForm.configs.apiPoseKey;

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
                                                        XuLyNga(index, countanhluu, ngayGio, recNga, recGioiHan, listRecNgas, traLoiFull_AI_AnNinh_KT, fileAnh, listNgas[0]);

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
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        //List<ChoCopyVideo> listChoCopyFileVideos = new List<ChoCopyVideo>();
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
                    //tainanKoBienSo.TenCanhBao = vuKhiChayAI.tennhan;
                    listDSCanhBaoNgas[index].Add(tainanKoBienSo);
                }

                string fileAnhViPham = fileAnhGoc + "Nga" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = MainForm.configs.NapAnhBanSao(fileAnhGoc);
                //Bitmap bmpCropBienSo = configs.CropImage(bmpNew, recCanhBao);
                //if (bmpCropBienSo != null)
                //    configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    //canvas.DrawPolygon(penRed, listPointVungCam.ToArray());
                    canvas.DrawRectangles(penYellow, listRecNgas.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = index;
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
                //viPham.Confidence = vuKhiChayAI.confident;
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
                object ob = MainForm.configs.Try(() => (object)MainForm.configs.Repo.Events.InsertEvent(EventTypes.Fall, cols_commandString), (object)null);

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

                    MainForm.configs.Try(() => { MainForm.configs.Repo.Events.InsertTemp(EventTypes.Fall, cols_commandTemp); return true; });

                    //ghi hình
                    Task.Run(() => MainForm.configs.ghiHinhFileMp4(hieuUngAIs.linkGhiHinh, viPham.FileAnh + ".mp4"));

                    if (idEvent > 0 && !isXoaTam)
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

                        KetQuaObjectAI kqNga = new KetQuaObjectAI();
                        kqNga.IndexCam = currentCamera.ID;
                        kqNga.TenCam = tenCameras;//currentCamera.TextOverlay;
                        kqNga.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqNga.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqNga.ViDo = currentDiemGS.ViDo.ToString();
                        kqNga.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqNga.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqNga.IsDoiChieuOK = false;
                        //kqKhuonMat.recCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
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

                        if (NhanDangNgaCompleteEvent != null)
                        {
                            NhanDangNgaCompleteEvent(this, kqNga);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
        }

        #endregion
    }
}
