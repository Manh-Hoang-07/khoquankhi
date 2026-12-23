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
using STM_AnNinh.Models.AI;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Task nhan dang AI nguoi
        private int numOfHeadTask = 0;
        private void NhanDangAINguoi(bool isCoChupAnhVungCam, bool isCoChupAnhDD, bool isCoChupAnhRoiDi, string anhChupYeuCauNDNguoi, DateTime ngayGio, Rectangle recGioiHan, bool canDeleteFrame)
        {
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                Interlocked.Increment(ref numOfHeadTask);

                AppLog.Add(LogType.Debug, LogModule.AI, "start NDNGUOI", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });

                #region send request to AI SERVER
                string diaChiAPI = "http://" + AppState.configs.apiHeadIP + ":" + AppState.configs.apiHeadPort.ToString();
                var client = new RestSharp.RestClient(diaChiAPI);
                client.Timeout = 5000;

                var request = new RestSharp.RestRequest
                {
                    Resource = "/NhanDangNguoiXeAI",
                    Method = RestSharp.Method.POST
                };

                ThongTinRequestVuKhiChay ttRequet = new ThongTinRequestVuKhiChay();
                ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiHeadIP, anhChupYeuCauNDNguoi);

                ttRequet.rec_gh_x = recGioiHan.X;
                ttRequet.rec_gh_y = recGioiHan.Y;
                ttRequet.rec_gh_w = recGioiHan.Width;
                ttRequet.rec_gh_h = recGioiHan.Height;
                ttRequet.plate_w_min = currentCamera.MinPlateWidth;
                ttRequet.plate_w_max = currentCamera.MaxPlateWidth;
                ttRequet.plate_h_min = currentCamera.MinPlateHeight;
                ttRequet.plate_h_max = currentCamera.MaxPlateHeight;
                //modexuly : 0-head + nguoi, 1-Head only, 2-Nguoi only, 3-ColorAI only
                ttRequet.modexuly = 0; /*Sử dụng mô hình người của YOLO để nhận dạng*/
                ttRequet.key = AppState.configs.apiHeadKey;

                request.AddJsonBody(ttRequet);
                var response = client.Execute(request);
                #endregion

                stopwatch.Stop();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string retStr = response.Content;
                    if (retStr != "" && retStr.Length > 3)
                    {
                        TraLoiFull_AI_NguoiXe traLoiFull_AI_NguoiXe = JsonConvert.DeserializeObject<TraLoiFull_AI_NguoiXe>(retStr);

                        if (traLoiFull_AI_NguoiXe.message == "ok")
                        {
                            List<VuKhiChayAI> listNguoiXes = traLoiFull_AI_NguoiXe.ketquaNDNguoiXe;
                            List<VuKhiChayAI> listNguois = new List<VuKhiChayAI>();
                            for (int i = 0; i < listNguoiXes.Count; i++)
                            {
                                if (listNguoiXes[i].tennhan == "person")
                                {
                                    listNguois.Add(listNguoiXes[i]);
                                }
                            }
                            if (isCoChupAnhDD)
                            {
                                if (listNguois != null && listNguois.Count > hieuUngAIs.soNguoiDamDong)
                                {
                                    listFileCoDuLieu_DamDongs.TryAdd(anhChupYeuCauNDNguoi, anhChupYeuCauNDNguoi);

                                    Task.Run(() => XuLyDamDong(anhChupYeuCauNDNguoi, listNguois, recGioiHan, ngayGio));
                                }
                            }
                            if (isCoChupAnhVungCam)
                            {
                                if (listNguois != null && listNguois.Count > 0)
                                {
                                    Task.Run(() => XuLyVungCam(anhChupYeuCauNDNguoi, listNguois, traLoiFull_AI_NguoiXe, recGioiHan, ngayGio));
                                }
                                else
                                {
                                    // cảnh báo rời đi vẽ trên chính khung hình không có người, XuLyRoiDi bên dưới còn cần ảnh
                                    if (canDeleteFrame && !isCoChupAnhRoiDi)
                                        XoaFileAnToan(anhChupYeuCauNDNguoi);
                                }
                            }

                            if (isCoChupAnhRoiDi)
                            {
                                Task.Run(() => XuLyRoiDi(anhChupYeuCauNDNguoi, listNguois, traLoiFull_AI_NguoiXe, recGioiHan, ngayGio));
                            }
                        }
                        else
                        {
                            if (canDeleteFrame)
                                XoaFileAnToan(anhChupYeuCauNDNguoi);
                        }
                    }
                    else
                    {
                        if (canDeleteFrame)
                            XoaFileAnToan(anhChupYeuCauNDNguoi);
                    }
                }
                else
                {
                    if (canDeleteFrame)
                        XoaFileAnToan(anhChupYeuCauNDNguoi);
                }

                AppLog.Add(LogType.Debug, LogModule.AI, "end NDNGUOI", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name, ngayGio = ngayGio.ToString("dd/MM/yyyy HH:mm:ss.fff") });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi nhanDangAINguoi", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
            finally
            {
                Interlocked.Decrement(ref numOfHeadTask);
            }
        }
        #endregion
    }
}
