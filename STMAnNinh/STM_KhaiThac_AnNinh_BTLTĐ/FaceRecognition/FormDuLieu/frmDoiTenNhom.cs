using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SilverSea.AccessControl;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmDoiTenNhom : Form
    {     
        public string DatTieuDe
        {
            set
            {
                lblTieuDe.Text = value;
            }
        }
        public string TenNhomCu
        {
            set
            {
                lblTenNhomHienTai.Text = value;
            }
        }
        private string tenNhomMoi = "";
        public string TenNhomMoi
        {
            get { return tenNhomMoi; }
            set
            {
                tenNhomMoi = value;
            }
        }



        public frmDoiTenNhom()
        {
            InitializeComponent();

            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

            this.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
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
                        // _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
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

        // form load
        private void frmTicket_Load(object sender, EventArgs e)
        {
            if (MainForm.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cbxNhom.Items.Add(MainForm.configs.dsNhom[i]);
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            tenNhomMoi = cbxNhom.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();          
        }



        private void frmTicket_FormClosing(object sender, FormClosingEventArgs e)
        {

        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}