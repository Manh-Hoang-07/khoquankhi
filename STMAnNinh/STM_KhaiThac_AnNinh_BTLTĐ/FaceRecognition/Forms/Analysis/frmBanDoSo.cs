using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using SilverSea.Untilities;
using Newtonsoft.Json;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.VisualBasic;
using Nest;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Forms.CameraView;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Models.Results;
using STM_KhaiThac_AnNinh.Models.Mqtt;
using frmViewCamera = STM_KhaiThac_AnNinh.Forms.CameraView.frmViewCamera;
using STM_KhaiThac_AnNinh.Controls.Panels;
using STM_KhaiThac_AnNinh.Core.Live;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Forms.Records.Details;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Services;
using STM_KhaiThac_AnNinh.Core.Imaging;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Maps;
using MapView = STM_KhaiThac_AnNinh.Core.Maps.MapView;

namespace STM_KhaiThac_AnNinh.Forms.Analysis
{
    public partial class frmBanDoSo : Form
    {
        // Hàng đợi cảnh báo riêng, CHƯA BẬT (Active = false): phần hiển thị cảnh báo trên bản đồ chưa làm xong
        // (đọc sai kiểu bản tin, lỗi thì hiện MessageBox). Trước đây trên thực tế bản đồ cũng không nhận được sự kiện
        // vì cờ cho phép nhận bị tắt khi mở màn bản đồ. Làm xong phần hiển thị thì đổi thành Subscribe().
        readonly LiveEventSubscriber live = LiveEventHub.Subscribe(active: false);

        // Cảnh báo biển số trực tiếp dùng hàng đợi riêng (phần khuôn mặt, an ninh chưa làm xong nên không bật)
        readonly LiveEventSubscriber livePlates = LiveEventHub.Subscribe();

        public frmBanDoSo()
        {
            InitializeComponent();
            Lang.Apply(this);
            livePlates.ReceiveFaces = false;
            livePlates.ReceiveSecurity = false;
            livePlates.ReceiveCameraFrames = false;
            Disposed += (s2, e) => { live.Dispose(); livePlates.Dispose(); };
            // chữ gợi ý trong ô tìm: TextBox của .NET Framework không có thuộc tính này; handle có thể bị tạo lại nên đặt theo sự kiện
            txtCameraSearch.HandleCreated += (s2, e) => SendMessage(txtCameraSearch.Handle, 0x1501 /* EM_SETCUEBANNER */, (IntPtr)1, Lang.T("Tìm camera"));
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private void chkShowCameraList_CheckedChanged(object sender, EventArgs e)
        {
            pnlCameras.Visible = pnlCameraLine.Visible = chkShowCameraList.Checked;
        }
        private List<DoiTuongChonTracking> listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();
        public List<DoiTuongChonTracking> ListDoiTuongChonTrackings
        {
            get { return listDoiTuongChonTrackings; }
            set { listDoiTuongChonTrackings = value; }
        }
        private void FullScreen()
        {
            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

        }
        public bool isFullScreen = true;
        private void frmEventList_Load(object sender, EventArgs e)
        {
            if (isFullScreen)
                FullScreen();

            // như Báo cáo cập nhật: ẩn các lựa chọn có chứa nhóm đang tắt trong features.json
            const TinhNangBaoCao KM = TinhNangBaoCao.KhuonMat, BS = TinhNangBaoCao.BienSo, AN = TinhNangBaoCao.AnNinh;
            StaticPool.LocComboTheoTinhNang(cbxLoaiHienThi, new[] { KM | BS | AN, KM | BS, KM | AN, BS | AN, KM, BS, AN });
            chkHienCanhBao.Visible = cbxLoaiHienThi.Items.Count > 0; // tắt hết thì không có cảnh báo để hiện

            DatLaiLayoutGiaoDien();

            // loại bản đồ theo Tùy chọn: máy chủ trong mạng LAN hoặc Google Maps
            useOffline = MapView.UseOffline;
            map.Visible = !useOffline;
            webMap.Visible = useOffline;
            if (useOffline)
            {
                webMap.MarkerOpened += index => OpenCameras(new[] { index });
                webMap.AreaSelected += OpenCameras;
            }
            else
            {
                GoogleMapSetup.Apply(map);
                map.Zoom = 12;
                map.Position = new PointLatLng(21.2731, 106.1946); // Bắc Giang
            }

            LoadCameras();
            timer1.Start();

            LoadCanhBaoKhuonMat();
            DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            Int64 countBS_CanhBao = 0;
            LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);
        }
        public void LoadCanhBaoKhuonMat()
        {









        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {
                List<KetQuaObjectAI> items = PlateAlertLoader.Load(dateFrom_, 20);
                countBS_CanhBao = items.Count;

                flpBSCanhBao.SuspendLayout();
                try
                {
                    // danh sách đã sắp mới nhất trước: thêm lần lượt để mới nhất nằm trên cùng
                    foreach (KetQuaObjectAI item in items)
                    {
                        panelBienSo ucBienSo = new panelBienSo();
                        ucBienSo.ObjectBS = item;
                        flpBSCanhBao.Controls.Add(ucBienSo);
                    }
                }
                finally { flpBSCanhBao.ResumeLayout(true); }
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong LoadCanhBaoBienSo", ex);
            }
        }

