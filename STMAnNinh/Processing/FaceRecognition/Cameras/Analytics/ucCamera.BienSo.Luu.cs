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
using STM_AnNinh.Core;
using STM_AnNinh.Models.AI;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Plates;
using STM_AnNinh.Core.Storage;
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region LÆ°u biá»ƒn sá»‘ (hÃ ng Ä‘á»£i, mÃ u xe, ElasticSearch, sá»± kiá»‡n)
        // Cá» 0/1: 1 nghÄ©a lÃ  SaveBSDatabaseWorker Ä‘ang cháº¡y (hoáº·c Ä‘Ã£ claim lÆ°á»£t cháº¡y). Thay cho timer 50 ms
        // cÅ©: worker chá»‰ Ä‘Æ°á»£c kÃ­ch hoáº¡t khi cÃ³ item enqueue, vÃ  Ä‘Æ°á»£c kÃ­ch hoáº¡t láº¡i á»Ÿ RunWorkerCompleted
        // náº¿u hÃ ng Ä‘á»£i cÃ²n item. Cá» claim Ä‘Ã³ng khe race giá»¯a IsBusy chuyá»ƒn tráº¡ng thÃ¡i vÃ  enqueue má»›i tá»›i.
        private int saveBSWorkerDangChay;

        /// <summary>Khá»Ÿi Ä‘á»™ng SaveBSDatabaseWorker náº¿u hÃ ng Ä‘á»£i khÃ´ng rá»—ng vÃ  worker chÆ°a cháº¡y. An toÃ n gá»i tá»« nhiá»u luá»“ng.</summary>
        private void KichHoatLuuBienSo()
        {
            if (hangDoiLuuES.IsEmpty) return;
            if (Interlocked.CompareExchange(ref saveBSWorkerDangChay, 1, 0) != 0) return;
            try
            {
                if (!SaveBSDatabaseWorker.IsBusy)
                {
                    SaveBSDatabaseWorker.RunWorkerAsync();
                    return;
                }
            }
            catch (InvalidOperationException)
            {
                // Worker vá»«a káº¿t thÃºc vÃ  RunWorkerCompleted chÆ°a ká»‹p reset cá»; handler Ä‘Ã³ sáº½ kÃ­ch hoáº¡t láº¡i.
            }
            // IsBusy cÃ²n true: worker Ä‘ang cháº¡y, nÃ³ sáº½ Ä‘á»c háº¿t hÃ ng Ä‘á»£i trong má»™t lÆ°á»£t; hoáº·c
            // RunWorkerCompleted Ä‘ang Ä‘áº¿n, nÃ³ sáº½ kÃ­ch hoáº¡t láº¡i. Tháº£ cá» Ä‘á»ƒ láº§n enqueue sau thá»­ láº¡i.
            Interlocked.Exchange(ref saveBSWorkerDangChay, 0);
        }

        private void SaveBSDatabaseWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Interlocked.Exchange(ref saveBSWorkerDangChay, 0);
            if (!prepareToStop && !hangDoiLuuES.IsEmpty)
                KichHoatLuuBienSo();
        }

        private void SaveBSDatabaseWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            // xá»­ lÃ½ háº¿t hÃ ng Ä‘á»£i trong má»™t lÆ°á»£t, dá»«ng giá»¯a chá»«ng náº¿u camera Ä‘ang táº¯t
            ObjectBS_ElasticSearch objectLuuES = null;
            while (!worker.CancellationPending && !prepareToStop && hangDoiLuuES.TryDequeue(out objectLuuES))
            {
                try
                {
                    XuLyThongTinBS(objectLuuES);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i SaveBSDatabaseWorker", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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

                    #region Äá»c cÃ¡c giÃ¡ trá»‹ tá»« Object ra
                    BienSoLuuES bsLuuES = new BienSoLuuES();
                    bsLuuES.CamID = objectLuuES.CamID;
                    bsLuuES.EventDateTime = ngayGio.ToString("yyyy-MM-dd") + "T" + ngayGio.ToString("HH:mm:ss.fffffff") + "+07:00";
                    bsLuuES.PlateNumber = objectLuuES.plateNumber;

                    bsLuuES.VehicleTypeByAI = objectLuuES.VehicleTypeByAI; //LoaiXeOto = "";
                    bsLuuES.VehicleType = objectLuuES.VehicleType;

                    bsLuuES.MauBien = objectLuuES.mauBien;
                    bsLuuES.MauXe = objectLuuES.mauXe;
                    bsLuuES.DauXeDuoiXe = objectLuuES.dauduoi;

                    bsLuuES.LogoXe = 0;     // chÆ°a cÃ³
                    bsLuuES.TocDoXe = 0;    // chÆ°a cÃ³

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
                    bsLuuES.IsDoiChieuThanhCong = false; // Kiá»ƒm tra cÃ³ trong danh sÃ¡ch ÄEN / VIP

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

                    bsLuuES.IPMay = AppState.configs.ipMayTinh;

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

                    #region Kiá»ƒm tra biá»ƒn sá»‘ Ä‘en, biá»ƒn sá»‘ Ä‘áº·c biá»‡t
                    if (bsLuuES.PlateNumber != "" && VehicleService.vehicles.Count > 0)
                    {
                        foreach (Vehicle vehicleCheck in VehicleService.vehicles)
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

                                break;
                            }
                        }
                    }
                    #endregion

                    #region Check biá»ƒn sá»‘ lÆ°u
                    bool isLuuBienSo = false;

                    if (bsLuuES.PlateNumber == "")
                    {
                        // KhÃ´ng lÆ°u biá»ƒn sá»‘ rá»—ng
                        isLuuBienSo = true;
                        bsLuuES.XacNhanXoa = false;
                        bsLuuES.LyDoBoBienSo = "bien so khong co";
                        bsLuuES.IsDungDinhDangBS = false;
                    }
                    else if (bsLuuES.PlateNumber.Length < 3)
                    {
                        // KhÃ´ng lÆ°u biá»ƒn sá»‘ chá»‰ cÃ³ 1, 2 kÃ½ tá»±
                        isLuuBienSo = true;
                        bsLuuES.XacNhanXoa = false;
                        bsLuuES.LyDoBoBienSo = "bien so co do dai < 3";
                        bsLuuES.IsDungDinhDangBS = false;
                    }
                    else
                    {
                        string vehicleCheckByFormatLicensePlate = PlateFormat.GetVehicleType(bsLuuES.PlateNumber);
                        bool isDungFormat_BienSo = false;

                        if ((DanhSachBienSoOkGanNhat.Count > 0) && (DanhSachBienSoOkGanNhat.ContainsKey(bsLuuES.PlateNumber)))
                        {
                            // Xe cÃ³ trong danh sÃ¡ch xe gáº§n nháº¥t => lÆ°u xÃ³a táº¡m
                            isLuuBienSo = true;
                            bsLuuES.XacNhanXoa = true;
                            bsLuuES.LyDoBoBienSo = "biá»ƒn xe láº­p láº¡i";
                            //cap nhat ngay giá» má»›i vÃ o biá»ƒn sá»‘
                            DanhSachBienSoOkGanNhat[bsLuuES.PlateNumber] = DateTime.Now;
                        }
                        else
                        {
                            // Danh sÃ¡ch xe gáº§n nháº¥t chÆ°a cÃ³ gÃ¬ hoáº·c xe khÃ´ng cÃ³ trong danh sÃ¡ch xe gáº§n nháº¥t thÃ¬ thÃªm xe vÃ o danh sÃ¡ch
                            DanhSachBienSoOkGanNhat.TryAdd(bsLuuES.PlateNumber, DateTime.Now);

                            if (vehicleCheckByFormatLicensePlate == "")
                            {
                                // náº¿u khÃ´ng Ä‘Ãºng format biá»ƒn sá»‘ => lÆ°u xÃ³a táº¡m
                                isLuuBienSo = true;
                                bsLuuES.XacNhanXoa = false;
                                bsLuuES.LyDoBoBienSo = "sai Ä‘á»‹nh dáº¡ng biá»ƒn sá»‘";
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
                                        // náº¿u AI khÃ´ng xÃ¡c Ä‘á»‹nh Ä‘Æ°á»£c loáº¡i xe thÃ¬ 
                                        // coi lÃ  Ä‘Ãºng format biá»ƒn sá»‘ => lÆ°u chÃ­nh thá»©c
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else if (bsLuuES.VehicleTypeByAI == "motor" && vehicleCheckByFormatLicensePlate.Contains("motor"))
                                    {
                                        // náº¿u AI xÃ¡c Ä‘á»‹nh lÃ  motor vÃ  check Ä‘á»‹nh dáº¡ng biá»ƒn sá»‘ cÃ³ chá»©a 'motor'
                                        // thÃ¬ Ä‘Ãºng Ä‘á»‹nh dáº¡ng xe mÃ¡y
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else if ((bsLuuES.VehicleTypeByAI == "car" || bsLuuES.VehicleTypeByAI == "truck" || bsLuuES.VehicleTypeByAI == "bus")
                                              && vehicleCheckByFormatLicensePlate.Contains("car"))
                                    {
                                        // náº¿u AI xÃ¡c Ä‘á»‹nh lÃ  car, truck,  bus vÃ  check Ä‘á»‹nh dáº¡ng biá»ƒn sá»‘ cÃ³ chá»©a 'car'
                                        // thÃ¬ Ä‘Ãºng Ä‘á»‹nh dáº¡ng Ã´ tÃ´
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "";
                                        isDungFormat_BienSo = true;
                                    }
                                    else
                                    {
                                        // náº¿u Ä‘Ãºng format biá»ƒn sá»‘ => lÆ°u chÃ­nh thá»©c
                                        isLuuBienSo = true;
                                        bsLuuES.XacNhanXoa = false;
                                        bsLuuES.LyDoBoBienSo = "Ä‘Ãºng Ä‘á»‹nh dáº¡ng biá»ƒn sá»‘, nhÆ°ng khÃ´ng khá»›p vá»›i loáº¡i phÆ°Æ¡ng tiá»‡n";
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
                        }
                        string idElasticBienSo = "";
                        LuuBienSoVaoElasticSearch(bsLuuES, ref idElasticBienSo, ngayGio);

                        if (string.IsNullOrWhiteSpace(idElasticBienSo))
                            AppLog.Add(LogType.Error, LogModule.AI, "ChÆ°a cÃ³ ID ES cho sá»± kiá»‡n biá»ƒn sá»‘", data: new { cameraId = currentCamera.ID });
                        else
                            TaoEventRaMainForm(objectLuuES.chiTietJsonBienSoAI, bsLuuES, idElasticBienSo, ngayGio);
                        XepThongBaoBienSo(bsLuuES, ngayGio);
                    }
                }
                else
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "LuuThongTinBS error: objectLuuSQL is NULL", data: new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i LuuThongTinBS", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();
                    ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiBienSoIP, pathAnhLoaiXe);

                    ttRequet.modexuly = 4;

                    var responseMauXe = STM_AnNinh.Integration.Api.AiHttp.PostJson("http://" + AppState.configs.apiBienSoIP + ":" + AppState.configs.apiBienSoPort.ToString(), "/NhanDangBienSoAI" + (apiIndex + 10).ToString(), ttRequet, 60000);

                    if (responseMauXe.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string retStr = responseMauXe.Content;

                        if (retStr != "" && retStr.Length > 3)
                        {
                            TraLoiFull_AI_BS traLoiFull_AI = Json.Deserialize<TraLoiFull_AI_BS>(retStr);
                            List<LoaiXeAI> listLoaiXe = traLoiFull_AI.listLoaiXes;

                            if (listLoaiXe != null && listLoaiXe.Count > 0)
                            {
                                // chá»‰ dÃ¹ng pháº§n tá»­ Ä‘áº§u tiÃªn
                                MauXe = listLoaiXe[0].mauxe;
                                DauXeDuoiXe = listLoaiXe[0].dauduoi;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i trong NhanDangMauXe_DauDuoi", ex);
            }
        }
        /// <summary>Biá»ƒn sá»‘ Ä‘á»‘i chiáº¿u thÃ nh cÃ´ng vá»›i danh sÃ¡ch biá»ƒn sá»‘ cáº£nh bÃ¡o: xáº¿p vÃ o hÃ ng Ä‘á»£i gá»­i thÃ´ng bÃ¡o (Email / Zalo / SMS). KhÃ´ng lÃ m cháº­m luá»“ng lÆ°u biá»ƒn sá»‘.
        /// Báº£n Ä‘á»c láº·p (XacNhanXoa) khÃ´ng gá»­i, giá»‘ng nhÆ° khÃ´ng hiá»‡n lÃªn mÃ n hÃ¬nh.</summary>
        private void XepThongBaoBienSo(BienSoLuuES biensoluu, DateTime ngayGio)
        {
            if (biensoluu.XacNhanXoa) return;
            if (!biensoluu.IsDoiChieuThanhCong)
            {
                // popup nÃ y giá»‘ng popup biá»ƒn sá»‘ cáº£nh bÃ¡o nÃªn ghi rÃµ vÃ¬ sao khÃ´ng gá»­i
                if (!biensoluu.IsDungDinhDangBS && AppState.configs.isCanhBaoFormat)
                    AppLog.Add(LogType.Info, LogModule.Notify, "KhÃ´ng gá»­i thÃ´ng bÃ¡o: biá»ƒn sá»‘ khÃ´ng cÃ³ trong danh sÃ¡ch cáº£nh bÃ¡o (chá»‰ cáº£nh bÃ¡o sai Ä‘á»‹nh dáº¡ng)", data: new { plate = biensoluu.PlateNumber });
                return;
            }
            if (!StaticPool.isCoBienSo)
            {
                AppLog.Add(LogType.Warning, LogModule.Notify, "KhÃ´ng gá»­i thÃ´ng bÃ¡o: chá»©c nÄƒng biá»ƒn sá»‘ Ä‘ang táº¯t", data: new { plate = biensoluu.PlateNumber });
                return;
            }
            string bienSo = biensoluu.PlateNumber, viTri = biensoluu.ViTri, tenDoiTuong = biensoluu.HoTenDoiTuong, donVi = biensoluu.RegDonViCanCanhBao;
            // gá»­i áº£nh toÃ n cáº£nh Ä‘Ã£ khoanh biá»ƒn sá»‘ (nhÆ° cáº£nh bÃ¡o camera AI); chÆ°a váº½ Ä‘Æ°á»£c thÃ¬ gá»­i áº£nh toÃ n cáº£nh gá»‘c
            string anh = File.Exists(biensoluu.PathImageToanCanhVeHinh) ? biensoluu.PathImageToanCanhVeHinh : biensoluu.PathImageToanCanh;
            int camId = biensoluu.CamID;
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    string cam = string.IsNullOrWhiteSpace(viTri) ? "Cam " + camId : viTri;
                    string subject = "CANH BAO BIEN SO " + bienSo + " - " + cam;
                    string body = "Bien so: " + bienSo + (string.IsNullOrWhiteSpace(tenDoiTuong) ? "" : " (" + tenDoiTuong + ")") +
                                  "\nCamera: " + cam + "\nThoi gian: " + ngayGio.ToString("HH:mm:ss dd/MM/yyyy") +
                                  (string.IsNullOrWhiteSpace(donVi) ? "" : "\nDon vi can canh bao: " + donVi);
                    STM_AnNinh.Integration.Notify.NotifyQueue.EnqueueAlert(AppState.configs.db, "plate_alert", 0,
                        STM_AnNinh.Integration.Notify.NotifyQueue.TypePlate, "plate:" + bienSo, subject, body, STM_AnNinh.Integration.Notify.NotifyQueue.ImageForQueue(anh));
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.AI, "Xáº¿p thÃ´ng bÃ¡o biá»ƒn sá»‘", ex);
                }
            });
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
                kqBienSo.IpMayXuLy = AppState.configs.ipMayTinh;

                kqBienSo.BienSo = biensoluu.PlateNumber;
                kqBienSo.EventDateTime = ngayGio;
                kqBienSo.IsDoiChieuOK = biensoluu.IsDoiChieuThanhCong;
                kqBienSo.IsDungDinhDangBS = biensoluu.IsDungDinhDangBS;
                kqBienSo.LoaiBaoCao = "bien_so";
                kqBienSo.TenDoiTuong = biensoluu.PlateNumber;
                if (biensoluu.HoTenDoiTuong != "")
                {
                    kqBienSo.TenDoiTuong = biensoluu.HoTenDoiTuong;
                }
                kqBienSo.LoaiXeByAI = biensoluu.VehicleTypeByAI;
                kqBienSo.LoaiXe = biensoluu.VehicleType;
                kqBienSo.MauXe = biensoluu.MauXe;
                kqBienSo.MauBien = biensoluu.MauBien;

                kqBienSo.FileAnhTrungKhop = "";
                kqBienSo.IdDoiTuong = biensoluu.IDDoiTuong;
                kqBienSo.FileAnh = "";

                kqBienSo.PathImageAIObj = biensoluu.PathImageBienSo;
                kqBienSo.PathImagePhuongTien = biensoluu.PathImagePhuongTien;
                kqBienSo.PathImageToanCanh = biensoluu.PathImageToanCanh;
                kqBienSo.PathImageToanCanh2 = biensoluu.PathImageToanCanh2;

                kqBienSo.PathImageToanCanhVeHinh = biensoluu.PathImageToanCanhVeHinh;

                // Kết nối lại share trước khi đọc: phiên WNet tạm bị mất khi khởi động lại máy
                // hoặc khi session cũ hết hạn, File.Exists trên UNC không kết nối sẽ trả false
                // (không throw) nên ảnh thẻ trống dù file đang nằm trên share.
                if (UncCredentials.DamBaoKetNoi(biensoluu.PathImagePhuongTien) == null
                    && File.Exists(biensoluu.PathImagePhuongTien))
                {
                    kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImagePhuongTien);
                }
                else if (UncCredentials.DamBaoKetNoi(biensoluu.PathImageBienSo) == null
                    && File.Exists(biensoluu.PathImageBienSo))
                {
                    kqBienSo.PathImageAIObjBuffer = File.ReadAllBytes(biensoluu.PathImageBienSo);
                }

                kqBienSo.ChiTietJsonBienSoAI = chiTietJsonBienSoAI;
                kqBienSo.IsMoCua = false;// kiá»ƒm tra Ä‘á»‘i tÆ°á»£ng khÃ´ng cÃ³ trong danh sÃ¡ch cáº£nh bÃ¡o theo nhÃ³m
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

                ////request.AddQueryParameter("key", "FielAnh");

                listKQBienSos.Add(kqBienSo);
                if (!biensoluu.XacNhanXoa && NhanDangBSCompleteEvent != null)
                {
                    NhanDangBSCompleteEvent(this, listKQBienSos);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i LuuBienSoLienTuc", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        // Index thÃ¡ng Ä‘Ã£ kiá»ƒm tra tá»“n táº¡i: nhá»› 10 phÃºt Ä‘á»ƒ khÃ´ng há»i Elasticsearch thÃªm má»™t láº§n cho Má»–I biá»ƒn sá»‘.
        // Index bá»‹ xÃ³a ngoÃ i pháº§n má»m thÃ¬ tá»‘i Ä‘a 10 phÃºt sau sáº½ Ä‘Æ°á»£c kiá»ƒm tra vÃ  táº¡o láº¡i.
        private static readonly ConcurrentDictionary<string, DateTime> indexESDaKiemTra = new ConcurrentDictionary<string, DateTime>();

        /// <summary>true náº¿u index Ä‘Ã£ cÃ³ (hoáº·c Ä‘Ã£ Ä‘Æ°á»£c táº¡o); false náº¿u cÃ²n chÆ°a cÃ³ vÃ  cáº§n táº¡o.</summary>
        private static bool DaKiemTraIndexES(string tenIndex)
        {
            DateTime lanKiemTra;
            if (indexESDaKiemTra.TryGetValue(tenIndex, out lanKiemTra) && (DateTime.UtcNow - lanKiemTra).TotalMinutes < 10)
                return true;

            if (AppState.configs.clientES.Indices.Exists(tenIndex).Exists)
            {
                indexESDaKiemTra[tenIndex] = DateTime.UtcNow;
                return true;
            }
            return false;
        }

        private void LuuBienSoVaoElasticSearch(BienSoLuuES biensoluu, ref string idElasticBienSo, DateTime ngayGio)
        {
            try
            {
                #region Luu vao elasticsearch
                string tenBangHangThang = "tbleventbs_" + ngayGio.ToString("yyyy_MM");
                if (!DaKiemTraIndexES(tenBangHangThang))
                {
                    var created = AppState.configs.clientES.Indices.Create(tenBangHangThang, c => c
                         .Map<BienSoLuuES2>(m => m.AutoMap()));
                    if (!created.IsValid && !DaKiemTraIndexES(tenBangHangThang))
                        throw new InvalidOperationException("KhÃ´ng táº¡o Ä‘Æ°á»£c index biá»ƒn sá»‘: " + created.DebugInformation);
                    indexESDaKiemTra[tenBangHangThang] = DateTime.UtcNow;
                }

                //// Or, in an async-context

                var response = AppState.configs.clientES.Index(biensoluu, idx => idx.Index(tenBangHangThang));
                if (!response.IsValid || string.IsNullOrWhiteSpace(response.Id))
                {
                    indexESDaKiemTra.TryRemove(tenBangHangThang, out _);
                    throw new InvalidOperationException("KhÃ´ng lÆ°u Ä‘Æ°á»£c biá»ƒn sá»‘ vÃ o ES: " + response.DebugInformation);
                }
                idElasticBienSo = response.Id;
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lá»—i LuuBienSoLienTuc", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
