
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using SilverSea.Video.Tools;
using System.Net;
using System.Net.Http;

using System.Runtime.InteropServices;
using System.Linq;
using FontAwesome.Sharp;
using System.Data;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.Main;
using STM_KhaiThac_AnNinh.Forms.Vehicles;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Alerts;
using STM_KhaiThac_AnNinh.Forms.Reports.Common;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Video;
using STM_KhaiThac_AnNinh.Core.Tracing;
using STM_KhaiThac_AnNinh.Forms.Tracing;

namespace STM_KhaiThac_AnNinh.Forms.Records.Details
{
    public partial class ThongTinBienSo : Form
    {

        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        /// <summary>false khi mở từ màn hình hành trình: không truy vết lồng nhau.</summary>
        public bool AllowTrace = true;

        private KetQuaObjectAI objectBS = null;
        public KetQuaObjectAI ObjectBS
        {
            get { return objectBS; }
            set
            {
                objectBS = value;
                ShowData();
            }
        }

        public ThongTinBienSo()
        {
            InitializeComponent();
            Lang.Apply(this);
            PermissionGuard.ApplyTo(this);
            Disposed += (s, e) => DisposeImages();
        }

        /// <summary>Đổ dữ liệu sự kiện lên form (gọi lại được khi cửa sổ cảnh báo nhận sự kiện mới).</summary>
        void ShowData()
        {
            lblBienSo.Text = objectBS.BienSo;
            lblCamera.Text = string.IsNullOrWhiteSpace(objectBS.TenCam) ? "—" : objectBS.TenCam;
            lblThoiGian.Text = objectBS.EventDateTime.ToString("dd/MM/yyyy  HH:mm:ss");
            lblDonViTruyTim.Text = string.IsNullOrWhiteSpace(objectBS.DonViTruyTim) ? "—" : objectBS.DonViTruyTim;
            // các dòng luôn hiện như khung xem trước của báo cáo, chưa có dữ liệu thì ghi "—"
            lblNote.Text = Or(objectBS.GhiChuBienSoDen);
            lblDoiTuong.Text = objectBS.TenDoiTuong == objectBS.BienSo ? "—" : Or(objectBS.TenDoiTuong);
            lblGps.Text = MapView.FormatText(objectBS.ViDo, objectBS.KinhDo);
            mapCard.ShowLocation(objectBS.ViDo, objectBS.KinhDo);

            // trùng danh sách: hiện nhãn cảnh báo, viền thẻ biển số đổi màu, thêm thẻ thông tin truy tìm
            panelBienSoDen.Visible = lblBadge.Visible = objectBS.IsDoiChieuOK;
            cardPlate.BorderColor = objectBS.IsDoiChieuOK ? Color.FromArgb(230, 108, 0) : Color.FromArgb(228, 232, 238);

            // chỉ ẩn khi biển đã có trong danh sách. Không xét IsDungDinhDangBS: cờ này cũng bằng false với biển vừa lặp lại
            // (xe đi qua lần nữa), và biển đọc sai định dạng thì sửa được trong form đăng ký
            bool canAdd = !objectBS.IsDoiChieuOK && !string.IsNullOrWhiteSpace(objectBS.BienSo);
            btnAdd.Visible = canAdd;
            btnTrace.Visible = AllowTrace && !string.IsNullOrWhiteSpace(objectBS.BienSo);
            PermissionGuard.ApplyTo(this);   // ẩn nút xuất dữ liệu / xem video nếu không có quyền

            ShowVehicle();

            try
            {
                ImageService.LoadAnh(objectBS.PathImageAIObj, picBienSo);
                FitPlateImage();

                var old = picAnhToanCanh.Image;
                picAnhToanCanh.Image = VeHinhChuNhatLenAnh(objectBS.PathImageToanCanhVeHinh);
                old?.Dispose();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Hiện ảnh sự kiện biển số lỗi", ex);
            }
        }

