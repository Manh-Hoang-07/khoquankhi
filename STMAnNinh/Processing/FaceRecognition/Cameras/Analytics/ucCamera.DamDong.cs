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
        #region Task xuly dam dong

        DateTime listLanCuoiDamDongs = DateTime.Now.AddMinutes(-10);

        private void XuLyDamDong(string fileAnhGoc, List<VuKhiChayAI> listObjectNguois, Rectangle recVungGiamSat, DateTime eventDateTime)
        {
            try
            {
                int soNguoiGioiHan = hieuUngAIs.soNguoiDamDong;

                List<Rectangle> listRecNguois = new List<Rectangle>();
                for (int i = 0; i < listObjectNguois.Count; i++)
                {
                    // Má»Ÿ rá»™ng kÃ­ch thÆ°á»›c so vá»›i thá»±c táº¿ ngÆ°á»i detect
                    int rec_x = listObjectNguois[i].rec_x - listObjectNguois[i].rec_w / 3;
                    if (rec_x < 0)
                    {
                        rec_x = 0;
                    }
                    int rec_y = listObjectNguois[i].rec_y - listObjectNguois[i].rec_h / 5;
                    if (rec_y < 0)
                    {
                        rec_y = 0;
                    }
                    int rec_w = listObjectNguois[i].rec_w + listObjectNguois[i].rec_w * 2 / 3;
                    int rec_h = listObjectNguois[i].rec_h + listObjectNguois[i].rec_h * 2 / 5;

                    Rectangle rec = new Rectangle(rec_x, rec_y, rec_w, rec_h);
                    listRecNguois.Add(rec);
                }

                List<Rectangle> listNguoiGiaoNhaus1 = new List<Rectangle>();
                KiemTraGiaoNhau(ref listNguoiGiaoNhaus1, ref listRecNguois, 0);

                List<Rectangle> listNguoiGiaoNhaus2 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus2, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus3 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus3, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus4 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus4, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus5 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus5, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus6 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus6, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus7 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus7, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus8 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus8, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus9 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus9, ref listRecNguois, 0);
                }

                List<Rectangle> listNguoiGiaoNhaus10 = new List<Rectangle>();
                if (listRecNguois.Count >= soNguoiGioiHan)
                {
                    KiemTraGiaoNhau(ref listNguoiGiaoNhaus10, ref listRecNguois, 0);
                }

                List<Rectangle> listRecCanhBaos = new List<Rectangle>();
                if (listNguoiGiaoNhaus1.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus1);
                if (listNguoiGiaoNhaus2.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus2);
                if (listNguoiGiaoNhaus3.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus3);
                if (listNguoiGiaoNhaus4.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus4);
                if (listNguoiGiaoNhaus5.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus5);
                if (listNguoiGiaoNhaus6.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus6);
                if (listNguoiGiaoNhaus7.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus7);
                if (listNguoiGiaoNhaus8.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus8);
                if (listNguoiGiaoNhaus9.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus9);
                if (listNguoiGiaoNhaus10.Count >= soNguoiGioiHan)
                    listRecCanhBaos.AddRange(listNguoiGiaoNhaus10);

                if (listRecCanhBaos.Count > 0)
                {
                    string fileAnhViPham = fileAnhGoc + "VHDD.jpg";
                    VeHinh(new Bitmap(fileAnhGoc), fileAnhViPham + ".jpg", recVungGiamSat, listRecCanhBaos.ToArray());

                    List<List<IntPoint>> solutionUnion = new List<List<IntPoint>>();
                    layListUnion(ref solutionUnion, listRecCanhBaos);
                    List<Point> points = new List<Point>();
                    for (int i = 0; i < solutionUnion[0].Count; i++)
                    {
                        points.Add(new Point((int)solutionUnion[0][i].X, (int)solutionUnion[0][i].Y));
                    }
                    VeHinh2(new Bitmap(fileAnhGoc), fileAnhViPham, recVungGiamSat, points.ToArray());

                    bool XacNhanXoa = false;
                    string LyDoXoaTam = "";
                    if (listLanCuoiDamDongs.AddSeconds(hieuUngAIs.tgKhoaGiua2CBDamDongLienTiep) <= eventDateTime)
                    {
                        XacNhanXoa = false;
                        listLanCuoiDamDongs = eventDateTime;
                    }
                    else
                    {
                        XacNhanXoa = true;
                        LyDoXoaTam = "Canh bao duoi 60 giay";
                    }

                    ViPhamAnNinh viPham = new ViPhamAnNinh();
                    viPham.EventDateTime = eventDateTime;
                    viPham.indexCamera = currentCamera.ID;
                    viPham.FileAnhGoc = fileAnhGoc;
                    viPham.FileAnh = fileAnhViPham;
                    viPham.RecognizeTime = 0;
                    viPham.XacNhanXoa = XacNhanXoa;
                    viPham.ThumbnailTime = "";
                    viPham.LyDoXoaTam = LyDoXoaTam;
                    viPham.ToaDoCanhBao = "";
                    viPham.NoiDungCanhBao = "";
                    viPham.MaSoDiemGS = hieuUngAIs.maSoDiemGS;
                    viPham.MaSoHuongGS = hieuUngAIs.maSoHuongGS;
                    viPham.Confidence = 0;
                    viPham.NoiDungCanhBao = "DamDong";
                    viPham.TraLoiFullAI = Json.SerializeIndented(listObjectNguois);
                    viPham.VungGioiHanGiamSat = recVungGiamSat.X + ";" + recVungGiamSat.Y + ";" + recVungGiamSat.Width + ";" + recVungGiamSat.Height;
                    viPham.SoNguoi = listObjectNguois.Count.ToString() + "/" + hieuUngAIs.soNguoiDamDong;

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
                        { "person_count", viPham.SoNguoi },
                        { "camera_name", tenCameras },
                        { "processing_ip", AppState.configs.ipMayTinh },
                        { "longitude", currentDiemGS.KinhDo.ToString() },
                        { "latitude", currentDiemGS.ViDo.ToString() },
                    };
                    object ob = AppState.Database.Try(() => (object)AppState.configs.Repo.Events.InsertEvent(EventTypes.Crowd, cols_commandString), (object)null);

                    Int64 idEvent = 0;
                    if (ob != null && !XacNhanXoa)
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
                            { "person_count", viPham.SoNguoi },
                            { "camera_name", tenCameras },
                            { "processing_ip", AppState.configs.ipMayTinh },
                            { "longitude", currentDiemGS.KinhDo.ToString() },
                            { "latitude", currentDiemGS.ViDo.ToString() },
                        };

                        AppState.Database.Try(() => { AppState.configs.Repo.Events.InsertTemp(EventTypes.Crowd, cols_commandTemp); return true; });

                        //ghi hÃ¬nh
                        Task.Run(() => GhiVideoCanhBao(viPham.FileAnh + ".mp4", eventDateTime));

                        if (idEvent > 0)
                        {
                            #region Ä‘áº©y dá»¯ liá»‡u vá» mÃ¡y chá»§ quáº£n lÃ½ táº­p trung

                            #endregion

                            KetQuaObjectAI kqDamDong = new KetQuaObjectAI();
                            kqDamDong.IndexCam = currentCamera.ID;
                            kqDamDong.TenCam = tenCameras;//currentCamera.TextOverlay;
                            kqDamDong.MaSoDiemGS = currentDiemGS.MaSoDiemGS;
                            kqDamDong.KinhDo = currentDiemGS.KinhDo.ToString();
                            kqDamDong.ViDo = currentDiemGS.ViDo.ToString();
                            kqDamDong.IpMayXuLy = AppState.configs.ipMayTinh;
                            kqDamDong.EventDateTime = eventDateTime;
                            kqDamDong.IsDoiChieuOK = false;
                            kqDamDong.LoaiBaoCao = "dam_dong";
                            kqDamDong.TenDoiTuong = "";
                            kqDamDong.FileAnhTrungKhop = "";
                            kqDamDong.FileAnh = fileAnhViPham;
                            if (File.Exists(fileAnhViPham + ".jpg"))
                            {
                                kqDamDong.PathImageAIObjBuffer = File.ReadAllBytes(fileAnhViPham + ".jpg");
                            }
                            kqDamDong.PathImageAIObj = fileAnhViPham + ".jpg";
                            kqDamDong.PathImageToanCanh = fileAnhGoc;
                            kqDamDong.PathImageToanCanhVeHinh = fileAnhViPham;
                            kqDamDong.LoiViPham = "DamDong";
                            kqDamDong.IdEvent = idEvent;
                            kqDamDong.SoNguoiAI = listObjectNguois.Count;

                            if (NhanDangDamDongCompleteEvent != null)
                            {
                                NhanDangDamDongCompleteEvent(this, kqDamDong);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i XuLyDamDong", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        
        private void KiemTraGiaoNhau(ref List<Rectangle> listID_RecNguoiCanhBao1, ref List<Rectangle> listRecNguois1, int index)
        {
            try
            {
                #region kiem tra giao nhau 1
                Rectangle rec1 = listRecNguois1[index];
                listID_RecNguoiCanhBao1.Add(rec1);

                List<IntPoint> listPoint = new List<IntPoint>();
                listPoint.Add(new IntPoint(rec1.X, rec1.Y));
                listPoint.Add(new IntPoint(rec1.X + rec1.Width, rec1.Y));
                listPoint.Add(new IntPoint(rec1.X + rec1.Width, rec1.Y + rec1.Height));
                listPoint.Add(new IntPoint(rec1.X, rec1.Y + rec1.Height));

                listRecNguois1.RemoveAt(0);
                bool isCoBreak = false;

                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);

                if (isCoBreak)
                {
                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                    if (isCoBreak)
                    {
                        xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                        if (isCoBreak)
                        {
                            xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                            if (isCoBreak)
                            {
                                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                if (isCoBreak)
                                {
                                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                    if (isCoBreak)
                                    {
                                        xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                        if (isCoBreak)
                                        {
                                            xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                            if (isCoBreak)
                                            {
                                                xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                                if (isCoBreak)
                                                {
                                                    xuLyGiaoNhau(ref listPoint, ref listRecNguois1, ref isCoBreak, ref listID_RecNguoiCanhBao1);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i KiemTraGiaoNhau", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        
        private void xuLyGiaoNhau(ref List<IntPoint> listPoint, ref List<Rectangle> listRecNguois, ref bool isCoBreak, ref List<Rectangle> listID_RecNguoiCanhBao)
        {
            try
            {
                if (listRecNguois.Count > 0)
                {
                    for (int i = 0; i < listRecNguois.Count; i++)
                    {
                        List<List<IntPoint>> solutionUnion = new List<List<IntPoint>>();
                        bool isCoGiaoNhau = false;
                        check2Polygon(listPoint, listRecNguois[i], ref solutionUnion, ref isCoGiaoNhau);
                        if (isCoGiaoNhau)
                        {
                            listID_RecNguoiCanhBao.Add(listRecNguois[i]);
                            listRecNguois.RemoveAt(i);
                            listPoint = solutionUnion[0];
                            isCoBreak = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i xuLyGiaoNhau", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
        
        public void check2Polygon(List<IntPoint> listPoint, Rectangle rec, ref List<List<IntPoint>> solutionUnion, ref bool isCoGiaoNhau)
        {
            try
            {
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(listPoint.Count));
                for (int i = 0; i < listPoint.Count; i++)
                {
                    subj[0].Add(listPoint[i]);
                }

                List<List<IntPoint>> clip = new List<List<IntPoint>>(1);
                clip.Add(new List<IntPoint>(4));
                clip[0].Add(new IntPoint(rec.X, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                clip[0].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                clip[0].Add(new IntPoint(rec.X, rec.Y + rec.Height));

                //DrawPolygons(subj, Color.FromArgb(0x16, 0, 0, 0xFF),

                List<List<IntPoint>> solution = new List<List<IntPoint>>();

                Clipper c = new Clipper();
                c.AddPolygons(subj, PolyType.ptSubject);
                c.AddPolygons(clip, PolyType.ptClip);
                c.Execute(ClipType.ctIntersection, solution, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                if (solution.Count != 0)
                {
                    isCoGiaoNhau = true;
                    Clipper c2 = new Clipper();
                    c2.AddPolygons(subj, PolyType.ptSubject);
                    c2.AddPolygons(clip, PolyType.ptClip);
                    c2.Execute(ClipType.ctUnion, solutionUnion, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i check2Polygon", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        public void layListUnion(ref List<List<IntPoint>> solutionUnion, List<Rectangle> rectangles)
        {
            try
            {
                List<List<IntPoint>> subj = new List<List<IntPoint>>(1);
                subj.Add(new List<IntPoint>(4));

                subj[0].Add(new IntPoint(rectangles[0].X, rectangles[0].Y));
                subj[0].Add(new IntPoint(rectangles[0].X + rectangles[0].Width, rectangles[0].Y));
                subj[0].Add(new IntPoint(rectangles[0].X + rectangles[0].Width, rectangles[0].Y + rectangles[0].Height));
                subj[0].Add(new IntPoint(rectangles[0].X, rectangles[0].Y + rectangles[0].Height));

                List<List<IntPoint>> clip = new List<List<IntPoint>>(rectangles.Count - 1);
                for (int i = 1; i < rectangles.Count; i++)
                {
                    Rectangle rec = rectangles[i];
                    clip.Add(new List<IntPoint>(4));
                    clip[i - 1].Add(new IntPoint(rec.X, rec.Y));
                    clip[i - 1].Add(new IntPoint(rec.X + rec.Width, rec.Y));
                    clip[i - 1].Add(new IntPoint(rec.X + rec.Width, rec.Y + rec.Height));
                    clip[i - 1].Add(new IntPoint(rec.X, rec.Y + rec.Height));
                }

                //DrawPolygons(subj, Color.FromArgb(0x16, 0, 0, 0xFF),

                Clipper c2 = new Clipper();
                c2.AddPolygons(subj, PolyType.ptSubject);
                c2.AddPolygons(clip, PolyType.ptClip);
                c2.Execute(ClipType.ctUnion, solutionUnion, PolyFillType.pftNonZero, PolyFillType.pftNonZero);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i layListUnion", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        private void VeHinh(Bitmap image, string fileAnh, Rectangle recVungCam, Rectangle[] listRecs)
        {
            try
            {
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                using (var canvas = Graphics.FromImage(image))
                {
                    //váº½ vÃ¹ng cáº¥m
                    canvas.DrawRectangle(penRed, recVungCam);
                    canvas.DrawRectangles(penYellow, listRecs);
                    canvas.Flush();
                }

                ImageService.SaveImage(image, fileAnh);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i VeHinh", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }
       
        private void VeHinh2(Bitmap image, string fileAnh, Rectangle recVungCam, Point[] listPoints)
        {
            try
            {
                Pen penRed = new Pen(Color.Red, 5);
                Pen penYellow = new Pen(Color.Yellow, 5);

                using (var canvas = Graphics.FromImage(image))
                {
                    // nhÆ° cÃ¡c cáº£nh bÃ¡o khÃ¡c: vÃ¹ng giÃ¡m sÃ¡t mÃ u vÃ ng, Ä‘á»‘i tÆ°á»£ng bá»‹ cáº£nh bÃ¡o khoanh Ä‘á» (áº£nh nÃ y gá»­i kÃ¨m thÃ´ng bÃ¡o)
                    canvas.DrawRectangle(penYellow, recVungCam);
                    canvas.DrawPolygon(penRed, listPoints);
                    canvas.Flush();
                }

                ImageService.SaveImage(image, fileAnh);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i VeHinh2", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
