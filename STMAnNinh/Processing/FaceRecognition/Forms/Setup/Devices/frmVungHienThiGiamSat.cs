using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.IO;
using SilverSea.Video.Tools;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Setup.Devices
{    
    public partial class frmVungHienThiGiamSat : Form
    {
        public List<Point> polyGioiHan = new List<Point>();
    
        private Point[] m_aPolygon;
        private Point[] m_aPolygon_anhLon;
        private ArrayList m_alSelectedPts = new ArrayList();

        private Pen m_PolygonPen = new Pen(Color.Blue, 2);
        private SolidBrush[] m_aBrushes = new SolidBrush[]
        {
            new SolidBrush(Color.Blue),
            new SolidBrush(Color.Red),
            new SolidBrush(Color.Green)
        };

        public frmVungHienThiGiamSat()
        {
            InitializeComponent();
            btnVeHinh.Size = btnClean.Size = new System.Drawing.Size(88, 27);
       }

        private Camera currentCamera = null;
        public Camera CurrentCamera
        {
            get { return currentCamera; }
            set { currentCamera = value; }
        }

        private void pnlDraw_Paint(object sender, PaintEventArgs e)
        {
            if (m_aPolygon != null)
            {
                if (m_aPolygon.Length > 0)
                {
                    Graphics gfx = e.Graphics;
                    gfx.DrawPolygon(m_PolygonPen, m_aPolygon);
                }
            }
        }

        private void DrawCross(int x, int y)
        {
            Graphics gfx = pnlDraw.CreateGraphics();
            Point startPt = new Point(x - 2, y);
            Point endPt = new Point(x + 2, y);
            gfx.DrawLine(Pens.Red, startPt, endPt);

            startPt = new Point(x, y - 2);
            endPt = new Point(x, y + 2);
            gfx.DrawLine(Pens.Red, startPt, endPt);
        }

        private void pnlDraw_MouseUp(object sender, MouseEventArgs e)
        {
            Point clickedPt = new Point(e.X, e.Y);
            m_alSelectedPts.Add(clickedPt);
            DrawCross(e.X, e.Y);
        }

        private void ReadSelectedData()
        {
            if (m_alSelectedPts.Count < 3)
                MessageBox.Show(StaticPool.language != "en-US" ? "Phải có ít nhất 3 điểm!" : "Must have at least 3 points!", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                m_aPolygon = new Point[m_alSelectedPts.Count];
                m_aPolygon_anhLon = new Point[m_alSelectedPts.Count];
                for (int i = 0; i < m_alSelectedPts.Count; i++)
                {
                    m_aPolygon[i] = (Point)m_alSelectedPts[i];
                    m_aPolygon_anhLon[i] = new Point(m_aPolygon[i].X*widthBmp/640, m_aPolygon[i].Y*heightBmp/480);
                }
            }
        }

        private void DrawOuterPolygon(Point[] m_aPolygon)
        {
            if (m_aPolygon != null)
            {
                if (m_aPolygon.Length > 0)
                {
                    Graphics gfx = this.pnlDraw.CreateGraphics();
                    gfx.DrawPolygon(m_PolygonPen, m_aPolygon);
                }
            }
        }

        private void btnVeHinh_Click(object sender, EventArgs e)
        {
            ReadSelectedData();
            DrawOuterPolygon(m_aPolygon);
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            currentCamera.MotionPolygonPointString = "";
            m_aPolygon = new Point[0];
            m_aPolygon_anhLon = new Point[0];
            m_alSelectedPts.Clear();
            pnlDraw.CreateGraphics().Clear(pnlDraw.BackColor);
            Invalidate();

            pnlDraw.BackgroundImage = currentCamera.GetCurrentVideoFrame();
        }

        int widthBmp = 1;
        int heightBmp = 1;
        private void frmVungHienThiDeVach_Load(object sender, EventArgs e)
        {
            try
            {
                Bitmap bmp = currentCamera.GetCurrentVideoFrame();
                if (bmp != null)
                {
                    pnlDraw.BackgroundImage = new Bitmap(bmp);
                    widthBmp = bmp.Width;
                    heightBmp = bmp.Height;

                    List<Point> polyVungCam_anhNho = new List<Point>();

                    for (int i = 0; i < polyGioiHan.Count; i++)
                    {
                        polyVungCam_anhNho.Add(new Point(polyGioiHan[i].X * 640 / widthBmp, polyGioiHan[i].Y * 480 / heightBmp));
                    }

                    if (polyVungCam_anhNho.Count > 0)
                    {
                        m_aPolygon = polyVungCam_anhNho.ToArray();                        
                    }
                }
                else
                {
                    MessageBox.Show("không có ảnh");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(UserError.Text(ex));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {            
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Vẽ đủ >= 3 điểm mới: ReadSelectedData chuyển điểm click sang mảng ảnh lớn.
            // Nếu không đủ điểm, ReadSelectedData chỉ hiện cảnh báo và giữ nguyên trạng
            // thái đã vẽ (m_aPolygon_anhLon) — không ghi vùng mới, nhưng cũng không làm
            // mất vùng vừa "Xóa" rồi.
            if (m_alSelectedPts.Count >= 3)
            {
                ReadSelectedData();
                if (m_aPolygon_anhLon != null && m_aPolygon_anhLon.Count() >= 3)
                    polyGioiHan = m_aPolygon_anhLon.ToList();
            }
            else if (m_alSelectedPts.Count == 0 && m_aPolygon != null && m_aPolygon.Length == 0)
            {
                // Đã bấm "Xóa" (btnClean) rồi Lưu: xóa thật, không giữ vùng cũ.
                polyGioiHan = new List<Point>();
            }
            else
            {
                ReadSelectedData();
            }

            STM_AnNinh.Core.Logging.ActivityLog.Record("camera", "camera.layout", "Lưu vùng hiển thị giám sát", permission: "camera.manage");
            this.DialogResult = DialogResult.OK;
        }
    }
}
