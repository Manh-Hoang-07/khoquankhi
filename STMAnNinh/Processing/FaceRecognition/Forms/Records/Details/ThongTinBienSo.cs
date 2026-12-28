

using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using SilverSea.Video.Tools;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Reports;
using STM_AnNinh.Forms.Main;
using STM_AnNinh.Forms.Vehicles;
using STM_AnNinh.Models.Domain;
using STM_AnNinh.Models.Results;
using STM_AnNinh.Forms.Records.Alerts;
using STM_AnNinh.Forms.Reports.Common;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Tracing;
using STM_AnNinh.Forms.Tracing;
using STM_AnNinh.Core.Security;
using STM_AnNinh.Core.Services;
using STM_AnNinh.Core.Imaging;

namespace STM_AnNinh.Forms.Records.Details
{
    public partial class ThongTinBienSo : Form
    {
        public string MaUID = Ulid.NewUlid().ToString();
        public bool isDaLuuUIDLanDau = false;
        public Int64 countLapLai = 0;

        /// <summary>false khi mở từ màn hình hành trình: không truy vết lồng nhau.</summary>
        public bool AllowTrace = true;

        /// <summary>Tên địa điểm để tra ghi hình khi mở từ báo cáo (ở đó TenCam là tên camera). Cảnh báo vừa phát hiện để trống: TenCam đã là tên địa điểm.</summary>
        public string LocationName = "";

        bool shown;   // cửa sổ đã hiện hẳn; trước đó CanFocus chưa có nghĩa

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

        private int checkStatus = 0; //0 la blacklist, 1 là speciallist

        public ThongTinBienSo()
        {
            InitializeComponent();
            ApplyLanguage();
            Disposed += (s, e) => DisposeImages();
            Shown += (s, e) => shown = true;
        }

        /// <summary>Chữ tiếng Anh khi chạy ở ngôn ngữ en-US (giao diện thiết kế dùng tiếng Việt).</summary>
        void ApplyLanguage()
        {
            if (!ReportText.En) return;
            Text = "License plate / vehicle event";
            lblTieuDe.Text = "License plate event";
            lblBadge.Text = "Plate is on the alert list";
            btnXacNhanXuLy.Text = "Confirm";
            btnCopyAnh.Text = "Save image";
            btnAdd.Text = "Add to list";
            btnTrace.Text = "Trace";
            btnVmsVideo.Text = "VMS video";
            lblThoiGianKey.Text = "Time";
            lblLoaiXeKey.Text = "Vehicle type";
            lblMauBienKey.Text = "Plate color";
            lblMauXeKey.Text = "Vehicle color";
            label3.Text = "Searching unit";
            lblDoiTuongKey.Text = "Owner";
            lblGpsKey.Text = "GPS";
            lblNoteKey.Text = "Note";
        }

