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
using SilverSea.Databases;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmChonAnhKhuonMat3 : Form
    {
        public frmChonAnhKhuonMat3()
        {
            InitializeComponent();
        }

        private int indexAnhKM = 0;
        public int IndexAnhKM
        {
            get { return indexAnhKM; }
            set { indexAnhKM = value; }
        }

        private List<Bitmap> listAnhKM = new List<Bitmap>();
        public List<Bitmap> ListAnhKM
        {
            get { return listAnhKM; }
            set { listAnhKM = value; }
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
            //if (isWindowMaximized)
            //{
            //    this.Location = _normalWindowLocation;
            //    this.Size = _normalWindowSize;
            //    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            //    isWindowMaximized = false;
            //}
            //else
            //{
            //    _normalWindowSize = this.Size;
            //    _normalWindowLocation = this.Location;

            //    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
            //    this.Location = new Point(0, 0);
            //    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
            //    //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            //    isWindowMaximized = true;
            //}
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion


        private void frmEditPlateNumber_Load(object sender, EventArgs e)
        {
            try
            {
                if (listAnhKM.Count > 0)
                    picAnhKM1.Image = listAnhKM[0];
                if (listAnhKM.Count > 1)
                    picAnhKM2.Image = listAnhKM[1];
                if (listAnhKM.Count > 2)
                    picAnhKM3.Image = listAnhKM[2];
                if (listAnhKM.Count > 3)
                    picAnhKM4.Image = listAnhKM[3];
                if (listAnhKM.Count > 4)
                    picAnhKM5.Image = listAnhKM[4];
                if (listAnhKM.Count > 5)
                    picAnhKM6.Image = listAnhKM[5];
            }
            catch(Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void picAnhKM1_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 0;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM2_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 1;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM3_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 2;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM4_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 3;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM5_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 4;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM6_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 5;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM7_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 6;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM8_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 7;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM9_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 8;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM10_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 9;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM11_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 10;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM12_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 11;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM13_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 12;
            this.DialogResult = DialogResult.OK;
        }
        private void picAnhKM14_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 13;
            this.DialogResult = DialogResult.OK;
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picAnhKM15_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 14;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM16_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 15;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM17_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 16;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM18_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 17;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM19_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 18;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM20_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 19;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM21_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 20;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM22_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 21;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM23_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 22;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM24_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 23;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM25_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 24;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM26_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 25;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM27_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 26;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM28_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 27;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM29_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 28;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM30_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 29;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM31_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 30;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM32_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 31;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM33_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 32;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM34_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 33;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM35_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 34;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM36_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 35;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM37_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 36;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM38_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 37;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM39_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 38;
            this.DialogResult = DialogResult.OK;
        }

        private void picAnhKM40_DoubleClick(object sender, EventArgs e)
        {
            indexAnhKM = 39;
            this.DialogResult = DialogResult.OK;
        }
    }
}