        public void RefreshMap()
        {
            map.Zoom--;
            map.Zoom++;
        }
        private void LoadMap(PointLatLng point)
        {
            map.Position = point;
        }
        GMapOverlay markers = new GMapOverlay("markers");

        bool useOffline;

        // một dòng trong danh sách camera bên trái (một điểm giám sát)
        class CameraEntry
        {
            public int PointCode;
            public string Name;
            public PointLatLng? Location; // null: chưa khai báo tọa độ, không vẽ được lên bản đồ
            public bool Checked;
        }
        // camera đang vẽ trên bản đồ; chấm trên bản đồ (cả hai loại) tham chiếu bằng vị trí trong danh sách này
        readonly List<CameraEntry> shownCameras = new List<CameraEntry>();
        string cameraIconUrl;

        IEnumerable<CameraEntry> Cameras
        {
            get { return gridCameras.Rows.Cast<DataGridViewRow>().Select(r => (CameraEntry)r.Tag); }
        }

        void LoadCameras()
        {
            var points = new DiemGiamSatCollection();
            MonitorPointService.LoadDiemGiamSat_AnNinh(ref points);

            gridCameras.Rows.Clear();
            for (int i = 0; i < points.Count; i++)
            {
                var camera = new CameraEntry { PointCode = points[i].MaSoDiemGS, Name = points[i].MoTaDiemGS };
                if (string.IsNullOrWhiteSpace(camera.Name)) camera.Name = "ID " + points[i].ID;
                PointLatLng location;
                if (MapView.TryParsePoint(points[i].ViDo, points[i].KinhDo, out location))
                {
                    camera.Location = location;
                    camera.Checked = true;
                }

                string text = camera.Location.HasValue ? camera.Name : "⚠ " + camera.Name + " (" + Lang.T("chưa có tọa độ") + ")";
                DataGridViewRow row = gridCameras.Rows[gridCameras.Rows.Add(camera.Checked, text)];
                row.Tag = camera;
                row.Cells[colName.Index].ToolTipText = text + "\n" + Lang.T("Bấm để tới vị trí, bấm đúp để xem camera");
                if (!camera.Location.HasValue) row.DefaultCellStyle.ForeColor = row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(200, 110, 0);
            }
            gridCameras.ClearSelection();
            ShowCheckedCameras(true);
        }