        /// <summary>Có bản đồ thì cửa sổ cao thêm để cột bên trái không bị che (không vượt quá màn hình).</summary>
        void GrowForMap()
        {
            const int heightWithMap = 930;
            int height = Math.Min(heightWithMap, Screen.FromControl(this).WorkingArea.Height);
            if (WindowState != FormWindowState.Normal || Height >= height) return;
            Height = height;
            if (Visible) CenterToScreen();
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
            lblGps.Text = Or(EventItem.FormatGps(objectBS.ViDo, objectBS.KinhDo));
            if (mapCard.ShowLocation(objectBS.ViDo, objectBS.KinhDo)) GrowForMap();

            // trùng danh sách: hiện nhãn cảnh báo, viền thẻ biển số đổi màu, thêm thẻ thông tin truy tìm
            panelBienSoDen.Visible = lblBadge.Visible = objectBS.IsDoiChieuOK;
            cardPlate.BorderColor = objectBS.IsDoiChieuOK ? Color.FromArgb(230, 108, 0) : Color.FromArgb(228, 232, 238);

            // chỉ ẩn khi biển đã có trong danh sách. Không xét IsDungDinhDangBS: cờ này cũng bằng false với biển vừa lặp lại
            // (xe đi qua lần nữa), và biển đọc sai định dạng thì sửa được trong form đăng ký
            bool canAdd = !objectBS.IsDoiChieuOK && !string.IsNullOrWhiteSpace(objectBS.BienSo);
            btnAdd.Visible = canAdd;
            btnTrace.Visible = AllowTrace && !string.IsNullOrWhiteSpace(objectBS.BienSo) && AccessManager.Can("event_report.view");
            btnVmsVideo.Visible = AccessManager.Can("video.view");

            ShowVehicle();

            try
            {
                ImageService.LoadAnh(objectBS.PathImageAIObj, picBienSo);
                FitPlateImage();

                var old = picAnhToanCanh.Image;
                picAnhToanCanh.Image = !string.IsNullOrEmpty(objectBS.PathImageToanCanhVeHinh) ? VeHinhChuNhatLenAnh(objectBS.PathImageToanCanhVeHinh) : null;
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
            string tenLoaiXe = "Xe mô tô";
            if (objectBS.LoaiXeByAI == "car") tenLoaiXe = "Ôtô con";
            else if (objectBS.LoaiXeByAI == "truck") tenLoaiXe = "Ôtô tải";
            else if (objectBS.LoaiXeByAI == "bus") tenLoaiXe = "Khách/buýt";
            lblLoaiXe.Text = tenLoaiXe;

            switch (objectBS.MauBien)
            {
                case 1: SetColor(lblMauBien, swatchMauBien, "Biển xanh", Color.Blue); break;
                case 2: SetColor(lblMauBien, swatchMauBien, "Biển đỏ", Color.Red); break;
                case 3: SetColor(lblMauBien, swatchMauBien, "Biển vàng", Color.Yellow); break;
                default: SetColor(lblMauBien, swatchMauBien, "Biển trắng", Color.White); break;
            }

            bool oto = tenLoaiXe.Contains("Ôtô");
            string ten = "";
            Color mau = Color.Empty;
            string mauXe = objectBS.MauXe ?? "";
            if (mauXe == "black") { ten = "Đen"; mau = Color.Black; }
            else if (mauXe == "white") { ten = "trắng"; mau = Color.White; }
            else if (mauXe == "gray") { ten = "xám"; mau = Color.Gray; }
            else if (mauXe == "grey_silver") { ten = "xám bạc"; mau = Color.Silver; }
            else if (mauXe.Contains("blue")) { ten = "xanh nước biển"; mau = Color.Blue; }
            else if (mauXe.Contains("red")) { ten = "đỏ"; mau = Color.Red; }
            else if (mauXe.Contains("green")) { ten = "xanh lá cây"; mau = Color.Green; }
            else if (mauXe.Contains("cyan")) { ten = "xanh lam"; mau = Color.Cyan; }
            else if (mauXe.Contains("brown")) { ten = "nâu"; mau = Color.Brown; }
            else if (mauXe.Contains("beige")) { ten = "be"; mau = Color.Beige; }
            else if (mauXe.Contains("bordeaux")) { ten = "đỏ bordeaux"; mau = Color.Maroon; }
            else if (mauXe.Contains("yellow")) { ten = "vàng"; mau = Color.Yellow; }
            else if (mauXe.Contains("orange")) { ten = "cam"; mau = Color.Orange; }
            else if (mauXe.Contains("purple") || mauXe.Contains("violet")) { ten = "tím"; mau = Color.Purple; }
            else if (mauXe.Contains("pink")) { ten = "hồng"; mau = Color.Pink; }
            SetColor(lblMauXe, swatchMauXe, oto ? ten : "", oto ? mau : Color.Empty); // chỉ nhận diện màu cho ô tô
        }

        static void SetColor(Label label, Panel swatch, string name, Color color)
        {
            label.Text = name == "" ? "—" : name;
            swatch.Visible = !color.IsEmpty;
            if (!color.IsEmpty) swatch.BackColor = color;
        }

        private Bitmap VeHinhChuNhatLenAnh(string pathFile)
        {
            Bitmap image;
            using (var source = STM_AnNinh.Core.Reports.ReportImages.Load(pathFile))
            {
                if (source == null) return null;
                image = new Bitmap(source);
            }
            using (var pen = new Pen(Color.Red, 4))
            using (Graphics g = Graphics.FromImage(image))
                g.DrawRectangle(pen, objectBS.RecPhuongTien);
            return image;
        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            try
            {
                string anh = STM_AnNinh.Core.Reports.ReportImages.ToLocalFile(objectBS.PathImageToanCanh);
                if (anh != "")
                {
                    saveFileDialog1.FileName = objectBS.PathImageToanCanh.Substring(objectBS.PathImageToanCanh.LastIndexOf("\\") + 1);
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string copyAdrress = saveFileDialog1.FileName;
                        System.IO.File.Copy(anh, copyAdrress);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi khi sao chép ảnh biển số", ex);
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

        /// <summary>Popup còn đang tự đếm ngược, người dùng chưa thao tác gì: được thay bằng sự kiện mới hơn.</summary>
        internal bool CanReplace { get { return timerAutoClose.Enabled; } }

        /// <summary>Người dùng đã thao tác thì popup ở lại đến khi họ tự đóng.</summary>
        void StopAutoClose()
        {
            timerAutoClose.Stop();
            lblTime.Visible = false;
        }

        private void timerAutoClose_Tick(object sender, EventArgs e)
        {
            // đang mở cửa sổ con (bản đồ, video, xác nhận...) thì popup bị khóa: người dùng đang xem, không tự đóng
            if (shown && !CanFocus) { StopAutoClose(); return; }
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

        private async void btnTrace_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            string plate = objectBS.BienSo;
            await frmTraceRange.OpenTrace(this, btnTrace, objectBS.EventDateTime, plate, (from, to) => TraceService.FindPlate(plate, from, to));
        }

        private async void btnVmsVideo_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            btnVmsVideo.Enabled = false;
            try
            {
                var item = new EventItem { Kind = SourceKind.Plate, PointCode = objectBS.MaSoDiemGS, CameraId = objectBS.IndexCam, CameraName = objectBS.TenCam, LocationName = LocationName, Time = objectBS.EventDateTime };
                await STM_AnNinh.Core.Video.EventVideoPlayer.PlayAsync(this, item);
            }
            finally { btnVmsVideo.Enabled = true; }
        }

        /// <summary>Bấm ảnh biển số: xem lớn ảnh toàn cảnh / ảnh biển (lăn chuột để phóng).</summary>
        private void picBienSo_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            var images = new[]
            {
                new KeyValuePair<string, string>(ReportText.T("Ảnh toàn cảnh", "Overview"), objectBS.PathImageToanCanh),
                new KeyValuePair<string, string>(ReportText.T("Ảnh biển số", "Plate"), objectBS.PathImageAIObj),
            };
            using (var frm = new ImageViewerForm(objectBS.BienSo + " - " + objectBS.TenCam + " - " + objectBS.EventDateTime.ToString("dd/MM/yyyy HH:mm:ss"), images)) frm.ShowDialog(this);
        }

        private void btnXacNhanXuLy_Click(object sender, EventArgs e)
        {
            StopAutoClose();
            try
            {
                if (AccessManager.currentUser == null)
                {
                    frmMessage frmMsg = new frmMessage();
                    frmMsg.Message = StaticPool.language != "en-US" ? "Chưa đăng nhập" : "Not Logged In";
                    frmMsg.ShowDialog();
                    return;
                }

                if (objectBS == null || string.IsNullOrEmpty(objectBS.idElasticBienSo))
                {
                    MessageBox.Show(this, ReportText.T("Sự kiện này chưa được lưu nên không xử lý được.", "This event has not been stored yet."), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var targets = new[] { ReviewTarget.Plate(objectBS.idElasticBienSo, objectBS.EventDateTime) };
                if (EventReviewActions.Handle(this, targets, null)) this.Close();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnXacNhanXuLy_Click", ex);
            }
            return;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            StopAutoClose();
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
                        frm.PlateNumber = lblBienSo.Text;
                        frm.VehicleType = lblLoaiXe.Text;
                        frm.VehicleColor = lblMauXe.Text == "—" ? "" : lblMauXe.Text;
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
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong btnAdd_Click", ex);
                MessageBox.Show("Không thêm được đối tượng: " + UserError.Text(ex), StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
