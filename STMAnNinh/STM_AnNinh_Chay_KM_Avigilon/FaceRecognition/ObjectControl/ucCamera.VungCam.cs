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
        #region Task xuly vung cam
        private void XuLyVungCam(string fileAnh, List<VuKhiChayAI> listNguois, TraLoiFull_AI_NguoiXe traLoiFull_AI_AnNinh, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                if (listNguois != null && listNguois.Count > 0)
                {
                    //xoa file trong danh sach cach day 60 giay
                    if (listDSCanhBaoVungCams.Count > 0)
                    {
                        List<int> listIndexDeletes = new List<int>();
                        for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                        {
                            DSRecAnNinh dsRecAnNinh = listDSCanhBaoVungCams[i];
                            if (dsRecAnNinh.EventDateTime.AddSeconds(hieuUngAIs.tgKhoaGiua2CBVungCamLienTiep) <= DateTime.Now)
                            {
                                listIndexDeletes.Add(i);
                            }
                        }
                        if (listIndexDeletes.Count > 0)
                        {
                            listIndexDeletes.Sort();
                            for (int i = listIndexDeletes.Count - 1; i >= 0; i--)
                            {
                                listDSCanhBaoVungCams.RemoveAt(listIndexDeletes[i]);
                            }
                        }
                    }

                    listFileCoDuLieu_VungCams.TryAdd(fileAnh, fileAnh);

                    int countViPham = 0;
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_crop))
                        {
                            countViPham++;
                            string fileAnhViPham = fileAnh + "VHVC" + countViPham.ToString() + ".jpg";
                            if (hieuUngAIs.thuatToanVungCam == 0)//nguoi giao voi polyVungCam
                            {
                                isLuuTam = false;
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 100)//su dung pose (khung xuong)
                            {
                                //Bitmap bmp = MainForm.configs.NapAnhBanSao(fileAnh);
                                //Bitmap bmp_crop = configs.CropImage(bmp, recNguoi);
                                //if (bmp_crop != null)
                                //{
                                //    string bmp_crop_string = Convert.ToBase64String(ByteUntils.GetByteArray(bmp_crop));
                                //    string diaChiAPI_BS = "http://" + MainForm.configs.apiPoseIP + ":" + MainForm.configs.apiPosePort.ToString();
                                //    var client_BS = new RestSharp.RestClient(diaChiAPI_BS);

                                //    client_BS.Timeout = 60000;
                                //    var request_BS = new RestSharp.RestRequest
                                //    {
                                //        Resource = "/NhanDangPoseAI" + index.ToString(),
                                //        Method = RestSharp.Method.POST
                                //    };
                                //    ThongTinRequestPose ttRequet_BS = new ThongTinRequestPose();
                                //    ttRequet_BS.fileanh = bmp_crop_string;
                                //    ttRequet_BS.fileanhluu = fileAnhViPham + ".jpg";
                                //    ttRequet_BS.modexuly = 0;
                                //    ttRequet_BS.key = configs.apiPoseKey;

                                //    request_BS.AddJsonBody(ttRequet_BS);

                                //    var responseGiaoThong = client_BS.Execute(request_BS);

                                //    if (responseGiaoThong.StatusCode == System.Net.HttpStatusCode.OK)
                                //    {
                                //        string retStr_BS = responseGiaoThong.Content;

                                //        if (!string.IsNullOrEmpty(retStr_BS) && retStr_BS.Length > 3)
                                //        {
                                //            TraLoiFull_AI_Pose traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_Pose>(retStr_BS);
                                //            List<PoseAI> listBSTraloi = traLoiFull_AI.listPoses;
                                //            for (int j = 0; j < listBSTraloi.Count; j++)
                                //            {
                                //                PoseAI poseAI = listBSTraloi[j];
                                //                //poseAI.left_ankle_x, poseAI.left_ankle_y)
                                //                //int deltaX = Math.Abs(poseAI.left_ankle_x - poseAI.right_ankle_x);
                                //                //int deltaY = Math.Abs(poseAI.left_ankle_y - poseAI.right_ankle_y);
                                //                //Rectangle rec_ankle = configs.GetRectangle(new Point(poseAI.left_ankle_x, poseAI.left_ankle_y), new Point(poseAI.right_ankle_x, poseAI.right_ankle_y));
                                //                //int x_ = (int)(rec_ankle.X - deltaX / 5);
                                //                //if (x_ < 0)
                                //                //    x_ = 0;
                                //                //int y_ = (int)(rec_ankle.Y - deltaY / 5);
                                //                //if (y_ < 0)
                                //                //    y_ = 0;

                                //                //Rectangle rec_ankle_check = new Rectangle(x_, y_, (int)(rec_ankle.Width + 2 * deltaX / 5), (int)(rec_ankle.Height + 2 * deltaY / 5));

                                //                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.left_ankle_x, poseAI.left_ankle_y)) || IsPointInPolygon4(hieuUngAIs.polyVungCam, new Point(poseAI.right_ankle_x, poseAI.right_ankle_y)))
                                //                {
                                //                    isLuuTam = false;
                                //                    break;
                                //                }
                                //            }
                                //        }

                                //    }

                                //}
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 1 || hieuUngAIs.thuatToanVungCam == 2)//vùng chân (bottom rec bao quanh giao với vùng cấm)
                            {
                                //rectange bottom giao với poligon vùng cấm
                                //int rec_x_kt = recNguoi.X + (int)(0.25 * recNguoi.Width);
                                //int rec_y_kt = recNguoi.Y + recNguoi.Height - 10;
                                //int rec_w_kt = (int)(0.5*recNguoi.Width);
                                //int rec_h_kt = 10;
                                //Rectangle recNguoi_kt = new Rectangle(rec_x_kt, rec_y_kt, rec_w_kt, rec_h_kt);
                                //if (check2Polygon(hieuUngAIs.polyVungCam, recNguoi_kt))
                                //    isLuuTam = false;

                                //2 điểm đáy của recNguoi nằm trong poligon vùng cấm
                                int x_left = recNguoi.X;
                                int x_right = recNguoi.X + recNguoi.Width;

                                int y_bottom = recNguoi.Y + recNguoi.Height;
                                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new PointF(x_left, y_bottom), new PointF(x_right, y_bottom)))
                                    isLuuTam = false;
                            }

                            //Rectangle recKhoiChay = new Rectangle(listKhoiChays[i].rec_x, listKhoiChays[i].rec_y, listKhoiChays[i].rec_w, listKhoiChays[i].rec_h);
                            //luu tam vao du lieu
                            XuLyVungCam2(fileAnhViPham, ngayGio, recNguoi, recGioiHan, traLoiFull_AI_AnNinh, fileAnh, listNguois[i], isLuuTam);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangVungCam: " + ex.ToString());
            }
        }

        bool isDaCBRoiDi = false;
        bool StateIn = false;
        DateTime lastTimeNoPeople = DateTime.MinValue;
        Rectangle LastPeopleInPolygon = Rectangle.Empty;
        string lastImageHasPeople = string.Empty;
        DateTime lastTimeHasPeople = DateTime.Now;
        TraLoiFull_AI_NguoiXe lastRespone = new TraLoiFull_AI_NguoiXe();
        private DateTime lastTimeCBRoiDi = DateTime.UtcNow;
        private void XuLyRoiDi(string fileAnh, List<VuKhiChayAI> listNguois, TraLoiFull_AI_NguoiXe traLoiFull_AI_AnNinh, Rectangle recGioiHan, DateTime ngayGio)
        {
            try
            {
                bool isInPolygon = false;
                if (listNguois != null && listNguois.Count > 0)
                {
                    for (int i = 0; i < listNguois.Count; i++)
                    {
                        Rectangle recNguoi = new Rectangle(listNguois[i].rec_x, listNguois[i].rec_y, listNguois[i].rec_w, listNguois[i].rec_h);
                        int rec_x_crop = listNguois[i].rec_x + listNguois[i].rec_w * 1 / 5;
                        int rec_y_crop = listNguois[i].rec_y + listNguois[i].rec_h * 1 / 5;
                        int rec_w_crop = listNguois[i].rec_w - listNguois[i].rec_w * 2 / 5;
                        int rec_h_crop = listNguois[i].rec_h - listNguois[i].rec_h * 2 / 5;

                        Rectangle recNguoi_crop = new Rectangle(rec_x_crop, rec_y_crop, rec_w_crop, rec_h_crop);
                        bool isLuuTam = true;

                        if (check2Polygon(hieuUngAIs.polyRoiDi, recNguoi_crop))
                        {
                            //Console.WriteLine("Dang co nguoi trong");
                            isInPolygon = true;
                            isDaCBRoiDi = false;
                            StateIn = true;
                            LastPeopleInPolygon = recNguoi_crop;
                            lastImageHasPeople = fileAnh;
                            lastTimeHasPeople = ngayGio;
                            lastRespone = traLoiFull_AI_AnNinh;
                            break;
                        }
                    }

                }
                if (!isInPolygon)
                {
                    Console.WriteLine("No one");
                    if (StateIn)
                    {
                        lastTimeNoPeople = DateTime.UtcNow;
                        StateIn = false;    
                    }
                    else
                    {
                        if (DateTime.UtcNow.Subtract(lastTimeNoPeople).TotalSeconds > 5)
                        {
                            string fileAnhViPham = fileAnh + "VHRD" + ".jpg";
                            //Push cảnh báo
                            if (DateTime.UtcNow.Subtract(lastTimeCBRoiDi).TotalSeconds > hieuUngAIs.tgKhoaGiua2CBRoiDiLienTiep)
                            {
                                listFileCoDuLieu_RoiDis.TryAdd(fileAnh, fileAnh);
                                isDaCBRoiDi = true;
                                lastTimeCBRoiDi = DateTime.UtcNow;
                                XuLyRoiDi2(fileAnhViPham, lastTimeHasPeople, recGioiHan, lastRespone, fileAnh);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", nhanDangRoiDi: " + ex.ToString());
            }
        }
        private void XuLyRoiDi2(string fileAnhViPham, DateTime eventDateTime, Rectangle recGioiHan, TraLoiFull_AI_NguoiXe traLoiFull_AI_AnNinh, string fileAnhGoc)
        {
            try
            {
                //int recTN_x = recCanhBao.X - recCanhBao.Width * 1 / 4;
                //if (recTN_x < 0)
                //    recTN_x = 0;
                //int recTN_y = recCanhBao.Y - recCanhBao.Height * 1 / 4;
                //if (recTN_y < 0)
                //    recTN_y = 0;
                //int recTN_w = recCanhBao.Width + recCanhBao.Width * 2 / 4;
                //int recTN_h = recCanhBao.Height + recCanhBao.Height * 2 / 4;
                //Rectangle recTaiNan_morong = new Rectangle(recTN_x, recTN_y, recTN_w, recTN_h);

                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //if (!isXoaTam)
                //{
                //    //them mới vào danh sách
                //    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                //    tainanKoBienSo.EventDateTime = eventDateTime;
                //    tainanKoBienSo.RecAnNinh = recCanhBao;
                //    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                //    tainanKoBienSo.TenCanhBao = "vungcam";
                //    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                //}

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                try
                {
                    // Lấy vùng hình chữ nhật bao quanh các điểm
                    Rectangle recCanhBao = GetBoundingRectangle(hieuUngAIs.polyRoiDi);

                    Bitmap bmpNew = MainForm.configs.NapAnhBanSao(fileAnhGoc);
                    if (!File.Exists(fileAnhViPham + ".jpg"))
                    {
                        Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                        if (bmpCropBienSo != null)
                            MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                    }

                    //luu ảnh
                    using (var canvas = Graphics.FromImage(bmpNew))
                    {
                        //canvas.DrawRectangle(penRed, recVungCam);
                        canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                        //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                        canvas.DrawRectangle(penRed, recCanhBao);
                        canvas.Flush();
                    }

                    //save file
                    MainForm.configs.SaveImage(bmpNew, fileAnhViPham);
                }
                catch (Exception ex)
                {
                    StaticPool.SaveToLogFile(ex.ToString());
                }
                

                

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = false;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                //viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "roidi";
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                //viPham.Confidence = 0.5f;
                viPham.NoiDungCanhBao = "roidi";
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

                //lưu SQL
                //string tenBang = "tbl_restricted_area_events";
                //string commandString = "insert into " + tenBang + " (EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values ('" +
                //                                                    viPham.EventDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + currentDiemGS.KinhDo.ToString() + "', '" + currentDiemGS.ViDo.ToString() + "')";
                //object ob = MainForm.configs.GetValue(commandString + ";SELECT SCOPE_IDENTITY()");

                Int64 idEvent = 0;
                //if (ob != null)
                {
                    idEvent = Int64.Parse("0");

                    //luu thong tin vao bang temp
                    //string commandTemp = "insert into tblEventTempVungCam (ID, EventDateTime, indexCamera, FileAnhGoc, FileAnh, RecognizeTime, XacNhanXoa, ThumbnailTime, LyDoXoaTam, ToaDoCanhBao, NoiDungCanhBao, MaSoDiemGS, MaSoHuongGS, Confidence, TraLoiFullAI, VungGioiHanGiamSat, ListRecCanhBao, ViTri, IPMayXuLy, KinhDo, ViDo) values (" + idEvent + ", '" + viPham.EventDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff") + "', " + viPham.indexCamera + ", N'" + viPham.FileAnhGoc + "', N'" + viPham.FileAnh + "', " + viPham.RecognizeTime + ", '" + viPham.XacNhanXoa + "', '" + viPham.ThumbnailTime + "', N'" + viPham.LyDoXoaTam + "', '" + viPham.ToaDoCanhBao + "', N'" + viPham.NoiDungCanhBao + "', " + hieuUngAIs.maSoDiemGS + ", " + hieuUngAIs.maSoHuongGS + ", " + viPham.Confidence + ", N'" + viPham.TraLoiFullAI + "', N'" + viPham.VungGioiHanGiamSat + "', N'" + viPham.ListRecCanhBao + "', N'" + tenCameras + "', '" + MainForm.configs.ipMayTinh + "', '" + currentDiemGS.KinhDo.ToString() + "', '" + currentDiemGS.ViDo.ToString() + "')";

                    //MainForm.configs.ExecuteCommand(commandTemp);

                    //if (idEvent > 0 && !isXoaTam)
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

                        KetQuaObjectAI kqRoiDi = new KetQuaObjectAI();
                        kqRoiDi.IndexCam = currentCamera.ID;
                        kqRoiDi.TenCam = tenCameras;
                        kqRoiDi.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqRoiDi.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqRoiDi.ViDo = currentDiemGS.ViDo.ToString();
                        kqRoiDi.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqRoiDi.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqRoiDi.IsDoiChieuOK = false;
                        kqRoiDi.RecCanhBao = Rectangle.Empty;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqRoiDi.LoaiBaoCao = "roi_di";
                        kqRoiDi.TenDoiTuong = "";
                        kqRoiDi.FileAnhTrungKhop = "";

                        kqRoiDi.FileAnh = fileAnhViPham;

                        kqRoiDi.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqRoiDi.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqRoiDi.PathImageToanCanh = fileAnhGoc;
                        kqRoiDi.PathImageToanCanhVeHinh = fileAnhViPham;

                        kqRoiDi.LoiViPham = "RoiDi";
                        kqRoiDi.IdEvent = idEvent;

                        if (NhanDangRoiDiCompleteEvent != null)
                        {
                            NhanDangRoiDiCompleteEvent(this, kqRoiDi);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyRoiDi error: " + ex.ToString());
            }
        }

        Rectangle GetBoundingRectangle(List<Point> points)
        {
            int minX = points.Min(p => p.X);
            int minY = points.Min(p => p.Y);
            int maxX = points.Max(p => p.X);
            int maxY = points.Max(p => p.Y);

            return new Rectangle(minX, minY, maxX - minX, maxY - minY);
        }

        #region check polygon
        public bool check2Polygon(List<Point> listPoint, Rectangle rec)
        {
            try
            {
                bool ketQua = false;
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(listPoint.Count));
                for (int i = 0; i < listPoint.Count; i++)
                {
                    subj[0].Add(new IntPoint(listPoint[i].X, listPoint[i].Y));
                }

                List<List<IntPoint>> clip = new List<List<IntPoint>>(1);
                clip.Add(new List<IntPoint>(4));
                clip[0].Add(new IntPoint(rec.X, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                clip[0].Add(new IntPoint(rec.X, rec.Y + rec.Height));

                List<List<IntPoint>> solution = new List<List<IntPoint>>();

                Clipper c = new Clipper();
                c.AddPaths(subj, PolyType.ptSubject, true);
                c.AddPaths(clip, PolyType.ptClip, true);
                c.Execute(ClipType.ctIntersection, solution, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                if (solution.Count != 0)
                {
                    ketQua = true;
                }
                return ketQua;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Determines if the given point is inside the polygon
        /// </summary>
        /// <param name="polygon">the vertices of polygon</param>
        /// <param name="testPoint">the given point</param>
        /// <returns>true if the point is inside the polygon; otherwise, false</returns>
        public bool IsPointInPolygon4(List<Point> polygon, PointF testPoint)
        {
            bool result = false;
            int j = polygon.Count() - 1;
            for (int i = 0; i < polygon.Count(); i++)
            {
                if (polygon[i].Y < testPoint.Y && polygon[j].Y >= testPoint.Y || polygon[j].Y < testPoint.Y && polygon[i].Y >= testPoint.Y)
                {
                    if (polygon[i].X + (testPoint.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint.X)
                    {
                        result = !result;
                    }
                }
                j = i;
            }
            return result;
        }
        public bool IsPointInPolygon4(List<Point> polygon, PointF testPoint1, PointF testPoint2)
        {
            bool result1 = false;
            bool result2 = false;

            int j = polygon.Count() - 1;
            for (int i = 0; i < polygon.Count(); i++)
            {
                if (polygon[i].Y < testPoint1.Y && polygon[j].Y >= testPoint1.Y || 
                    polygon[j].Y < testPoint1.Y && polygon[i].Y >= testPoint1.Y)
                {
                    if (polygon[i].X + (testPoint1.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint1.X)
                    {
                        result1 = !result1;
                    }
                }
                if (polygon[i].Y < testPoint2.Y && polygon[j].Y >= testPoint2.Y || 
                    polygon[j].Y < testPoint2.Y && polygon[i].Y >= testPoint2.Y)
                {
                    if (polygon[i].X + (testPoint2.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) * (polygon[j].X - polygon[i].X) < testPoint2.X)
                    {
                        result2 = !result2;
                    }
                }
                j = i;
            }

            if (result1 && result2)
                return true;
            else
                return false;
        }
        #endregion

        List<DSRecAnNinh> listDSCanhBaoVungCams = new List<DSRecAnNinh>();

        private void XuLyVungCam2(string fileAnhViPham, DateTime eventDateTime, Rectangle recCanhBao, Rectangle recGioiHan, TraLoiFull_AI_NguoiXe traLoiFull_AI_AnNinh, string fileAnhGoc, VuKhiChayAI vuKhiChayAI, bool isXoaTam)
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

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                //xử lý trùng lập toa do                
                if (listDSCanhBaoVungCams.Count > 0)
                {
                    for (int i = 0; i < listDSCanhBaoVungCams.Count; i++)
                    {
                        DSRecAnNinh tainanKoBienSo = listDSCanhBaoVungCams[i];

                        if (tainanKoBienSo.RecAnNinh_morong.Contains(recCanhBao) || recTaiNan_morong.Contains(tainanKoBienSo.RecAnNinh))
                        {
                            lyDoBoBienSo = "recAnNinh trung lap";
                            listDSCanhBaoVungCams[i].EventDateTime = DateTime.Now;
                            isXoaTam = true;
                            break;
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
                    tainanKoBienSo.TenCanhBao = "vungcam";
                    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                }

                //fileAnhViPham = fileAnhGoc + "VungCam" + countViPham.ToString() + ".jpg";

                Bitmap bmpNew = MainForm.configs.NapAnhBanSao(fileAnhGoc);
                if (!File.Exists(fileAnhViPham + ".jpg"))
                {
                    Bitmap bmpCropBienSo = MainForm.configs.CropImage(bmpNew, recCanhBao);
                    Rectangle recKM = new Rectangle(recCanhBao.X,  recCanhBao.Y, recCanhBao.Width, (int)(recCanhBao.Height * 0.2));
                    Bitmap bmpCropKM = MainForm.configs.CropImage(bmpNew, recKM);
                    if (bmpCropBienSo != null)
                        MainForm.configs.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                        MainForm.configs.SaveImage(bmpCropKM, fileAnhViPham + "KM.jpg");
                }

                //luu ảnh
                using (var canvas = Graphics.FromImage(bmpNew))
                {
                    //canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                    //canvas.DrawRectangles(penYellow, listRecTaiNans.ToArray());
                    canvas.DrawRectangle(penRed, recCanhBao);
                    canvas.Flush();
                }

                //save file
                MainForm.configs.SaveImage(bmpNew, fileAnhViPham);

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// Ảnh gốc
                viPham.FileAnh = fileAnhViPham;// Ảnh vẽ hình vi phạm
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = isXoaTam;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.ToaDoCanhBao = recCanhBao.X + ";" + recCanhBao.Y + ";" + recCanhBao.Width + ";" + recCanhBao.Height;
                viPham.NoiDungCanhBao = "vungcam";
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.Confidence = vuKhiChayAI.confident;
                viPham.NoiDungCanhBao = vuKhiChayAI.tennhan;
                viPham.TraLoiFullAI = JsonConvert.SerializeObject(traLoiFull_AI_AnNinh, Formatting.Indented);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;
                //viPham.ListRecCanhBao = JsonConvert.SerializeObject(listRecTaiNans, Formatting.Indented);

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
                    { "camera_name", tenCameras },
                    { "processing_ip", MainForm.configs.ipMayTinh },
                    { "longitude", currentDiemGS.KinhDo.ToString() },
                    { "latitude", currentDiemGS.ViDo.ToString() },
                };
                object ob = MainForm.configs.Try(() => (object)MainForm.configs.Repo.Events.InsertEvent(EventTypes.RestrictedArea, cols_commandString), (object)null);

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
                        { "camera_name", tenCameras },
                        { "processing_ip", MainForm.configs.ipMayTinh },
                        { "longitude", currentDiemGS.KinhDo.ToString() },
                        { "latitude", currentDiemGS.ViDo.ToString() },
                    };

                    MainForm.configs.Try(() => { MainForm.configs.Repo.Events.InsertTemp(EventTypes.RestrictedArea, cols_commandTemp); return true; });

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

                        KetQuaObjectAI kqVungCam = new KetQuaObjectAI();
                        kqVungCam.IndexCam = currentCamera.ID;
                        kqVungCam.TenCam = tenCameras;
                        kqVungCam.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqVungCam.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqVungCam.ViDo = currentDiemGS.ViDo.ToString();
                        kqVungCam.IpMayXuLy = MainForm.configs.ipMayTinh;
                        kqVungCam.EventDateTime = eventDateTime;
                        //kqKhuonMat.FaceImage = new Bitmap(kmtd.listAnhKM[i]);
                        kqVungCam.IsDoiChieuOK = false;
                        kqVungCam.RecCanhBao = recCanhBao;
                        //kqKhuonMat.IDEvent = idEvent;
                        kqVungCam.LoaiBaoCao = "vung_cam";
                        kqVungCam.TenDoiTuong = "";
                        kqVungCam.FileAnhTrungKhop = "";

                        kqVungCam.FileAnh = fileAnhViPham;

                        kqVungCam.PathImageAIObj = fileAnhViPham + ".jpg";
                        if (File.Exists(fileAnhViPham + ".jpg"))
                        {
                            kqVungCam.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                        }

                        kqVungCam.PathImageToanCanh = fileAnhGoc;
                        kqVungCam.PathImageToanCanhVeHinh = fileAnhViPham;
                        kqVungCam.PathImageToanCanh2 = fileAnhViPham + "KM.jpg";

                        kqVungCam.LoiViPham = "VungCam";
                        kqVungCam.IdEvent = idEvent;

                        if(NhanDangVungCamCompleteEvent != null)
                        {
                            NhanDangVungCamCompleteEvent(this, kqVungCam);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("CAM: " + currentCamera.ID + "-" + currentCamera.Name + ", XuLyVungCam error: " + ex.ToString());
            }
        }

        #endregion
    }
}