        /// <summary>Cho ảnh biển số to hết bề ngang thẻ: chiều cao hàng ảnh theo tỉ lệ ảnh (biển dài thì thấp, biển vuông thì cao).</summary>
        void FitPlateImage()
        {
            Image img = picBienSo.Image;
            // thẻ cảnh báo đang hiện thì ảnh thấp hơn để không đẩy các nút ra ngoài
            int max = objectBS.IsDoiChieuOK ? 110 : 180;
            int width = cardPlate.Width - cardPlate.Padding.Horizontal - picBienSo.Margin.Horizontal;
            int height = img == null || img.Width == 0 ? 100 : width * img.Height / img.Width;
            cardPlate.RowStyles[0].Height = Math.Max(80, Math.Min(max, height)) + picBienSo.Margin.Vertical;
        }

        static string Or(string value) { return string.IsNullOrWhiteSpace(value) ? "—" : value; }

        void DisposeImages()
        {
            picAnhToanCanh.Image?.Dispose();
            picAnhToanCanh.Image = null;
        }

        /// <summary>Loại xe, màu biển, màu xe (màu xe chỉ nhận diện cho ô tô).</summary>
        void ShowVehicle()
        {
            string tenLoaiXe = Lang.T("Xe mô tô");
            if (objectBS.LoaiXeByAI == "car") tenLoaiXe = Lang.T("Ôtô con");
            else if (objectBS.LoaiXeByAI == "truck") tenLoaiXe = Lang.T("Ôtô tải");
            else if (objectBS.LoaiXeByAI == "bus") tenLoaiXe = Lang.T("Khách/buýt");
            lblLoaiXe.Text = tenLoaiXe;

            switch (objectBS.MauBien)
            {
                case 1: SetColor(lblMauBien, swatchMauBien, Lang.T("Biển xanh"), Color.Blue); break;
                case 2: SetColor(lblMauBien, swatchMauBien, Lang.T("Biển đỏ"), Color.Red); break;
                case 3: SetColor(lblMauBien, swatchMauBien, Lang.T("Biển vàng"), Color.Yellow); break;
                default: SetColor(lblMauBien, swatchMauBien, Lang.T("Biển trắng"), Color.White); break;
            }

            bool oto = objectBS.LoaiXeByAI == "car" || objectBS.LoaiXeByAI == "truck";
            string ten = "";
            Color mau = Color.Empty;
            string mauXe = objectBS.MauXe ?? "";
            if (mauXe == "black") { ten = Lang.T("Đen"); mau = Color.Black; }
            else if (mauXe == "white") { ten = Lang.T("trắng"); mau = Color.White; }
            else if (mauXe == "gray") { ten = Lang.T("xám"); mau = Color.Gray; }
            else if (mauXe == "grey_silver") { ten = Lang.T("xám bạc"); mau = Color.Silver; }
            else if (mauXe.Contains("blue")) { ten = Lang.T("xanh nước biển"); mau = Color.Blue; }
            else if (mauXe.Contains("red")) { ten = Lang.T("đỏ"); mau = Color.Red; }
            else if (mauXe.Contains("green")) { ten = Lang.T("xanh lá cây"); mau = Color.Green; }
            else if (mauXe.Contains("cyan")) { ten = Lang.T("xanh lam"); mau = Color.Cyan; }
            else if (mauXe.Contains("brown")) { ten = Lang.T("nâu"); mau = Color.Brown; }
            else if (mauXe.Contains("beige")) { ten = Lang.T("be"); mau = Color.Beige; }
            else if (mauXe.Contains("bordeaux")) { ten = Lang.T("đỏ bordeaux"); mau = Color.Maroon; }
            else if (mauXe.Contains("yellow")) { ten = Lang.T("vàng"); mau = Color.Yellow; }
            else if (mauXe.Contains("orange")) { ten = Lang.T("cam"); mau = Color.Orange; }
            else if (mauXe.Contains("purple") || mauXe.Contains("violet")) { ten = Lang.T("tím"); mau = Color.Purple; }
            else if (mauXe.Contains("pink")) { ten = Lang.T("hồng"); mau = Color.Pink; }
            SetColor(lblMauXe, swatchMauXe, oto ? ten : "", oto ? mau : Color.Empty); // chỉ nhận diện màu cho ô tô
        }

        static void SetColor(Label label, Panel swatch, string name, Color color)
        {
            label.Text = name == "" ? "—" : name;
            swatch.Visible = !color.IsEmpty;
            if (!color.IsEmpty) swatch.BackColor = color;
        }

