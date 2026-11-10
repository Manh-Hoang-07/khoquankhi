
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmChiTietXeCB : Form
    {
        #region Properties
        private string plateNumber = "";
        public string PlateNumber
        {
            get { return plateNumber; }
            set { plateNumber = value; }
        }


        private string vehicleType = "";
        public string VehicleType
        {
            get { return vehicleType; }
            set { vehicleType = value; }
        }


        private string vehicleColor = "";
        public string VehicleColor
        {
            get { return vehicleColor; }
            set { vehicleColor = value; }
        }


        private string vehicleBrand = "";
        public string VehicleBrand
        {
            get { return vehicleBrand; }
            set { vehicleBrand = value; }
        }


        private string vehicleModel = "";
        public string VehicleModel
        {
            get { return vehicleModel; }
            set { vehicleModel = value; }
        }

        private string vehicleGroup = "";
        public string VehicleGroup
        {
            get { return vehicleGroup; }
            set { vehicleGroup = value; }
        }


        private string vehicleDetailInfo = "";
        public string VehicleDetailInfo
        {
            get { return vehicleDetailInfo; }
            set { vehicleDetailInfo = value; }
        }

        private string ownerCode = "";
        public string OwnerCode
        {
            get { return ownerCode; }
            set { ownerCode = value; }
        }

        private string ownerName = "";
        public string OwnerName
        {
            get { return ownerName; }
            set { ownerName = value; }
        }

        private DateTime ownerBirthday = new DateTime(1970, 1, 1);
        public DateTime OwnerBirthday
        {
            get { return ownerBirthday; }
            set { ownerBirthday = value; }
        }

        private int ownerSex = 0;
        public int OwnerSex
        {
            get { return ownerSex; }
            set { ownerSex = value; }
        }


        private string ownerPhone = "";
        public string OwnerPhone
        {
            get { return ownerPhone; }
            set { ownerPhone = value; }
        }


        private string ownerAddress = "";
        public string OwnerAddress
        {
            get { return ownerAddress; }
            set { ownerAddress = value; }
        }

        private string ownerGroup = "";
        public string OwnerGroup
        {
            get { return ownerGroup; }
            set { ownerGroup = value; }
        }

        private string ownerCompany = "";
        public string OwnerCompany
        {
            get { return ownerCompany; }
            set { ownerCompany = value; }
        }

        private string ownerDepartment = "";
        public string OwnerDepartment
        {
            get { return ownerDepartment; }
            set { ownerDepartment = value; }
        }


        private string ownerDetailInfo = "";
        public string OwnerDetailInfo
        {
            get { return ownerDetailInfo; }
            set { ownerDetailInfo = value; }
        }
        private string nhom = "";
        public string Nhom
        {
            get { return nhom; }
            set { nhom = value; }
        }

        private DateTime datePhatLenhTruyTim = DateTime.Now;
        public DateTime DatePhatLenhTruyTim
        {
            get { return datePhatLenhTruyTim; }
            set { datePhatLenhTruyTim = value; }
        }


        private string donviTruyTim = "";
        public string DonViTruyTim
        {
            get { return donviTruyTim; }
            set { donviTruyTim = value; }
        }


        private string lydoTruyTim = "";
        public string LyDoTruyTim
        {
            get { return lydoTruyTim; }
            set { lydoTruyTim = value; }
        }
        private string donViCanCanhBao = "";
        public string DonViCanCanhBao
        {
            get { return donViCanCanhBao; }
            set { donViCanCanhBao = value; }
        }

        private int blackList = 0;
        public int BlackList
        {
            get { return blackList; }
            set { blackList = value; }
        }

        private string blackListGroupName = "";
        public string BlackListGroupName
        {
            get { return blackListGroupName; }
            set { blackListGroupName = value; }
        }


        private int whiteList = 0;
        public int WhiteList
        {
            get { return whiteList; }
            set { whiteList = value; }
        }

        private string whiteListGroupName = "";
        public string WhiteListGroupName
        {
            get { return whiteListGroupName; }
            set { whiteListGroupName = value; }
        }


        private int status = 0; //0 là ds xe Đen, 1 là ds xe đặc biệt
        public int Status
        {
            get { return status; }
            set { status = value; }
        }


        private string description = "";
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        #endregion

        private bool checkDisplayOnly = false;
        public bool CheckDisplayOnly
        {
            get { return checkDisplayOnly; }
            set { checkDisplayOnly = value; }
        }

        private bool isXeBienSoDen = true;
        public bool IsXeBienSoDen
        {
            get { return isXeBienSoDen; }
            set { isXeBienSoDen = value; }
        }
        private DateTime datePhatLenhTim = DateTime.Now;
        public DateTime DatePhatLenhTim
        {
            get { return datePhatLenhTim; }
            set { datePhatLenhTim = value; }
        }

        public frmChiTietXeCB()
        {
            InitializeComponent();
            this.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;
            }

        private void frmChiTietXeCB_Load(object sender, EventArgs e)
        {
            #region hiện đơn vị, chức vụ, niên khoá
            if (MainForm.configs.dsNhom.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsNhom.Count; i++)
                {
                    if (MainForm.configs.dsNhom[i] != "")
                        cbxOwnerGroup.Items.Add(MainForm.configs.dsNhom[i]);
                }
            }

            if (MainForm.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
                {
                    if (MainForm.configs.dsPhongBan[i] != "")
                        cbxOwnerCompany.Items.Add(MainForm.configs.dsPhongBan[i]);
                }
            }

            if (MainForm.configs.dsPhongBan.Count > 0)
            {
                for (int i = 0; i < MainForm.configs.dsPhongBan.Count; i++)
                {
                    if (MainForm.configs.dsPhongBan[i] != "")
                        cbxOwnerDepartment.Items.Add(MainForm.configs.dsPhongBan[i]);
                }
            }

            #endregion


            txtPlateNumber.Text = plateNumber;
            txtVehicleType.Text = vehicleType;
            txtVehicleColor.Text = VehicleColor;
            txtVehicleBrand.Text = vehicleBrand;
            txtVehicleModel.Text = vehicleModel;
            txtVehicleGroup.Text = vehicleGroup;
            txtVehicleDetailInfo.Text = vehicleDetailInfo;

            txtOwnerCode.Text = ownerCode;
            txtOwnerName.Text = ownerName;

            if (ownerSex >= 0)
                cbxOwnerSex.SelectedIndex = ownerSex;

            dtpOwnerBirthday.Value = ownerBirthday;

            txtOwnerPhone.Text = ownerPhone;
            txtOwnerAddress.Text = ownerAddress;

            dtpDate.Value = datePhatLenhTim;

            if (ownerGroup != "")
                cbxOwnerGroup.Text = ownerGroup;
            if (ownerCompany != "")
                cbxOwnerCompany.Text = ownerCompany;
            if (ownerDepartment != "")
                cbxOwnerDepartment.Text = ownerDepartment;

            txtOwnerDetailInfo.Text = ownerDetailInfo;
            txtNhom.Text = nhom;
            dtpDate.Value = datePhatLenhTruyTim;
            txtDonViTruyTim.Text = donviTruyTim;
            txtLyDoTruyTim.Text = lydoTruyTim;
            txtDonViCanCanhBao.Text = donViCanCanhBao;

            txtBlackList.Text = blackList.ToString();
            txtBlackListGroupName.Text = blackListGroupName;
            txtWhiteList.Text = whiteList.ToString();
            txtWhiteListGroupName.Text = whiteListGroupName;

            txtStatus.Text = status.ToString();
            txtDescription.Text = description;

            if (txtPlateNumber.Text == "")
            {
                btnOK.Enabled = false;
            }

            if (!isXeBienSoDen)
            {
                //panel1.Visible = false;
                //txtDescription.Location = new Point(txtDescription.Location.X, txtDescription.Location.Y - 80);
                //lblGhiChu.Location = new Point(lblGhiChu.Location.X, lblGhiChu.Location.Y - 80);
                //btnOK.Location = new Point(btnOK.Location.X, btnOK.Location.Y - 80);
                //btnCancel.Location = new Point(btnCancel.Location.X, btnCancel.Location.Y - 80);
                //this.Height = this.Height - 80;                
            }

            if (checkDisplayOnly)
            {
                txtPlateNumber.ReadOnly = true;
                txtVehicleType.ReadOnly = true;
                txtVehicleColor.ReadOnly = true;
                txtVehicleBrand.ReadOnly = true;
                txtVehicleModel.ReadOnly = true;
                txtVehicleGroup.ReadOnly = true;
                txtVehicleDetailInfo.ReadOnly = true;

                txtOwnerCode.ReadOnly = true;
                txtOwnerName.ReadOnly = true;
                cbxOwnerSex.Enabled = false;
                dtpOwnerBirthday.Enabled = false;
                txtOwnerPhone.ReadOnly = true;
                txtOwnerAddress.ReadOnly = true;

                cbxOwnerGroup.Enabled = false;
                cbxOwnerCompany.Enabled = false;
                cbxOwnerDepartment.Enabled = false;

                txtOwnerDetailInfo.ReadOnly = true;
                txtNhom.ReadOnly = true;
                dtpDate.Enabled = false;
                txtDonViTruyTim.ReadOnly = true;
                txtLyDoTruyTim.ReadOnly = true;
                txtDonViCanCanhBao.ReadOnly = true;

                txtBlackList.ReadOnly = true;
                txtBlackListGroupName.ReadOnly = true;
                txtWhiteList.ReadOnly = true;
                txtWhiteListGroupName.ReadOnly = true;

                txtStatus.ReadOnly = true;
                txtDescription.ReadOnly = true;

                btnOK.Enabled = false;
                btnCancel.Enabled = false;

            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            plateNumber = txtPlateNumber.Text;
            ownerName = txtOwnerName.Text;
            ownerAddress = txtOwnerAddress.Text;
            description = txtDescription.Text;
            donviTruyTim = txtDonViTruyTim.Text;


            plateNumber = txtPlateNumber.Text;
            vehicleType = txtVehicleType.Text;
            VehicleColor = txtVehicleColor.Text;
            vehicleBrand = txtVehicleBrand.Text;
            vehicleModel = txtVehicleModel.Text;
            vehicleGroup = txtVehicleGroup.Text;
            vehicleDetailInfo = txtVehicleDetailInfo.Text;

            ownerCode = txtOwnerCode.Text;
            ownerName = txtOwnerName.Text;
            ownerSex = cbxOwnerSex.SelectedIndex;
            ownerBirthday = dtpOwnerBirthday.Value.Date;
            ownerPhone = txtOwnerPhone.Text;
            ownerAddress = txtOwnerAddress.Text;

            ownerGroup = cbxOwnerGroup.Text;
            ownerCompany = cbxOwnerCompany.Text;
            ownerDepartment = cbxOwnerDepartment.Text;
            ownerDetailInfo = txtOwnerDetailInfo.Text;
            nhom = txtNhom.Text;
            datePhatLenhTruyTim = dtpDate.Value.Date;
            donviTruyTim = txtDonViTruyTim.Text;
            lydoTruyTim = txtLyDoTruyTim.Text;
            DonViCanCanhBao = txtDonViCanCanhBao.Text;

            blackList = Convert.ToInt16(txtBlackList.Text.Trim().ToString());
            blackListGroupName = txtBlackListGroupName.Text;
            whiteList = Convert.ToInt16(txtWhiteList.Text.Trim().ToString());
            whiteListGroupName = txtWhiteListGroupName.Text;

            status = Convert.ToInt16(txtStatus.Text.Trim().ToString());
            description = txtDescription.Text;

            if (plateNumber == "")
            {
                frmMessage frm = new frmMessage();
                frm.Message = "Chưa gõ biển số xe";
                frm.ShowDialog();
            }
            else if (plateNumber.Length < 8)
            {
                frmMessage frm = new frmMessage();
                frm.Message = "Biển số chưa đúng đúng định dạng";
                frm.ShowDialog();
            }
            else
            {
                plateNumber = plateNumber.Replace(" ", "");
                plateNumber = plateNumber.Replace(".", "");
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPlateNumber_TextChanged(object sender, EventArgs e)
        {
            if (txtPlateNumber.Text != "")
            {
                btnOK.Enabled = true;
            }
            else btnOK.Enabled = false;
        }



        #region For customize form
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
            //    _MaxButton.CFormState = MinMaxButton.CustomFormState.Normal;
            //    isWindowMaximized = false;
            //}
            //else
            //{
            //    _normalWindowSize = this.Size;
            //    _normalWindowLocation = this.Location;

            //    Rectangle rect = Screen.PrimaryScreen.WorkingArea;
            //    this.Location = new Point(0, 0);
            //    this.Size = new System.Drawing.Size(rect.Width, rect.Height);
            //    _MaxButton.CFormState = MinMaxButton.CustomFormState.Maximize;
            //    isWindowMaximized = true;
            //}
        }

        private void _MinButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #endregion

    }
}
