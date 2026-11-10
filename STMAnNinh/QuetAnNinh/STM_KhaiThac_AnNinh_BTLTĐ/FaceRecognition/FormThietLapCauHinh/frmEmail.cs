using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using SilverSea.AccessControl;
using SilverSea.IODevice;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmEmail : Form
    {
        private string[] Adam40XXModel = new string[] { "Adam4050", "Adam4051", "Adam4052", "Adam4053", "Adam4055", "Adam4056S", "Adam4056SO", "Adam4060", "Adam4068", "Adam4069" };
        private string[] Adam50xxModel = new string[] { "Adam5050", "Adam5051", "Adam5052", "Adam5055", "Adam5056", "Adam5060", "Adam5068", "Adam5069" };
        private string[] Adam60xxModel = new string[] { "Adam6050", "Adam6050W", "Adam6051", "Adam6051W", "Adam6052", "Adam6055", "Adam6060", "Adam6060W", "Adam6066", "Adam6024" };

        private string ioDeviceName = "IO Device";
        public string IODeviceName
        {
            get { return ioDeviceName; }
            set { ioDeviceName = value; }
        }

        private int deviceID = 1;
        public int DeviceID
        {
            get { return deviceID; }
            set { deviceID = value; }
        }

        private int ioDeviceType = 0;
        public int IODeviceType
        {
            get { return ioDeviceType; }
            set { ioDeviceType = value; }
        }

        private string ioDeviceModel = "Adam6060";
        public string IODeviceModel
        {
            get { return ioDeviceModel; }
            set { ioDeviceModel = value; }
        }

        private CommunicationType commType = CommunicationType.Serial;
        public CommunicationType CommType
        {
            get { return commType; }
            set { commType = value; }
        }

        private string comPort = "";
        public string ComPort
        {
            get { return comPort; }
            set { comPort = value; }
        }

        private int baudRate = 9600;
        public int BaudRate
        {
            get { return baudRate; }
            set { baudRate = value; }
        }

        private int ioIndex = 0;
        public int IOIndex
        {
            get { return ioIndex; }
            set { ioIndex = value; }
        }

        private int ioNormalState = 0; // 0 = open, 1 = close
        public int IONormalState
        {
            get { return ioNormalState; }
            set { ioNormalState = value; }
        }

        private string description = "";
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public frmEmail()
        {
            InitializeComponent();

            CustomizeForm();
            this.Height = this.Height - 35;
            this.Width = this.Width - 10;
        }


        private void frmReader_Load(object sender, EventArgs e)
        {
            //txtReaderName.Text = ioDeviceName;
            //numDeviceID.Value = deviceID;

            cbxReaderType.SelectedIndex = ioDeviceType;
            //cbxDeviceModel.Text = ioDeviceModel;
            //cbxCommType.SelectedIndex = (int)commType;
            //cbxNormalState.SelectedIndex = ioNormalState;

            //if (cbxCommType.SelectedIndex == 0)
            //{
            //    grxSerial.Enabled = true;
            //    grxTCPIP.Enabled = false;
            //    cbxCOM.Text = comPort;
                //cbxBaudRate.Text = baudRate.ToString();
            //}
            //else
            //{
            //    grxSerial.Enabled = false;
            //    grxTCPIP.Enabled = true;
            //    txtIPAddress.Text = comPort;
            //    txtPortNumber.Text = baudRate.ToString();
            //}

            //txtSMTP.Text = description;

            UpdateState();
        }

        private void cbxCommType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateState();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //ioDeviceName = txtReaderName.Text;
            //deviceID = Convert.ToInt32(numDeviceID.Value);
            //ioDeviceType = cbxReaderType.SelectedIndex;
            //ioDeviceModel = cbxDeviceModel.Text;
            //commType = CommunicationTypes.GetType(cbxCommType.SelectedIndex);
            //ioNormalState = cbxNormalState.SelectedIndex;
            //if (cbxCommType.SelectedIndex == 0)
            //{
                //if (cbxCOM.Text == "")
                //{
                //    MessageBox.Show("Bạn hãy chọn cổng COM.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                //comPort = cbxCOM.Text;
                //baudRate = Convert.ToInt32(cbxBaudRate.Text);
            //}
            //else
            //{
            //    comPort = txtIPAddress.Text;
            //    baudRate = Convert.ToInt32(txtPortNumber.Text);
            //}

            description = txtSMTP.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void UpdateState()
        {
            //if (cbxCommType.SelectedIndex == 0)
            //{
            //    grxSerial.Enabled = true;
            //    grxTCPIP.Enabled = false;

                if (txtSMTP.Text != "" && txtAcc.Text != "" && txtEmail.Text != "" && txtMailNhan.Text != "" && txtName.Text != "" && txtPass.Text != "" && txtPort.Text != "")
                btnOK.Enabled = true;
            else
                btnOK.Enabled = false;
            //}
            //else
            //{
            //    grxSerial.Enabled = false;
            //    grxTCPIP.Enabled = true;

            //    if (txtReaderName.Text != "" && txtIPAddress.Text != "" && txtPortNumber.Text != "")
            //        btnOK.Enabled = true;
            //    else
            //        btnOK.Enabled = false;
            //}
        }

        private void txtPortNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtReaderName_TextChanged(object sender, EventArgs e)
        {
            UpdateState();
        }

        private void cbxReaderType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cbxDeviceModel.Items.Clear();
            if (cbxReaderType.SelectedIndex == 0) // adam60xx
            {
                txtSMTP.Text = "smtp.gmail.com";
                txtPort.Text = "587";
                cbxSSL.Checked = true;
                txtSMTP.Enabled = false;
                txtPort.Enabled = false;
                cbxSSL.Enabled = false;
            }
            else if (cbxReaderType.SelectedIndex == 1) // adam50xx
            {
                txtSMTP.Text = "smtp.mail.yahoo.com";
                txtPort.Text = "587";
                cbxSSL.Checked = false;
                txtSMTP.Enabled = false;
                txtPort.Enabled = false;
                cbxSSL.Enabled = false;
            }
            else if (cbxReaderType.SelectedIndex == 2)
            {
                txtSMTP.Text = "smtp.live.com";
                txtPort.Text = "25";
                cbxSSL.Checked = true;
                txtSMTP.Enabled = false;
                txtPort.Enabled = false;
                cbxSSL.Enabled = false;
            }
            else if (cbxReaderType.SelectedIndex == 3)
            {
                cbxSSL.Checked = true;
                txtSMTP.Enabled = true;
                txtPort.Enabled = true;
                cbxSSL.Enabled = true;
            }
            //else if (cbxReaderType.SelectedIndex == 4)
            //{
            //    cbxDeviceModel.Items.Add("TSA");
            //    cbxDeviceModel.SelectedIndex = 0;
            //    cbxCommType.SelectedIndex = 0;
            //    cbxCommType.Enabled = false;
            //}

            UpdateState();
        }

        #region Sửa form
        private int borderSize = 3;
        private Size formSize;

        private void CustomizeForm()
        {
            _MinButton.BZBackColor = lblTieuDe.BackColor;
            _MaxButton.BZBackColor = lblTieuDe.BackColor;
            _CloseButton.BZBackColor = lblTieuDe.BackColor;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            this.BackColor = StaticPool.SilverSeaColors.Color_MainFormBackground;//Border color
            this.Padding = new Padding(borderSize); //Border size
            this.Resize += new System.EventHandler(this.ResizeForm);

            this._MinButton.Click += new System.EventHandler(this._MinButton_Click);
            this._MaxButton.Click += new System.EventHandler(this._MaxButton_Click);
            this._CloseButton.Click += new System.EventHandler(this._CloseButton_Click);

            this._MinButton.Visible = false;
            this._MaxButton.Visible = false;
            // this._CloseButton.Visible = false;

            lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTitleBar_MouseDown);

        }

        private void _CloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _MaxButton_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Maximized;
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = formSize;
                _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            }
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void ResizeForm(object sender, EventArgs e)
        {
            switch (this.WindowState)
            {
                case FormWindowState.Maximized: //Maximized form (After)
                    this.Padding = new Padding(8, 8, 8, 8);
                    break;
                case FormWindowState.Normal: //Restored form (After)
                    if (this.Padding.Top != borderSize)
                        this.Padding = new Padding(borderSize);
                    break;
            }
        }

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        //Overridden methods
        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
            const int SC_RESTORE = 0xF120; //Restore form (Before)
            const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
            const int resizeAreaSize = 10;

            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Represents the client area of the window
            const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
            const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
            const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
            const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
            const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
            const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
            const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
            const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right

            ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>

            if (m.Msg == WM_NCHITTEST)
            { //If the windows m is WM_NCHITTEST
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
                {
                    if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
                        Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          

                        if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
                        {
                            if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
                                m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
                                m.Result = (IntPtr)HTTOP; //Resize vertically up
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTTOPRIGHT;
                        }
                        else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
                                m.Result = (IntPtr)HTBOTTOM;
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTBOTTOMRIGHT;
                        }
                    }
                }
                return;
            }
            #endregion

            //Remove border and keep snap window
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }

            //Keep form size when it is minimized and restored. Since the form is resized because it takes into account the size of the title bar and borders.
            if (m.Msg == WM_SYSCOMMAND)
            {
                /// <see cref="https://docs.microsoft.com/en-us/windows/win32/menurc/wm-syscommand"/>
                /// Quote:
                /// In WM_SYSCOMMAND messages, the four low - order bits of the wParam parameter 
                /// are used internally by the system.To obtain the correct result when testing 
                /// the value of wParam, an application must combine the value 0xFFF0 with the 
                /// wParam value by using the bitwise AND operator.
                int wParam = (m.WParam.ToInt32() & 0xFFF0);

                if (wParam == SC_MINIMIZE)  //Before
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE)// Restored form(Before)
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }

        #endregion
    }
}