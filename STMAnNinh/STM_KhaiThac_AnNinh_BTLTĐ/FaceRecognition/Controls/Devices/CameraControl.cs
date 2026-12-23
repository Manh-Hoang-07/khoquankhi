using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using Camera = SilverSea.Video.Tools.Camera;
using SilverSea.VXVideoPlayer;
using STM_KhaiThac_AnNinh.Forms.CameraView;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Core.Video;
using STM_KhaiThac_AnNinh.Models.Settings;
using STM_KhaiThac_AnNinh.Core.Common;

namespace STM_KhaiThac_AnNinh.Controls.Devices
{
    public partial class CameraControl : UserControl
    {
        public bool isChoPhepKichDup = true;
        public bool useSubStream;   // lưới nhiều ô: xem luồng phụ cho nhẹ
        public ObjectCamera ob = new ObjectCamera();
        public CameraControl()
        {
            InitializeComponent();
            Lang.Apply(this);
            toolTip.SetToolTip(btnHome, Lang.T(toolTip.GetToolTip(btnHome)));   // Lang.Apply không đi tới tooltip
        }
        Camera camera;
        VXVideoPlayer player;       // trình phát nằm trong khung video, null nếu camera dùng loại trình phát khác
        int zoomRatio;
        Point panStart, panOffset;
        bool panning;

        private void kichDupChuot(object sender, EventArgs e)
        {
            if (isChoPhepKichDup)
            {
                if (!PermissionGuard.Demand(PermissionGuard.VideoView)) return;
                frmViewCamera frm = new frmViewCamera();
                frm.objectCamera = ob;
                frm.ShowDialog();
            }
        }

        private void CameraControl_Load(object sender, EventArgs e)
        {
            try
            {
                btnFullScreen.Visible = isChoPhepKichDup;
                btnHome.Visible = false;
                lblTieuDe.Text = ob.tenCam;
                // trình nạp FFmpeg nhận đường dẫn tương đối (API ANSI, thư mục cài có dấu tiếng Việt thì đường dẫn đầy đủ hỏng);
                // hộp thoại mở / lưu file làm đổi thư mục làm việc nên đặt lại trước khi nạp
                Environment.CurrentDirectory = Application.StartupPath;
                Utils.RegisterFFmpeg(@"FFmpeg\x64");

                camera = LiveCameraFactory.Create(ob.settings);
                if (useSubStream) LiveCameraFactory.UseSubStream(camera);
                camera.CameraError += camera_CameraError;
                camera.Start();

                var view = camera.videoSourcePlayer as Control;
                if (view == null) throw new UserMessageException(Lang.T("Không tạo được trình phát cho loại camera này."));
                view.Dock = DockStyle.Fill;
                view.DoubleClick += kichDupChuot;
                panel1.Controls.Add(view);
                EnableZoom(view);
            }
            catch (System.Runtime.InteropServices.COMException ex) when (ex.ErrorCode == unchecked((int)0x80040154))
            {
                ShowFailure(Lang.T("Máy này chưa cài trình xem camera NVRMediaViewer (ActiveX) mà loại camera này cần. Cài giống máy chạy phần mềm nhận dạng."), ex);
            }
            catch (Exception ex)
            {
                ShowFailure(UserError.Text(ex), ex);
            }
        }

        // báo ngay trong ô camera: mở nhiều camera thì không bật hàng loạt hộp thoại
        void ShowFailure(string message, Exception ex)
        {
            Core.Logging.AppLog.Add(Core.Logging.LogType.Error, Core.Logging.LogModule.Camera, "Không mở được trình phát camera", ex, new { camera = ob.tenCam });
            var label = new Label { Dock = DockStyle.Fill, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Text = message };
            panel1.Controls.Add(label);
            label.BringToFront();
        }

        private void camera_CameraError(object sender, string errorString)
        {
            Core.Logging.AppLog.Add(Core.Logging.LogType.Error, Core.Logging.LogModule.Camera, "Lỗi camera khi xem trực tiếp", data: new { camera = ob.tenCam, error = errorString });
        }

        // lăn chuột phóng to, giữ chuột kéo hình, nút trên thanh tiêu đề đưa về toàn cảnh
        void EnableZoom(Control view)
        {
            player = view.Controls.OfType<VXVideoPlayer>().FirstOrDefault();
            if (player == null) return;
            btnHome.Visible = true;
            player.MouseWheel += (s, e) =>
            {
                if (e.Delta == 0) return;
                zoomRatio = Math.Max(0, zoomRatio + (e.Delta > 0 ? 15 : -15));
                player.SetZoom(zoomRatio);
            };
            player.MouseDown += (s, e) =>
            {
                panning = true;
                panStart = e.Location;
                panOffset = new Point(player.PanXOffset, player.PanYOffset);
            };
            player.MouseMove += (s, e) =>
            {
                // nháy đúp mở hộp thoại thì có thể không nhận được MouseUp, nên xét cả nút chuột còn giữ không
                if (!panning || e.Button == MouseButtons.None) return;
                player.PanXOffset = panOffset.X + e.X - panStart.X;
                player.PanYOffset = panOffset.Y + e.Y - panStart.Y;
            };
            player.MouseUp += (s, e) => panning = false;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (player == null) return;
            zoomRatio = 0;
            player.ResetDPTZ();
        }

        public void StopCam()
        {
            if (camera == null) return;
            try
            {
                camera.CameraError -= camera_CameraError;
                var view = camera.videoSourcePlayer as Control;
                if (view != null) panel1.Controls.Remove(view);
                camera.SignalToStop();
                camera.Stop();
                if (view != null) view.Dispose();
            }
            catch (Exception ex)
            {
                Core.Logging.AppLog.Add(Core.Logging.LogType.Error, Core.Logging.LogModule.Camera, "Lỗi dừng camera", ex, new { camera = ob.tenCam });
            }
            camera = null;
            player = null;
        }
    }
}