        // vẽ các camera đang tích; fit: thu phóng cho vừa các camera
        void ShowCheckedCameras(bool fit)
        {
            UpdateCameraSummary();
            try
            {
                shownCameras.Clear();
                shownCameras.AddRange(Cameras.Where(c => c.Checked && c.Location.HasValue));

                Bitmap icon = Properties.Resources.blue;
                if (useOffline && cameraIconUrl == null)
                    using (var stream = new MemoryStream())
                    {
                        icon.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                        cameraIconUrl = "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
                    }

                List<CameraPoint> points = shownCameras.Select((c, i) => new CameraPoint
                {
                    index = i,
                    lat = c.Location.Value.Lat,
                    lng = c.Location.Value.Lng,
                    title = c.Name + ", \nID: " + c.PointCode,
                    icon = cameraIconUrl,
                    bitmap = icon
                }).ToList();

                if (useOffline)
                {
                    webMap.ShowCameras(points, fit);
                    return;
                }

                map.Overlays.Clear();
                markers.Clear();
                foreach (CameraPoint p in points)
                {
                    var marker = new GMarkerGoogle(new PointLatLng(p.lat, p.lng), p.bitmap)
                    {
                        ToolTipText = p.title,
                        Tag = p.index
                    };
                    marker.ToolTip = new GMapToolTip(marker)
                    {
                        Fill = new SolidBrush(Color.DarkBlue),
                        Foreground = new SolidBrush(Color.White),
                        Offset = new Point(30, -30),
                        Stroke = new Pen(new SolidBrush(Color.Red))
                    };
                    markers.Markers.Add(marker);
                }
                map.Overlays.Add(SovereigntyOverlay());
                map.Overlays.Add(markers);
                if (fit && markers.Markers.Count > 0) map.ZoomAndCenterMarkers("markers");
                RefreshMap();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong ShowCheckedCameras", ex);
            }
        }

        void UpdateCameraSummary()
        {
            int total = gridCameras.Rows.Count, shown = Cameras.Count(c => c.Checked);
            lblCameraCount.Text = "Camera (" + shown + "/" + total + ")";
            btnViewChecked.Enabled = shown > 0;

            // "Chọn tất cả" tính trên các dòng đang hiện sau khi lọc theo ô tìm
            List<CameraEntry> selectable = SelectableCameras().Select(r => (CameraEntry)r.Tag).ToList();
            int on = selectable.Count(c => c.Checked);
            chkAllCameras.Enabled = selectable.Count > 0;
            chkAllCameras.CheckState = on == 0 ? CheckState.Unchecked : on == selectable.Count ? CheckState.Checked : CheckState.Indeterminate;
        }

        List<DataGridViewRow> SelectableCameras()
        {
            return gridCameras.Rows.Cast<DataGridViewRow>().Where(r => r.Visible && ((CameraEntry)r.Tag).Location.HasValue).ToList();
        }

        private void txtCameraSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtCameraSearch.Text.Trim();
            gridCameras.CurrentCell = null; // dòng đang chọn thì không ẩn được
            foreach (DataGridViewRow row in gridCameras.Rows)
                row.Visible = key.Length == 0
                    || CultureInfo.CurrentCulture.CompareInfo.IndexOf(((CameraEntry)row.Tag).Name, key, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
            UpdateCameraSummary();
        }

        private void chkAllCameras_Click(object sender, EventArgs e)
        {
            bool check = chkAllCameras.CheckState != CheckState.Checked;
            foreach (DataGridViewRow row in SelectableCameras())
            {
                ((CameraEntry)row.Tag).Checked = check;
                row.Cells[colShow.Index].Value = check;
            }
            ShowCheckedCameras(false);
        }

        private void gridCameras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridCameras.Rows[e.RowIndex];
            var camera = (CameraEntry)row.Tag;
            if (!camera.Location.HasValue) return;

            if (e.ColumnIndex == colShow.Index)
            {
                camera.Checked = !camera.Checked;
                row.Cells[colShow.Index].Value = camera.Checked;
                ShowCheckedCameras(false);
                return;
            }

