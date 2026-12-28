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
using Newtonsoft.Json;
using RestSharp;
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
using STM_AnNinh.Core.Services;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        #region Lưu biển số (hàng đợi, màu xe, ElasticSearch, sự kiện)
        // Cờ 0/1: 1 nghĩa là SaveBSDatabaseWorker đang chạy (hoặc đã claim lượt chạy). Thay cho timer 50 ms
        // cũ: worker chỉ được kích hoạt khi có item enqueue, và được kích hoạt lại ở RunWorkerCompleted
        // nếu hàng đợi còn item. Cờ claim đóng khe race giữa IsBusy chuyển trạng thái và enqueue mới tới.
        private int saveBSWorkerDangChay;

        /// <summary>Khởi động SaveBSDatabaseWorker nếu hàng đợi không rỗng và worker chưa chạy. An toàn gọi từ nhiều luồng.</summary>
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
                // Worker vừa kết thúc và RunWorkerCompleted chưa kịp reset cờ; handler đó sẽ kích hoạt lại.
            }
            // IsBusy còn true: worker đang chạy, nó sẽ đọc hết hàng đợi trong một lượt; hoặc
            // RunWorkerCompleted đang đến, nó sẽ kích hoạt lại. Thả cờ để lần enqueue sau thử lại.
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
                    AppLog.Add(LogType.Error, LogModule.AI, "Lỗi SaveBSDatabaseWorker", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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

                    #region Kiểm tra biển số đen, biển số đặc biệt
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
                        string vehicleCheckByFormatLicensePlate = PlateFormat.GetVehicleType(bsLuuES.PlateNumber);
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
                        }
                        string idElasticBienSo = "";
                        LuuBienSoVaoElasticSearch(bsLuuES, ref idElasticBienSo, ngayGio);

                        if (string.IsNullOrWhiteSpace(idElasticBienSo))
                            AppLog.Add(LogType.Error, LogModule.AI, "Chưa có ID ES cho sự kiện biển số", data: new { cameraId = currentCamera.ID });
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
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi LuuThongTinBS", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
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
                    string diaChiAPI = "http://" + AppState.configs.apiBienSoIP + ":" + AppState.configs.apiBienSoPort.ToString();
                    var client = new RestSharp.RestClient(diaChiAPI);

                    client.Timeout = 60000;
                    var request = new RestSharp.RestRequest
                    {
                        Resource = "/NhanDangBienSoAI" + (apiIndex + 10).ToString(),
                        Method = RestSharp.Method.POST
                    };
                    ThongTinRequestBS ttRequet = new ThongTinRequestBS();
                    ttRequet.fileanh = STM_AnNinh.Integration.Api.AiImage.ForServer(AppState.configs.apiBienSoIP, pathAnhLoaiXe);

                    ttRequet.modexuly = 4;

                    request.AddJsonBody(ttRequet);

                    var responseMauXe = client.Execute(request);

                    if (responseMauXe.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        string retStr = responseMauXe.Content;

                        if (retStr != "" && retStr.Length > 3)
                        {
                            TraLoiFull_AI_BS traLoiFull_AI = JsonConvert.DeserializeObject<TraLoiFull_AI_BS>(retStr);
                            List<LoaiXeAI> listLoaiXe = traLoiFull_AI.listLoaiXes;

                            if (listLoaiXe != null && listLoaiXe.Count > 0)
                            {
                                // chỉ dùng phần tử đầu tiên
                                MauXe = listLoaiXe[0].mauxe;
                                DauXeDuoiXe = listLoaiXe[0].dauduoi;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi trong NhanDangMauXe_DauDuoi", ex);
            }
        }
        /// <summary>Biển số đối chiếu thành công với danh sách biển số cảnh báo: xếp vào hàng đợi gửi thông báo (Email / Zalo / SMS). Không làm chậm luồng lưu biển số.
        /// Bản đọc lặp (XacNhanXoa) không gửi, giống như không hiện lên màn hình.</summary>
        private void XepThongBaoBienSo(BienSoLuuES biensoluu, DateTime ngayGio)
        {
            if (biensoluu.XacNhanXoa) return;
            if (!biensoluu.IsDoiChieuThanhCong)
            {
                // popup này giống popup biển số cảnh báo nên ghi rõ vì sao không gửi
                if (!biensoluu.IsDungDinhDangBS && AppState.configs.isCanhBaoFormat)
                    AppLog.Add(LogType.Info, LogModule.Notify, "Không gửi thông báo: biển số không có trong danh sách cảnh báo (chỉ cảnh báo sai định dạng)", data: new { plate = biensoluu.PlateNumber });
                return;
            }
            if (!StaticPool.isCoBienSo)
            {
                AppLog.Add(LogType.Warning, LogModule.Notify, "Không gửi thông báo: chức năng biển số đang tắt", data: new { plate = biensoluu.PlateNumber });
                return;
            }
            string bienSo = biensoluu.PlateNumber, viTri = biensoluu.ViTri, tenDoiTuong = biensoluu.HoTenDoiTuong, donVi = biensoluu.RegDonViCanCanhBao;
            // gửi ảnh toàn cảnh đã khoanh biển số (như cảnh báo camera AI); chưa vẽ được thì gửi ảnh toàn cảnh gốc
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
                    AppLog.Add(LogType.Error, LogModule.AI, "Xếp thông báo biển số", ex);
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

                ////request.AddQueryParameter("key", "FielAnh");

                listKQBienSos.Add(kqBienSo);
                if (!biensoluu.XacNhanXoa && NhanDangBSCompleteEvent != null)
                {
                    NhanDangBSCompleteEvent(this, listKQBienSos);
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi LuuBienSoLienTuc", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        // Index tháng đã kiểm tra tồn tại: nhớ 10 phút để không hỏi Elasticsearch thêm một lần cho MỖI biển số.
        // Index bị xóa ngoài phần mềm thì tối đa 10 phút sau sẽ được kiểm tra và tạo lại.
        private static readonly ConcurrentDictionary<string, DateTime> indexESDaKiemTra = new ConcurrentDictionary<string, DateTime>();

        /// <summary>true nếu index đã có (hoặc đã được tạo); false nếu còn chưa có và cần tạo.</summary>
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
                        throw new InvalidOperationException("Không tạo được index biển số: " + created.DebugInformation);
                    indexESDaKiemTra[tenBangHangThang] = DateTime.UtcNow;
                }

                //// Or, in an async-context

                var response = AppState.configs.clientES.Index(biensoluu, idx => idx.Index(tenBangHangThang));
                if (!response.IsValid || string.IsNullOrWhiteSpace(response.Id))
                {
                    indexESDaKiemTra.TryRemove(tenBangHangThang, out _);
                    throw new InvalidOperationException("Không lưu được biển số vào ES: " + response.DebugInformation);
                }
                idElasticBienSo = response.Id;
                #endregion
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi LuuBienSoLienTuc", ex, new { cameraId = currentCamera.ID, cameraName = currentCamera.Name });
            }
        }

        #endregion
    }
}
