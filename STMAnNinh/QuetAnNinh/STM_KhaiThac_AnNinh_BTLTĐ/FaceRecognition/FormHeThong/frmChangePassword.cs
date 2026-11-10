using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
            //#region Sửa form
            //lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
            //#endregion
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {


            btnOK.Enabled = MainForm.configs.currentUser != null;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtOldPassword.Text != MainForm.configs.currentUser.Password)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Mật khẩu cũ không đúng." : "The old password is incorrect", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text != txtConfirmNewPassword.Text)
            {
                MessageBox.Show(StaticPool.language != "en-US" ? "Xác nhận lại mật khẩu mới không đúng. Hãy nhập lại mật khẩu mới." : "Confirm the new password is incorrect. Please re-enter the new password.", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MainForm.configs.ChangePassword(txtNewPassword.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }


        //#region For customize form
        //bool isTopPanelDragged = false;
        //bool isWindowMaximized = false;
        //Point offset;
        //Size _normalWindowSize;
        //Point _normalWindowLocation = Point.Empty;


        //private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        isTopPanelDragged = true;
        //        Point pointStartPosition = this.PointToScreen(new Point(e.X, e.Y));
        //        offset = new Point();
        //        offset.X = this.Location.X - pointStartPosition.X;
        //        offset.Y = this.Location.Y - pointStartPosition.Y;
        //    }
        //    else
        //    {
        //        isTopPanelDragged = false;
        //    }
        //    if (e.Clicks == 2)
        //    {
        //        isTopPanelDragged = false;
        //        //_MaxButton_Click(sender, e);
        //    }
        //}

        //private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (isTopPanelDragged)
        //    {
        //        Point newPoint = lblTieuDe.PointToScreen(new Point(e.X, e.Y));
        //        newPoint.Offset(offset);
        //        this.Location = newPoint;

        //        if (this.Location.X > 2 || this.Location.Y > 2)
        //        {
        //            if (this.WindowState == FormWindowState.Maximized)
        //            {
        //                this.Location = _normalWindowLocation;
        //                this.Size = _normalWindowSize;
        //                //_MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
        //                isWindowMaximized = false;
        //            }
        //        }
        //    }
        //}

        //private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        //{
        //    isTopPanelDragged = false;
        //    if (this.Location.Y <= 5)
        //    {
        //        if (!isWindowMaximized)
        //        {
        //            _normalWindowSize = this.Size;
        //            _normalWindowLocation = this.Location;

        //            Rectangle rect = Screen.PrimaryScreen.WorkingArea;
        //            this.Location = new Point(0, 0);
        //            this.Size = new System.Drawing.Size(rect.Width, rect.Height);
        //            //_MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
        //            isWindowMaximized = true;
        //        }
        //    }
        //}


        //private void _CloseButton_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}


        //#endregion


    }
}