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
using SilverSea.VXVideoPlayer;
using STM_KhaiThac_AnNinh.Forms.CameraView;
using STM_KhaiThac_AnNinh.Core.Security;
using STM_KhaiThac_AnNinh.Models.Settings;

namespace STM_KhaiThac_AnNinh.Controls.Devices
{
    public partial class CameraControl : UserControl
    {
        public bool isChoPhepKichDup = true;
        public ObjectCamera ob = new ObjectCamera();
        public CameraControl()
        {
            InitializeComponent();
            Lang.Apply(this);
        }
        VXVideoPlayer vxVideoPayer1 = null;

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
                lblTieuDe.Text = ob.tenCam;
                // đường dẫn tương đối: trình nạp FFmpeg dùng API ANSI, để tự nó ghép đường dẫn đầy đủ thì hỏng khi thư mục cài có dấu tiếng Việt
                Utils.RegisterFFmpeg(@"FFmpeg\x64");
                vxVideoPayer1 = new VXVideoPlayer();
                vxVideoPayer1.Dock = DockStyle.Fill;
                panel1.Controls.Add(vxVideoPayer1);
                vxVideoPayer1.MediaURL = ob.linkRTSP;
                vxVideoPayer1.EnableAudio = true;
                vxVideoPayer1.EnableHWDecoding = true;
                vxVideoPayer1.EnableNoBuffer = false;
                vxVideoPayer1.MouseWheel += VxVideoPayer_MouseWheel;
                vxVideoPayer1.MouseDown += VxVideoPayer_MouseDown;
                vxVideoPayer1.MouseMove += VxVideoPayer_MouseMove;
                vxVideoPayer1.MouseUp += VxVideoPayer_MouseUp;

                vxVideoPayer1.Play();
            }
            catch (Exception ex)
            {
                Core.Logging.AppLog.Add(Core.Logging.LogType.Error, Core.Logging.LogModule.Camera, "Không mở được trình phát camera", ex);
                MessageBox.Show(ex.ToString());
            }
        }

        int panClickX = -1, panClickY = -1, panPrevX = -1, panPrevY = -1;
        private void VxVideoPayer_MouseUp(object sender, MouseEventArgs e)
        {
            panClickX = -1; panClickY = -1;

            endPos.X = e.X;
            endPos.Y = e.Y;
            drawing = false;

            startPos.X = 0;
            startPos.Y = 0;
            endPos.X = 0;
            endPos.Y = 0;
            vxVideoPayer1.RectangleZoom = Rectangle.Empty;

        }

        public void StopCam()
        {
            if (vxVideoPayer1 != null)
            {
                vxVideoPayer1.Stop();
                vxVideoPayer1.Dispose();
            }
        }

        private void VxVideoPayer_MouseMove(object sender, MouseEventArgs e)
        {
            if (panClickX != -1)
            {
                vxVideoPayer1.PanXOffset = panPrevX + e.X - panClickX;
                vxVideoPayer1.PanYOffset = panPrevY + e.Y - panClickY;
            }


            if (drawing)
            {
                int x = e.X;
                int y = e.Y;

                Rectangle rc = this.vxVideoPayer1.ClientRectangle;

                x = x > rc.Right ? rc.Right : x;
                x = x < rc.Left ? rc.Left : x;
                y = y > rc.Bottom ? rc.Bottom : y;
                y = y < rc.Top ? rc.Top : y;

                endPos.X = x;
                endPos.Y = y;
            }
        }

        private Point startPos = new Point();
        private Point endPos = new Point();
        private bool drawing = false;

        private void btnHome_Click(object sender, EventArgs e)
        {
            zoomRatio = 0;
            vxVideoPayer1.ResetDPTZ();
        }

        private void VxVideoPayer_MouseDown(object sender, MouseEventArgs e)
        {
            if (panClickX == -1)
            {
                panClickX = e.X;
                panClickY = e.Y;
                panPrevX = vxVideoPayer1.PanXOffset;
                panPrevY = vxVideoPayer1.PanYOffset;
            }


            startPos.X = e.X;
            startPos.Y = e.Y;
            endPos.X = e.X;
            endPos.Y = e.Y;


            drawing = false;

        }
        int zoomRatio = 0;
        private void VxVideoPayer_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta == 0) return;

            zoomRatio += e.Delta > 0 ? 15 : -15;
            if (zoomRatio < 0)
                zoomRatio = 0;
            vxVideoPayer1.SetZoom(zoomRatio);
        }
    }
}
