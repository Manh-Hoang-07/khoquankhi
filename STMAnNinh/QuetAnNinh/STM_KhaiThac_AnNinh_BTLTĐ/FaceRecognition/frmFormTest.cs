using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SilverSea.LPRProcessing;

namespace SPM
{
    public partial class frmFormTest : Form
    {
        public frmFormTest()
        {
            InitializeComponent();
        }

        #region Variable
        CarANPR carANPR1 = null;
        MotorANPR motorANPR1 = null;
        #endregion

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog opd = new OpenFileDialog();
            opd.Filter = "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF";
            if (opd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(opd.FileName);
                txtFileName.Text = opd.FileName;
            }
        }

        private void frmTestPlateNumber_Load(object sender, EventArgs e)
        {
            carANPR1 = new CarANPR();
            carANPR1.NewError += carANPR_NewError;
            carANPR1.MinCharHeight = MainForm.configs.minCharHeight;
            carANPR1.MaxCharHeight = MainForm.configs.maxCharHeight;
            carANPR1.CountryCode = "vietnam";
            carANPR1.ProvinceCode = MainForm.configs.provinceCode;
            carANPR1.LPREngineProductKey = StaticPool.productKey;
            carANPR1.SequenceEngine = MainForm.configs.sequenceEngine;
            carANPR1.RotareAngle = MainForm.configs.angleRotate1;
            carANPR1.RotareAngle2 = MainForm.configs.angleRotate2;
            carANPR1.DeviationAngle = MainForm.configs.angleDeviation;
            carANPR1.ResizeTo = MainForm.configs.sizeNew;
            carANPR1.CreateLPREngine();

            motorANPR1 = new MotorANPR();
            motorANPR1.NewError += motorANPR_NewError;
            motorANPR1.MinCharHeight = MainForm.configs.minCharHeight;
            motorANPR1.MaxCharHeight = MainForm.configs.maxCharHeight;
            motorANPR1.CountryCode = "vietnam";
            motorANPR1.ProvinceCode = MainForm.configs.provinceCode;
            motorANPR1.LPREngineProductKey = StaticPool.productKey;
            motorANPR1.SequenceEngine = MainForm.configs.sequenceEngine;
            motorANPR1.RotareAngle = MainForm.configs.angleRotate1;
            motorANPR1.RotareAngle2 = MainForm.configs.angleRotate2;
            motorANPR1.DeviationAngle = MainForm.configs.angleDeviation;
            motorANPR1.ResizeTo = MainForm.configs.sizeNew;
            motorANPR1.CreateLPREngine();
        }

        private void carANPR_NewError(object sender, SilverSea.LPRProcessing.ErrorEventArgs e)
        {

        }

        private void motorANPR_NewError(object sender, SilverSea.LPRProcessing.ErrorEventArgs e)
        {

        }

        private void btnRecognize_Click(object sender, EventArgs e)
        {
            LPR_Info lprInfo = new LPR_Info();
            lprInfo.vehicleImagePath = txtFileName.Text;
            lprInfo.vehicleImage = (Bitmap)Image.FromFile(txtFileName.Text);
            string plateNumber = "";
            Bitmap plateImage = null;
            float confidence = 0;
            Rectangle plateLocation = new Rectangle();
            int timeRecogize = 0;
            bool isBlackOnWhite = false;

            if (txtFileName.Text != "")
            {
                if (radCar.Checked)
                {
                    // Nhan dang
                    carANPR1.Analyze(lprInfo.vehicleImagePath, lprInfo.vehicleImage, ref plateNumber, ref plateImage, ref plateLocation, ref timeRecogize, ref confidence, ref isBlackOnWhite);
                }
                else
                {
                    // Nhan dang
                    motorANPR1.Analyze(lprInfo.vehicleImagePath, lprInfo.vehicleImage, ref plateNumber, ref plateImage, ref plateLocation, ref timeRecogize, ref confidence, ref isBlackOnWhite);
                }

                // Display Event
                txtPlateNumber.Text = plateNumber;
            }
        }

    }
}
