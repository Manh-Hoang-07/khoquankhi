using OfficeOpenXml.FormulaParsing.ExpressionGraph.FunctionCompilers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace STM_AnNinh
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

        private DateTime ownerBirthday = new DateTime(1970,1,1);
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

        private DateTime datePhatLenhTim = DateTime.Now;
        public DateTime DatePhatLenhTim
        {
            get { return datePhatLenhTim; }
            set { datePhatLenhTim = value; }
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

        public frmChiTietXeCB()
        {
            InitializeComponent();

        }

        private void frmChiTietXeCB_Load(object sender, EventArgs e)
        {
            try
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


                if (ownerGroup != "")
                    cbxOwnerGroup.Text = ownerGroup;
                if (ownerCompany != "")
                    cbxOwnerCompany.Text = ownerCompany;
                if (ownerDepartment != "")
                    cbxOwnerDepartment.Text = ownerDepartment;

                txtOwnerDetailInfo.Text = ownerDetailInfo;
                //txtNhom.Text = nhom;
                dtpDate.Value = datePhatLenhTim;
                txtDonViTruyTim.Text = donviTruyTim;
                txtLyDoTruyTim.Text = lydoTruyTim;
                //txtDonViCanCanhBao.Text = donViCanCanhBao;

                txtBlackList.Text = blackList.ToString();

                if (blackListGroupName != "")
                    //cbxBlackListGroupName.Text = blackListGroupName;

                    txtWhiteList.Text = whiteList.ToString();

                if (whiteListGroupName != "")
                    //cbxWhiteListGroupName.Text = whiteListGroupName;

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
                    cbxBlackListGroupName.Enabled = false;
                    txtWhiteList.ReadOnly = true;
                    cbxWhiteListGroupName.Enabled = false;

                    txtStatus.ReadOnly = true;
                    txtDescription.ReadOnly = true;

                    btnOK.Enabled = false;
                    btnCancel.Enabled = false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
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
                datePhatLenhTim = dtpDate.Value.Date;
                donviTruyTim = txtDonViTruyTim.Text;
                lydoTruyTim = txtLyDoTruyTim.Text;
                donViCanCanhBao = txtDonViCanCanhBao.Text;

                //blackList = Convert.ToInt16(txtBlackList.Text.Trim().ToString());
                if (txtBlackList.Text != "")
                    Int32.TryParse(txtBlackList.Text.Trim().ToString(), out blackList);
                else blackList = 0;

                blackListGroupName = cbxBlackListGroupName.Text;

                //whiteList = Convert.ToInt16(txtWhiteList.Text.Trim().ToString());
                if (txtWhiteList.Text != "")
                    Int32.TryParse(txtWhiteList.Text.Trim().ToString(), out whiteList);
                else whiteList = 0;

                whiteListGroupName = cbxWhiteListGroupName.Text;

                //status = Convert.ToInt16(txtStatus.Text.Trim().ToString());
                if (txtStatus.Text != "")
                    Int32.TryParse(txtStatus.Text.Trim().ToString(), out status);
                else status = 0;

                description = txtDescription.Text;


                if (plateNumber == "")
                {
                    frmMessage frm = new frmMessage();
                    frm.Message = "Chưa gõ biển số xe";
                    frm.ShowDialog();
                }
                else if (plateNumber.Length < 5)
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            try
            {
                //Chọn ảnh 
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = StaticPool.language == "en-US" ? "Select image" : "Chọn ảnh biển số xe";
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string bienSo = MainForm.configs.GetPlateNumberFromFile(openFileDialog.FileName);
                    // Hiển thị ảnh trong PictureBox
                    if (!string.IsNullOrEmpty(bienSo))
                    {
                        txtPlateNumber.Text = bienSo;
                    }
                    else
                    {
                        string msg = StaticPool.language == "en-US" ? "License plate number not found in the image!" : "Không tìm được biển số xe trong ảnh!";
                        MessageBox.Show(msg);
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