        private Bitmap VeHinhChuNhatLenAnh(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            Bitmap image;
            using (var http = new HttpClient())
            using (var stream = http.GetStreamAsync(path).GetAwaiter().GetResult())
            using (var source = Image.FromStream(stream))
                image = new Bitmap(source);
            using (var pen = new Pen(Color.Red, 4))
            using (Graphics g = Graphics.FromImage(image))
                g.DrawRectangle(pen, objectBS.RecPhuongTien);
            return image;
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            try
            {
                string fileAnhToanCanhVeHinh = objectBS.PathImageToanCanhVeHinh;
                if (picAnhToanCanh.Image != null && fileAnhToanCanhVeHinh != "")
                {
                    saveFileDialog1.FileName = fileAnhToanCanhVeHinh.Substring(fileAnhToanCanhVeHinh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {

                        Bitmap currentPicAnh = new Bitmap(picAnhToanCanh.Image);
                        if (currentPicAnh != null)
                        {
                            string copyAdrress = saveFileDialog1.FileName;
                            ImageService.SaveImage(currentPicAnh, copyAdrress);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnCopyAnh_Click", ex);
            }
        }

        #region Dem nguoc Popup
        private int countDemNguoc = 0;
        public int CountDemNguoc
        {
            get { return countDemNguoc; }
            set
            {
                countDemNguoc = value;
                timerAutoClose.Start();
                lblTime.Visible = true;
                lblTime.Text = countDemNguoc.ToString();
            }
        }

        private void timerAutoClose_Tick(object sender, EventArgs e)
        {
            if (countDemNguoc > 0)
            {
                lblTime.Text = countDemNguoc.ToString();
                countDemNguoc--;

            }
            else
            {
                this.Close();
            }
        }
        #endregion

        /// <summary>Bấm ảnh biển số: xem lớn ảnh toàn cảnh gốc (lăn chuột để phóng).</summary>
        private void picBienSo_Click(object sender, EventArgs e)
        {
            if (!File.Exists(objectBS.PathImageToanCanh)) return;
            using (var img = ImageHelper.LoadNoLock(objectBS.PathImageToanCanh))
                ImageViewerForm.Show(this, objectBS.BienSo + " - " + objectBS.TenCam + " - " + objectBS.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss"), img);
        }

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.EventReportView)) return;
            string plate = objectBS.BienSo; // cửa sổ cảnh báo có thể đổi sang sự kiện khác trong lúc đang tìm
            await frmTraceRange.OpenTrace(this, btnTrace, objectBS.EventDateTime, true, (from, to) => TraceService.FindPlate(plate, from, to));
        }

        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            await VideoPlayback.XemVideoSuKien(Convert.ToInt32(objectBS.MaSoDiemGS), objectBS.TenCam, Convert.ToDateTime(objectBS.EventDateTime), objectBS.IndexCam);
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccessManager.currentUser != null)
                {
                    frmXacNhanXuLyCanhBao frm = new frmXacNhanXuLyCanhBao();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        string idEvent = objectBS.idElasticBienSo;
                        string bangEvent = "tbleventbs_" + objectBS.EventDateTime.ToString("yyyy_MM");



                        if (frm.LyDo == Lang.T("Bỏ qua"))
                        {
                            var response = AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 2,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = AccessManager.currentUser.Name
                            }));
                            if (response.Result == Nest.Result.Updated)
                            {

                            }
                        }
                        else
                        {
                            var response = AppState.configs.clientES.Update<BienSoLuuES, BienSoLuuES_KiemDuyet>(idEvent, d => d
                            .Index(bangEvent)
                            .Doc(new BienSoLuuES_KiemDuyet
                            {
                                TocDoXe = 1,
                                LyDoBoBienSo = frm.LyDo,
                                ChucVu = AccessManager.currentUser.Name
                            }));
                            if (response.Result == Nest.Result.Updated)
                            {

                            }
                        }