            // bấm tên camera đang ẩn: hiện nó rồi mới đưa bản đồ tới
            if (!camera.Checked)
            {
                camera.Checked = true;
                row.Cells[colShow.Index].Value = true;
                ShowCheckedCameras(false);
            }
            if (useOffline) webMap.FocusPoint(camera.Location.Value, MapView.EventZoom);
            else
            {
                map.Position = camera.Location.Value;
                map.Zoom = MapView.EventZoom;
            }
        }

        private void gridCameras_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colName.Index) return;
            OpenCameras(new List<CameraEntry> { (CameraEntry)gridCameras.Rows[e.RowIndex].Tag });
        }

        private void btnViewChecked_Click(object sender, EventArgs e)
        {
            List<CameraEntry> selected = Cameras.Where(c => c.Checked).ToList();
            if (selected.Count > 16)
            {
                MessageBox.Show(Lang.T("Chỉ xem được tối đa 16 camera cùng lúc. Hãy bỏ tích bớt camera."));
                return;
            }
            OpenCameras(selected);
        }

        static GMapOverlay SovereigntyOverlay()
        {
            var overlay = new GMapOverlay("sovereignty");
            AddIsland(overlay, new PointLatLng(16.5369, 111.6033), "Quần đảo Hoàng Sa\n(Đà Nẵng, Việt Nam)");
            AddIsland(overlay, new PointLatLng(8.63, 111.92), "Quần đảo Trường Sa\n(Khánh Hòa, Việt Nam)");
            return overlay;
        }

        static void AddIsland(GMapOverlay overlay, PointLatLng point, string text)
        {
            var marker = new GMarkerGoogle(point, GMarkerGoogleType.red_pushpin)
            {
                ToolTipText = text,
                ToolTipMode = MarkerTooltipMode.Always
            };
            marker.ToolTip = new GMapToolTip(marker)
            {
                Fill = new SolidBrush(Color.FromArgb(220, 230, 20, 20)),
                Foreground = new SolidBrush(Color.Yellow),
                Offset = new Point(10, -40),
                Stroke = new Pen(Color.Yellow, 2),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            overlay.Markers.Add(marker);
        }

        // mở một camera, hoặc lưới 4/9/16 camera
        void OpenCameras(int[] indexes)
        {
            OpenCameras(indexes.Where(i => i >= 0 && i < shownCameras.Count).Select(i => shownCameras[i]).ToList());
        }

        void OpenCameras(List<CameraEntry> selected)
        {
            if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
            try
            {
                if (selected.Count == 0 || selected.Count > 16) return;
                // lưới 9, 16 ô dùng luồng phụ cho nhẹ; camera nào không lấy được link thì báo, vẫn mở các camera còn lại
                bool subStream = selected.Count > 4;
                var cameras = new List<ObjectCamera>();
                var errors = new List<string>();
                foreach (CameraEntry camera in selected)
                    try
                    {
                        cameras.Add(new ObjectCamera
                        {
                            tenCam = camera.Name,
                            linkRTSP = AppState.configs.Repo.RecordingFiles.GetLiveStreamUrl(camera.PointCode, subStream)
                        });
                    }
                    catch (Exception ex)
                    {
                        AppLog.Add(LogType.Error, LogModule.Camera, "Không lấy được link xem camera", ex, new { pointCode = camera.PointCode });
                        errors.Add(camera.Name + ": " + ex.Message);
                    }
                if (errors.Count > 0) MessageBox.Show(string.Join("\n", errors));
                if (cameras.Count == 0) return;
                if (cameras.Count == 1)
                    using (var frm = new frmViewCamera { objectCamera = cameras[0] }) frm.ShowDialog();
                else if (cameras.Count <= 4)
                    using (var frm = new frmViewCamera4 { listObjectCameras = cameras }) frm.ShowDialog();
                else if (cameras.Count <= 9)
                    using (var frm = new frmViewCamera9 { listObjectCameras = cameras }) frm.ShowDialog();
                else
                    using (var frm = new frmViewCamera16 { listObjectCameras = cameras }) frm.ShowDialog();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không mở được camera từ bản đồ", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void map_OnMarkerDoubleClick(GMapMarker item, MouseEventArgs e)
        {
            if (item.Tag is int) OpenCameras(new[] { (int)item.Tag });
        }

        private void map_OnMapDrag()
        {

        }
        private void map_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void map_MouseUp(object sender, MouseEventArgs e)
        {
            if (map.SelectedArea.WidthLng > 0 && map.SelectedArea.HeightLat > 0)
            {
                int[] inside = markers.Markers.Where(m => m.Tag is int && map.SelectedArea.Contains(m.Position)).Select(m => (int)m.Tag).ToArray();
                if (inside.Length == 0) return;
                map.SelectedArea = new RectLatLng();
                OpenCameras(inside);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(chkIsChonNhieuCam.Checked)
                map.DragButton = MouseButtons.Right;
            else
                map.DragButton = MouseButtons.Left;

            map.SelectedArea = new RectLatLng();
            webMap.SetAreaSelect(chkIsChonNhieuCam.Checked);
        }

        private void cbxLoaiHienThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDienCanhBao();
        }
        private void DatLaiLayoutGiaoDienCanhBao()
        {
            try
            {
                TableLayoutColumnStyleCollection styles1 = tableLayoutPanelCanhBao.ColumnStyles;
                ColumnStyle styleKhuonMat = styles1[0];
                //camera
                styleKhuonMat.Width = 37;
                ColumnStyle styleBienSo = styles1[1];
                //bienso
                styleBienSo.Width = 37;
                ColumnStyle styleAnNinh = styles1[2];
                //bienso
                styleAnNinh.Width = 26;
                if (cbxLoaiHienThi.SelectedIndex == 0)
                {
                    //km + an
                    styleKhuonMat.Width = 33;
                    styleBienSo.Width = 33;
                    styleAnNinh.Width = 34;

                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 1)
                {
                    //km + bs
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 0;

                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 2)
                {
                    //km + an
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 50;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 3)
                {
                    //bs + an
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 50;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 4)
                {
                    styleKhuonMat.Width = 100;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 0;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 5)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 100;
                    styleAnNinh.Width = 0;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 6)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 100;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = true;
                }

            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDienCanhBao", ex);
            }

        }
        private void DatLaiLayoutGiaoDien()
        {
            try
            {
                cbxLoaiHienThi.Visible = chkHienCanhBao.Checked; // bộ lọc chỉ dùng cho phần cảnh báo

                TableLayoutRowStyleCollection styles1 = tableLayoutPanel1.RowStyles;
                RowStyle styleBanDoSo = styles1[0];
                styleBanDoSo.Height = 100;
                RowStyle styleCanhBao = styles1[1];
                styleCanhBao.Height = 0;

                if (chkHienCanhBao.Checked)
                {
                    styleBanDoSo.Height = 75;
                    styleCanhBao.Height = 25;
                    live.ReceiveFaces = true;
                    live.ReceivePlates = true;
                    live.ReceiveSecurity = true;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                else
                {
                    styleBanDoSo.Height = 100;
                    styleCanhBao.Height = 0;
                    live.ReceiveFaces = false;
                    live.ReceivePlates = false;
                    live.ReceiveSecurity = false;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                // mục đang chọn có thể không đổi (không phát sự kiện): chia cột theo mục đang chọn
                DatLaiLayoutGiaoDienCanhBao();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong DatLaiLayoutGiaoDien", ex);
            }

        }

        private void chkHienCanhBao_CheckedChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDien();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!HienThiBSWorker.IsBusy)
                HienThiBSWorker.RunWorkerAsync();
            if (!HienThiKMWorker.IsBusy)
                HienThiKMWorker.RunWorkerAsync();
            if (!HienThiANWorker.IsBusy)
                HienThiANWorker.RunWorkerAsync();
        }

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (live.Faces.Count > 0)
                    {
                        try
                        {
                            string data = (string)live.Faces.Dequeue();

                            MQTT_WebBaoCao_KM mqtt_WebBaoCao_KM = JsonConvert.DeserializeObject<MQTT_WebBaoCao_KM>(data);
                            if (mqtt_WebBaoCao_KM.isThemMoi)
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK)
                                {
                                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();


                                    flpKMCanhBao.Controls.Add(faceInfo);
                                    flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));

                                    if (flpKMCanhBao.Controls.Count >= 20)
                                    {
                                        flpKMCanhBao.Controls.RemoveAtAndDispose(flpKMCanhBao.Controls.Count - 1);
                                    }

                                    if (AppState.configs.thoiGianHienCanhBaoPopup > 0)
                                    {
                                        ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                        frm.ObjectKM.IdEvent = mqtt_WebBaoCao_KM.IDEvent;
                                        frm.ObjectKM.EventDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                        frm.CountDemNguoc = AppState.configs.thoiGianHienCanhBaoPopup;
                                        frm.ShowDialog();
                                    }
                                }                             
                            }
                            else
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK && flpKMCanhBao.Controls.Count > 0)
                                {
                                    foreach (Control controlKM in flpKMCanhBao.Controls)
                                    {
                                        //cap nhat vao control da co
                                        panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;


                                    }
                                }
                           

                            }
                        }
                        catch (Exception ex)
                        {
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiKMWorker_DoWork", ex);
                        }
                    }
                });
            }
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                BackgroundWorker worker = sender as BackgroundWorker;
                if (worker.CancellationPending) return;

                // chỉ hiện biển số đối chiếu thành công (khung cảnh báo)
                List<KetQuaObjectAI> items = LiveEventFeed.ReadBatch(livePlates.Plates, bs =>
                {
                    if (!bs.IsDoiChieuOK) return false;
                    bs.PathImageAIObj = ImageService.ConvertPathImageToNetworkLink(bs.PathImageAIObj, bs.IpMayXuLy);
                    bs.PathImagePhuongTien = ImageService.ConvertPathImageToNetworkLink(bs.PathImagePhuongTien, bs.IpMayXuLy);
                    bs.PathImageToanCanh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanh, bs.IpMayXuLy);
                    bs.PathImageToanCanhVeHinh = ImageService.ConvertPathImageToNetworkLink(bs.PathImageToanCanhVeHinh, bs.IpMayXuLy);
                    return true;
                });

                LiveEventFeed.ApplyOnUi(this, new[] { flpBSCanhBao }, items, (bs, after) =>
                {
                    panelBienSo ucBienSo = new panelBienSo();
                    ucBienSo.ObjectBS = bs;
                    LiveEventFeed.AddOnTop(flpBSCanhBao, ucBienSo, 20);
                });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiBSWorker_DoWork", ex);
            }
        }

        private void HienThiBSWorker_DoWork_old(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (live.Plates.Count > 0)
                    {
                        try
                        {
                            string data = (string)live.Plates.Dequeue();

                            MQTT_WebBaoCao_BS mqtt_WebBaoCao_BS = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(data);

                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();

                            ////faceInfo.Tag = i;
                            ////faceInfo.FaceImageFile = mqtt_WebBaoCao_BS.fileAnhBS;

                            ////faceInfo.fileAnh = mqtt_WebBaoCao_BS.fileAnhBS;
                            ////faceInfo.fileAnhGoc = mqtt_WebBaoCao_BS.fileAnh;
                            ////faceInfo.tblTenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");


                            ////faceInfo.IDEvent = kmtd.idEvent;
                            ////faceInfo.loaiBaoCao = 1;
                            ////faceInfo.tblTenBang = mqtt_WebBaoCao_BS..tenBang;
                            ////faceInfo.idElasticBienSo = mqtt_WebBaoCao_BS.bienSo;


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi trong HienThiBSWorker_DoWork_old", ex);
                        }
                    }
                });
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {



                });
            }
        }
    }
}
