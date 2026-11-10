using SilverSea.Video.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STM_AnNinh.FormBaoCao
{
    public partial class frmCheckbox : Form
    {
        public frmCheckbox()
        {
            InitializeComponent();

            this.lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
            this.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
        }

        private string message = "";
        public string Message
        {
            set { message = value; }
        }
        private bool isMonitor2 = false;
        public bool IsMonitor2
        {
            get { return isMonitor2; }
            set { isMonitor2 = value; }
        }

        private int countTimeToExit = 0;
        public int CountTimeToExit
        {
            set { countTimeToExit = value; }
        }

        public bool BienSo
        {
            get { return chkBS.Checked; }
            set { chkBS.Checked = value; }
        }
        public bool MauBien
        {
            get { return chkMauBien.Checked; }
            set { chkMauBien.Checked = value; }
        }
        public bool LoaiXe
        {
            get { return chkLoaiXe.Checked; }
            set { chkLoaiXe.Checked = value; }
        }
        public bool MauXe
        {
            get { return chkMauXe.Checked; }
            set { chkMauXe.Checked = value; }
        }
        public bool ViTri
        {
            get { return chkViTri.Checked; }
            set { chkViTri.Checked = value; }
        }
        public bool HoTen
        {
            get { return chkHoTen.Checked; }
            set { chkHoTen.Checked = value; }
        }
        public bool VuViec
        {
            get { return chkVuViec.Checked; }
            set { chkVuViec.Checked = value; }
        }
        public bool IPMay
        {
            get { return chkIPMay.Checked; }
            set { chkIPMay.Checked = value; }
        }
        public bool PathBS
        {
            get { return chkPathBS.Checked; }
            set { chkPathBS.Checked = value; }
        }
        public bool PathTC
        {
            get { return chkPathTC.Checked; }
            set { chkPathTC.Checked = value; }
        }

        #region FOr customize form

        bool isTopPanelDragged = false;
        bool isLeftPanelDragged = false;
        bool isRightPanelDragged = false;
        bool isBottomPanelDragged = false;
        bool isTopBorderPanelDragged = false;
        bool isWindowMaximized = false;
        Point offset;
        Size _normalWindowSize;
        Point _normalWindowLocation = Point.Empty;


        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isTopPanelDragged = true;
                Point pointStartPosition = this.PointToScreen(new Point(e.X, e.Y));
                offset = new Point();
                offset.X = this.Location.X - pointStartPosition.X;
                offset.Y = this.Location.Y - pointStartPosition.Y;
            }
            else
            {
                isTopPanelDragged = false;
            }
            if (e.Clicks == 2)
            {
                isTopPanelDragged = false;
                _MaxButton_Click(sender, e);
            }
        }

        private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isTopPanelDragged)
            {
                Point newPoint = lblTieuDe.PointToScreen(new Point(e.X, e.Y));
                newPoint.Offset(offset);
                this.Location = newPoint;

                if (this.Location.X > 2 || this.Location.Y > 2)
                {
                    if (this.WindowState == FormWindowState.Maximized)
                    {
                        this.Location = _normalWindowLocation;
                        this.Size = _normalWindowSize;
                        //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
                        isWindowMaximized = false;
                    }
                }
            }
        }

        private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isTopPanelDragged = false;
            if (this.Location.Y <= 5)
            {
                if (!isWindowMaximized)
                {
                    _normalWindowSize = this.Size;
                    _normalWindowLocation = this.Location;

                    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
                    this.Location = new Point(0, 0);
                    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
                    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
                    isWindowMaximized = true;
                }
            }
        }


        private void _CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _MaxButton_Click(object sender, EventArgs e)
        {
            if (isWindowMaximized)
            {
                this.Location = _normalWindowLocation;
                this.Size = _normalWindowSize;
                //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
                isWindowMaximized = false;
            }
            else
            {
                _normalWindowSize = this.Size;
                _normalWindowLocation = this.Location;

                Rectangle rect = Screen.PrimaryScreen.WorkingArea;
                this.Location = new Point(0, 0);
                this.Size = new System.Drawing.Size(rect.Width, rect.Height);
                //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
                isWindowMaximized = true;
            }
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion
        private void frmCheckbox_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            timer1.Stop();

            if (countTimeToExit > 0)
            {
                timer1.Start();
            }

            if (isMonitor2)
            {
                Screen[] sc = Screen.AllScreens;  // monitor 1 is sc[0], monitor 2 is sc[1]...
                if (sc.Length > 1)
                {
                    Point p = new Point(sc[1].Bounds.Location.X + (sc[1].WorkingArea.Width - this.Width) / 2, (sc[1].WorkingArea.Height - this.Height) / 2);
                    this.Location = p;
                }
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
        }

        private int index = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                index++;
                btnOK.SafeInvoke(d => d.Text = "OK (" + index.ToString() + ")");
                if (index >= countTimeToExit)
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }
    }
}