                        AppState.configs.thongTinObjectKhongHienThi.idElasticBienSo = idEvent;
                        AppState.configs.thongTinObjectKhongHienThi.bangEvent = bangEvent;
                        AppState.configs.thongTinObjectKhongHienThi.canhbaoKMBSAN = 2;
                        if (objectBS.IsDoiChieuOK)
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSoCanhBao";
                        else
                            AppState.configs.thongTinObjectKhongHienThi.loaiCanhBaoChiTiet = "BienSo";

                    }
                }
                else
                {
                    frmMessage frm = new frmMessage();
                    ///frm.Message = StaticPool.language != "en-US" ?  "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXacNhanXuLy_Click", ex);
            }
            this.Close();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            RegisterPlate(lblBienSo.Text, lblLoaiXe.Text, lblMauXe.Text);
        }

        /// <summary>Đăng ký biển số vào danh sách xe cảnh báo (dùng chung cho form chi tiết và báo cáo).</summary>
        internal static void RegisterPlate(string plate, string vehicleType, string vehicleColor)
        {
            int checkStatus = 0; // 0: xe cảnh báo (biển đen)
            try
            {
                if (AccessManager.currentUser == null)
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = StaticPool.language != "en-US" ? "Bạn chưa đăng nhập" : "You are not logged in yet";
                    frm.ShowDialog();
                    return;
                }
                else
                {
                    if (AccessManager.currentUser.Has("employee.create"))
                    {
                        frmChiTietXeCB frm = new frmChiTietXeCB();
                        frm.PlateNumber = plate;
                        frm.VehicleType = vehicleType;
                        frm.VehicleColor = vehicleColor == "—" ? "" : vehicleColor;
                        if (checkStatus == 0)
                            frm.IsXeBienSoDen = true;
                        else frm.IsXeBienSoDen = false;
                        Loop:
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            Vehicle vehicleBlackList = VehicleService.vehicles.GetVehicleByPlateNumber(frm.PlateNumber);

                            if (vehicleBlackList != null)
                            {
                                if (vehicleBlackList.Status == 0)
                                {
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đen.\nHãy nhập biển số khác." : "This license plate already exists on the black vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (vehicleBlackList.Status == 1)
                                {
                                    MessageBox.Show(StaticPool.language != "en-US" ? "Đã tồn tại biển số này trong danh sách xe đặc biệt.\nHãy nhập biển số khác." : "This license plate already exists in the special vehicle list.\nPlease enter another license plate.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                goto Loop;
                            }

                            if (VehicleService.AddVehicle(frm.PlateNumber,
                                                            frm.VehicleType,
                                                            frm.VehicleColor,
                                                            frm.VehicleBrand,
                                                            frm.VehicleModel,
                                                            frm.VehicleGroup,
                                                            frm.VehicleDetailInfo,

                                                            frm.OwnerCode,
                                                            frm.OwnerName,
                                                            frm.OwnerBirthday,
                                                            frm.OwnerSex,
                                                            frm.OwnerPhone,
                                                            frm.OwnerAddress,
                                                            frm.OwnerGroup,
                                                            frm.OwnerCompany,
                                                            frm.OwnerDepartment,
                                                            frm.OwnerDetailInfo,

                                                            frm.Nhom,
                                                            frm.DatePhatLenhTim,
                                                            frm.DonViTruyTim,
                                                            frm.LyDoTruyTim,
                                                            frm.DonViCanCanhBao,

                                                            frm.BlackList,
                                                            frm.BlackListGroupName,
                                                            frm.WhiteList,
                                                            frm.WhiteListGroupName,

                                                            frm.Status,
                                                            frm.Description))
                            {
                                VehicleService.LoadVehicle();
                                if (checkStatus == 0)
                                {
                                    AppLog.Add(LogType.Info, LogModule.UI, "Them bien so den", data: new { plateNumber = frm.PlateNumber });
                                }
                                else AppLog.Add(LogType.Info, LogModule.UI, "Them bien so dac biet", data: new { plateNumber = frm.PlateNumber });
                            }
                        }
                    }
                    else
                    {
                        frmMessage frm = new frmMessage();
                        frm.Message = StaticPool.language != "en-US" ? "Tài khoản của bạn không được quyền thao tác này" : "Your account is not authorized to do this";
                        frm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong RegisterPlate", ex);
            }
        }
    }

}
