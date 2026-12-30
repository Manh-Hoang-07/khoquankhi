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
using VexTile.ClipperLib;
using Microsoft.VisualBasic.Devices;
using Nest;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Rectangle = System.Drawing.Rectangle;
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
                            }
                            else if (hieuUngAIs.thuatToanVungCam == 1 || hieuUngAIs.thuatToanVungCam == 2)//vÃ¹ng chÃ¢n (bottom rec bao quanh giao vá»›i vÃ¹ng cáº¥m)
                            {
                                //rectange bottom giao vá»›i poligon vÃ¹ng cáº¥m

                                //2 Ä‘iá»ƒm Ä‘Ã¡y cá»§a recNguoi náº±m trong poligon vÃ¹ng cáº¥m
                                int x_left = recNguoi.X;
                                int x_right = recNguoi.X + recNguoi.Width;

                                int y_bottom = recNguoi.Y + recNguoi.Height;
                                if (IsPointInPolygon4(hieuUngAIs.polyVungCam, new PointF(x_left, y_bottom), new PointF(x_right, y_bottom)))
                                    isLuuTam = false;
                            }

                            //luu tam vao du lieu
                            XuLyVungCam2(fileAnhViPham, ngayGio, recNguoi, recGioiHan, traLoiFull_AI_AnNinh, fileAnh, listNguois[i], isLuuTam);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i nhanDangVungCam", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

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

                        if (check2Polygon(hieuUngAIs.polyRoiDi, recNguoi_crop))
                        {
                            isInPolygon = true;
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
                            //Push cáº£nh bÃ¡o
                            if (DateTime.UtcNow.Subtract(lastTimeCBRoiDi).TotalSeconds > hieuUngAIs.tgKhoaGiua2CBRoiDiLienTiep)
                            {
                                listFileCoDuLieu_RoiDis.TryAdd(fileAnh, fileAnh);
                                lastTimeCBRoiDi = DateTime.UtcNow;
                                XuLyRoiDi2(fileAnhViPham, lastTimeHasPeople, recGioiHan, lastRespone, fileAnh);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i nhanDangRoiDi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        private void XuLyRoiDi2(string fileAnhViPham, DateTime eventDateTime, Rectangle recGioiHan, TraLoiFull_AI_NguoiXe traLoiFull_AI_AnNinh, string fileAnhGoc)
        {
            try
            {
                Font font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold);
                Font font30 = new Font(FontFamily.GenericSansSerif, 30, FontStyle.Bold);
                Brush overlayBrush = new SolidBrush(Color.Red);
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                List<KetQuaObjectAI> listKQViPhams = new List<KetQuaObjectAI>();

                string lyDoBoBienSo = "";

                try
                {
                    // Láº¥y vÃ¹ng hÃ¬nh chá»¯ nháº­t bao quanh cÃ¡c Ä‘iá»ƒm
                    Rectangle recCanhBao = GetBoundingRectangle(hieuUngAIs.polyRoiDi);

                    using Bitmap bmpNew = ImageService.NapAnhBanSao(fileAnhGoc);
                    if (!File.Exists(fileAnhViPham + ".jpg"))
                    {
                        Bitmap bmpCropBienSo = ImageService.CropImage(bmpNew, recCanhBao);
                        using Bitmap cropOwner = ReferenceEquals(bmpCropBienSo, bmpNew) ? null : bmpCropBienSo;
                        if (bmpCropBienSo != null)
                            ImageService.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                    }

                    //luu áº£nh
                    using (var canvas = Graphics.FromImage(bmpNew))
                    {
                        canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                        canvas.DrawRectangle(penRed, recCanhBao);
                        canvas.Flush();
                    }

                    //save file
                    ImageService.SaveImage(bmpNew, fileAnhViPham);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i trong XuLyRoiDi2", ex);
                }

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// áº¢nh gá»‘c
                viPham.FileAnh = fileAnhViPham;// áº¢nh váº½ hÃ¬nh vi pháº¡m
                viPham.RecognizeTime = 0;
                viPham.XacNhanXoa = false;
                viPham.ThumbnailTime = "";
                viPham.LyDoXoaTam = lyDoBoBienSo;
                viPham.NoiDungCanhBao = "roidi";
                viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                viPham.NoiDungCanhBao = "roidi";
                viPham.TraLoiFullAI = Json.SerializeIndented(traLoiFull_AI_AnNinh);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;

                //lÆ°u SQL

                Int64 idEvent = 0;
                {
                    idEvent = Int64.Parse("0");

                    //luu thong tin vao bang temp

                    {
                        #region Ä‘áº©y dá»¯ liá»‡u vá» mÃ¡y chá»§ quáº£n lÃ½ táº­p trung

                        #endregion

                        KetQuaObjectAI kqRoiDi = new KetQuaObjectAI();
                        kqRoiDi.IndexCam = currentCamera.ID;
                        kqRoiDi.TenCam = tenCameras;
                        kqRoiDi.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqRoiDi.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqRoiDi.ViDo = currentDiemGS.ViDo.ToString();
                        kqRoiDi.IpMayXuLy = AppState.configs.ipMayTinh;
                        kqRoiDi.EventDateTime = eventDateTime;
                        kqRoiDi.IsDoiChieuOK = false;
                        kqRoiDi.RecCanhBao = Rectangle.Empty;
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
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i XuLyRoiDi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                c.AddPolygons(subj, PolyType.ptSubject);
                c.AddPolygons(clip, PolyType.ptClip);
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

                //xá»­ lÃ½ trÃ¹ng láº­p toa do                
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
                    //them má»›i vÃ o danh sÃ¡ch
                    DSRecAnNinh tainanKoBienSo = new DSRecAnNinh();
                    tainanKoBienSo.EventDateTime = eventDateTime;
                    tainanKoBienSo.RecAnNinh = recCanhBao;
                    tainanKoBienSo.RecAnNinh_morong = recTaiNan_morong;
                    tainanKoBienSo.TenCanhBao = "vungcam";
                    listDSCanhBaoVungCams.Add(tainanKoBienSo);
                }

                using (Bitmap bmpNew = ImageService.NapAnhBanSao(fileAnhGoc))
                {
                    if (!File.Exists(fileAnhViPham + ".jpg"))
                    {
                        Bitmap bmpCropBienSo = ImageService.CropImage(bmpNew, recCanhBao);
                        using Bitmap cropOwner = ReferenceEquals(bmpCropBienSo, bmpNew) ? null : bmpCropBienSo;
                        Rectangle recKM = new Rectangle(recCanhBao.X,  recCanhBao.Y, recCanhBao.Width, (int)(recCanhBao.Height * 0.2));
                        Bitmap bmpCropKM = ImageService.CropImage(bmpNew, recKM);
                        using Bitmap faceOwner = ReferenceEquals(bmpCropKM, bmpNew) || ReferenceEquals(bmpCropKM, bmpCropBienSo) ? null : bmpCropKM;
                        if (bmpCropBienSo != null)
                            ImageService.SaveImage(bmpCropBienSo, fileAnhViPham + ".jpg");
                        if (bmpCropKM != null)
                            ImageService.SaveImage(bmpCropKM, fileAnhViPham + "KM.jpg");
                    }

                    //luu áº£nh
                    using (var canvas = Graphics.FromImage(bmpNew))
                    {
                        canvas.DrawPolygon(penYellow, hieuUngAIs.polyVungCam.ToArray());
                        canvas.DrawRectangle(penRed, recCanhBao);
                        canvas.Flush();
                    }

                    //save file
                    ImageService.SaveImage(bmpNew, fileAnhViPham);
                }

                ViPhamAnNinh viPham = new ViPhamAnNinh();
                viPham.EventDateTime = eventDateTime;
                viPham.indexCamera = currentCamera.ID;
                viPham.FileAnhGoc = fileAnhGoc;// áº¢nh gá»‘c
                viPham.FileAnh = fileAnhViPham;// áº¢nh váº½ hÃ¬nh vi pháº¡m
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
                viPham.TraLoiFullAI = Json.SerializeIndented(traLoiFull_AI_AnNinh);
                viPham.VungGioiHanGiamSat = recGioiHan.X + ";" + recGioiHan.Y + ";" + recGioiHan.Width + ";" + recGioiHan.Height;

                //lÆ°u SQL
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
                    { "processing_ip", AppState.configs.ipMayTinh },
                    { "longitude", currentDiemGS.KinhDo.ToString() },
                    { "latitude", currentDiemGS.ViDo.ToString() },
                };
                object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.InsertEvent(EventTypes.RestrictedArea, cols_commandString), (object)null);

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
                        { "processing_ip", AppState.configs.ipMayTinh },
                        { "longitude", currentDiemGS.KinhDo.ToString() },
                        { "latitude", currentDiemGS.ViDo.ToString() },
                    };

                    AppState.Database.Try(() => { AppState.configs.Repo.Events.InsertTemp(EventTypes.RestrictedArea, cols_commandTemp); return true; });

                    if (idEvent > 0 && !isXoaTam)
                    {
                        #region Ä‘áº©y dá»¯ liá»‡u vá» mÃ¡y chá»§ quáº£n lÃ½ táº­p trung

                        #endregion

                        KetQuaObjectAI kqVungCam = new KetQuaObjectAI();
                        kqVungCam.IndexCam = currentCamera.ID;
                        kqVungCam.TenCam = tenCameras;
                        kqVungCam.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                        kqVungCam.KinhDo = currentDiemGS.KinhDo.ToString();
                        kqVungCam.ViDo = currentDiemGS.ViDo.ToString();
                        kqVungCam.IpMayXuLy = AppState.configs.ipMayTinh;
                        kqVungCam.EventDateTime = eventDateTime;
                        kqVungCam.IsDoiChieuOK = false;
                        kqVungCam.RecCanhBao = recCanhBao;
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
                        kqVungCam.DoTinCay = vuKhiChayAI.confident;
                        kqVungCam.RecSuKien = recCanhBao;

                        if(NhanDangVungCamCompleteEvent != null)
                        {
                            NhanDangVungCamCompleteEvent(this, kqVungCam);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i XuLyVungCam", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
