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
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Setup.Devices
{
    public partial class frmIODevice : Form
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

        public frmIODevice()
        {
            InitializeComponent();
        }


        private void frmReader_Load(object sender, EventArgs e)
        {
            txtReaderName.Text = ioDeviceName;
            StaticPool.SetValue(numDeviceID, deviceID);

            // COM nằm dưới ô mạng trong Designer cho dễ sửa; lúc chạy hai phần dùng chung một chỗ
            int freed = panelMore.Top - panelCom.Top;
            panelCom.Location = panelTcp.Location;
            panelMore.Top -= freed;
            panelFooter.Top -= freed;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - freed);

            cbxReaderType.SelectedIndex = ioDeviceType;
            cbxDeviceModel.Text = ioDeviceModel;
            cbxNormalState.SelectedIndex = ioNormalState;
            // loại thiết bị chỉ có một kiểu kết nối thì giữ kiểu đó, không lấy theo giá trị đã lưu
            if (rdoCom.Enabled && rdoTcp.Enabled)
                IsSerial = commType == CommunicationType.Serial;
            else
                UpdateState();

            if (commType == CommunicationType.Serial)
            {
                cbxCOM.Text = comPort;
                cbxBaudRate.Text = baudRate.ToString();
            }
            else
            {
                txtIPAddress.Text = comPort;
                txtPortNumber.Text = baudRate.ToString();
            }
            if (cbxBaudRate.SelectedIndex < 0) cbxBaudRate.Text = "9600";

            txtDescription.Text = description;

            UpdateState();
        }

        private void rdoConnection_CheckedChanged(object sender, EventArgs e)
        {
            UpdateState();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            ioDeviceName = txtReaderName.Text;
            deviceID = Convert.ToInt32(numDeviceID.Value);
            ioDeviceType = cbxReaderType.SelectedIndex;
            ioDeviceModel = cbxDeviceModel.Text;
            commType = CommunicationTypes.GetType(IsSerial ? 0 : 1);
            ioNormalState = cbxNormalState.SelectedIndex;
            if (IsSerial)
            {
                if (cbxCOM.Text == "")
                {
                    MessageBox.Show(StaticPool.language != "en-US" ? "Bạn hãy chọn cổng COM." : "Please select COM port", StaticPool.Information, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                comPort = cbxCOM.Text;
                baudRate = Convert.ToInt32(cbxBaudRate.Text);
            }
            else
            {
                comPort = txtIPAddress.Text;
                baudRate = Convert.ToInt32(txtPortNumber.Text);
            }

            description = txtDescription.Text;

            STM_AnNinh.Core.Logging.ActivityLog.Record("device", "device.io.save", "Lưu thiết bị IO", permission: "camera.manage");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>Đang chọn kết nối qua cổng COM (ngược lại là qua mạng).</summary>
        private bool IsSerial
        {
            get { return rdoCom.Checked; }
            set
            {
                rdoCom.Checked = value;
                rdoTcp.Checked = !value;
            }
        }

        private void UpdateState()
        {
            panelCom.Visible = IsSerial;
            panelTcp.Visible = !IsSerial;

            btnOK.Enabled = txtReaderName.Text != "" && (IsSerial
                ? cbxCOM.Text != "" && cbxBaudRate.Text != ""
                : txtIPAddress.Text != "" && txtPortNumber.Text != "");
        }

        /// <summary>Loại thiết bị quyết định kiểu kết nối được chọn: null = chọn được cả hai.</summary>
        private void LockConnection(bool? serial)
        {
            if (serial.HasValue) IsSerial = serial.Value;
            rdoCom.Enabled = serial != false;
            rdoTcp.Enabled = serial != true;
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
            cbxDeviceModel.Items.Clear();
            if (cbxReaderType.SelectedIndex == 0) // adam60xx
            {
                cbxDeviceModel.Items.AddRange(Adam60xxModel);
                LockConnection(false);
            }
            else if (cbxReaderType.SelectedIndex == 1) // adam50xx
            {
                cbxDeviceModel.Items.AddRange(Adam50xxModel);
                LockConnection(null);
            }
            else if (cbxReaderType.SelectedIndex == 2)
            {
                cbxDeviceModel.Items.AddRange(Adam40XXModel);
                LockConnection(true);
            }
            else if (cbxReaderType.SelectedIndex == 3)
            {
                cbxDeviceModel.Items.Add("INGRESSUS");
                cbxDeviceModel.SelectedIndex = 0;
                LockConnection(false);
            }
            else if (cbxReaderType.SelectedIndex == 4)
            {
                cbxDeviceModel.Items.Add("TSA");
                cbxDeviceModel.SelectedIndex = 0;
                LockConnection(true);
            }

            UpdateState();
        }

    }
}