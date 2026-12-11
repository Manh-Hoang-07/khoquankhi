namespace STM_KhaiThac_AnNinh.Forms.Vehicles
{
    partial class frmChiTietXeCB
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSectionPlate = new System.Windows.Forms.Label();
            this.lineSectionPlate = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSectionVehicle = new System.Windows.Forms.Label();
            this.lineSectionVehicle = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.txtVehicleType = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVehicleColor = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtVehicleBrand = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtVehicleModel = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtVehicleGroup = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtVehicleDetailInfo = new System.Windows.Forms.TextBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.label1Star = new System.Windows.Forms.Label();
            this.lineFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();

            this.SuspendLayout();
            // 
            // lblSectionPlate
            // 
            this.lblSectionPlate.AutoSize = true;
            this.lblSectionPlate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionPlate.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionPlate.Location = new System.Drawing.Point(16, 12);
            this.lblSectionPlate.Name = "lblSectionPlate";
            this.lblSectionPlate.Size = new System.Drawing.Size(0, 15);
            this.lblSectionPlate.Text = "Biển số xe";
            // 
            // lineSectionPlate
            // 
            this.lineSectionPlate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionPlate.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionPlate.Location = new System.Drawing.Point(87, 20);
            this.lineSectionPlate.Name = "lineSectionPlate";
            this.lineSectionPlate.Size = new System.Drawing.Size(497, 1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label1.Location = new System.Drawing.Point(28, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 15);
            this.label1.Text = "Biển số";
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlateNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlateNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtPlateNumber.Location = new System.Drawing.Point(160, 42);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.AutoSize = false;
            this.txtPlateNumber.Size = new System.Drawing.Size(424, 25);
            this.txtPlateNumber.TabIndex = 0;
            this.txtPlateNumber.TextChanged += new System.EventHandler(this.txtPlateNumber_TextChanged);
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.Location = new System.Drawing.Point(160, 74);
            this.panel6.Size = new System.Drawing.Size(424, 74);
            this.panel6.Name = "panel6";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.label8.Location = new System.Drawing.Point(2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 15);
            this.label8.Text = "Định dạng mẫu biển số:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.label7.Location = new System.Drawing.Point(2, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 15);
            this.label7.Text = "Ô tô: 29X-1234 / 29X-12345 / 29LD-12345 / 29-NN-123-44 / TC-12-34";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.label4.Location = new System.Drawing.Point(2, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 15);
            this.label4.Text = "Mô tô: 29-X1-1234 / 29-X1-12345";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(105, 112, 122);
            this.label6.Location = new System.Drawing.Point(2, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 15);
            this.label6.Text = "Gắn máy: 29-XA-1234 / 29-XA-12345";
            // 
            // lblSectionVehicle
            // 
            this.lblSectionVehicle.AutoSize = true;
            this.lblSectionVehicle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSectionVehicle.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblSectionVehicle.Location = new System.Drawing.Point(16, 158);
            this.lblSectionVehicle.Name = "lblSectionVehicle";
            this.lblSectionVehicle.Size = new System.Drawing.Size(0, 15);
            this.lblSectionVehicle.Text = "Thông tin xe";
            // 
            // lineSectionVehicle
            // 
            this.lineSectionVehicle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSectionVehicle.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineSectionVehicle.Location = new System.Drawing.Point(102, 166);
            this.lineSectionVehicle.Name = "lineSectionVehicle";
            this.lineSectionVehicle.Size = new System.Drawing.Size(482, 1);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label12.Location = new System.Drawing.Point(28, 193);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 15);
            this.label12.Text = "Loại xe";
            // 
            // txtVehicleType
            // 
            this.txtVehicleType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleType.Location = new System.Drawing.Point(160, 188);
            this.txtVehicleType.Name = "txtVehicleType";
            this.txtVehicleType.AutoSize = false;
            this.txtVehicleType.Size = new System.Drawing.Size(424, 25);
            this.txtVehicleType.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label5.Location = new System.Drawing.Point(28, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 15);
            this.label5.Text = "Màu xe";
            // 
            // txtVehicleColor
            // 
            this.txtVehicleColor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleColor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleColor.Location = new System.Drawing.Point(160, 226);
            this.txtVehicleColor.Name = "txtVehicleColor";
            this.txtVehicleColor.AutoSize = false;
            this.txtVehicleColor.Size = new System.Drawing.Size(424, 25);
            this.txtVehicleColor.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label13.Location = new System.Drawing.Point(28, 269);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 15);
            this.label13.Text = "Nhãn hiệu";
            // 
            // txtVehicleBrand
            // 
            this.txtVehicleBrand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleBrand.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleBrand.Location = new System.Drawing.Point(160, 264);
            this.txtVehicleBrand.Name = "txtVehicleBrand";
            this.txtVehicleBrand.AutoSize = false;
            this.txtVehicleBrand.Size = new System.Drawing.Size(424, 25);
            this.txtVehicleBrand.TabIndex = 3;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label14.Location = new System.Drawing.Point(28, 307);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(0, 15);
            this.label14.Text = "Kiểu xe";
            // 
            // txtVehicleModel
            // 
            this.txtVehicleModel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleModel.Location = new System.Drawing.Point(160, 302);
            this.txtVehicleModel.Name = "txtVehicleModel";
            this.txtVehicleModel.AutoSize = false;
            this.txtVehicleModel.Size = new System.Drawing.Size(424, 25);
            this.txtVehicleModel.TabIndex = 4;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label15.Location = new System.Drawing.Point(28, 345);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(0, 15);
            this.label15.Text = "Nhóm xe";
            // 
            // txtVehicleGroup
            // 
            this.txtVehicleGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleGroup.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleGroup.Location = new System.Drawing.Point(160, 340);
            this.txtVehicleGroup.Name = "txtVehicleGroup";
            this.txtVehicleGroup.AutoSize = false;
            this.txtVehicleGroup.Size = new System.Drawing.Size(424, 25);
            this.txtVehicleGroup.TabIndex = 5;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.label16.Location = new System.Drawing.Point(28, 383);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(0, 15);
            this.label16.Text = "Thông tin khác";
            // 
            // txtVehicleDetailInfo
            // 
            this.txtVehicleDetailInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicleDetailInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicleDetailInfo.Location = new System.Drawing.Point(160, 376);
            this.txtVehicleDetailInfo.Multiline = true;
            this.txtVehicleDetailInfo.Name = "txtVehicleDetailInfo";
            this.txtVehicleDetailInfo.Size = new System.Drawing.Size(424, 66);
            this.txtVehicleDetailInfo.TabIndex = 6;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(0, 0);
            this.lblTieuDe.Text = "THÔNG TIN XE";
            this.lblTieuDe.Visible = false;
            // 
            // label1Star
            // 
            this.label1Star.AutoSize = true;
            this.label1Star.BackColor = System.Drawing.Color.Transparent;
            this.label1Star.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            this.label1Star.Location = new System.Drawing.Point(72, 47);
            this.label1Star.Name = "label1Star";
            this.label1Star.Size = new System.Drawing.Size(10, 21);
            this.label1Star.TabIndex = 98;
            this.label1Star.Text = "*";
            // 
            // panelFooter
            // 
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelFooter.Controls.Add(this.lineFooter);
            this.panelFooter.Controls.Add(this.btnOK);
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 452);
            this.panelFooter.Size = new System.Drawing.Size(600, 48);
            this.panelFooter.Name = "panelFooter";
            // 
            // lineFooter
            // 
            this.lineFooter.BackColor = System.Drawing.Color.FromArgb(213, 216, 222);
            this.lineFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lineFooter.Location = new System.Drawing.Point(0, 0);
            this.lineFooter.Size = new System.Drawing.Size(600, 1);
            this.lineFooter.Name = "lineFooter";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(402, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 27);
            this.btnOK.TabIndex = 7;
            this.btnOK.Text = "Lưu";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(496, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 27);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.lblSectionPlate);
            this.panelBody.Controls.Add(this.lineSectionPlate);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.txtPlateNumber);
            this.panelBody.Controls.Add(this.panel6);
            this.panelBody.Controls.Add(this.lblSectionVehicle);
            this.panelBody.Controls.Add(this.lineSectionVehicle);
            this.panelBody.Controls.Add(this.label12);
            this.panelBody.Controls.Add(this.txtVehicleType);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.txtVehicleColor);
            this.panelBody.Controls.Add(this.label13);
            this.panelBody.Controls.Add(this.txtVehicleBrand);
            this.panelBody.Controls.Add(this.label14);
            this.panelBody.Controls.Add(this.txtVehicleModel);
            this.panelBody.Controls.Add(this.label15);
            this.panelBody.Controls.Add(this.txtVehicleGroup);
            this.panelBody.Controls.Add(this.label16);
            this.panelBody.Controls.Add(this.txtVehicleDetailInfo);
            this.panelBody.Controls.Add(this.lblTieuDe);
            this.panelBody.Controls.Add(this.label1Star);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 0);
            this.panelBody.Size = new System.Drawing.Size(600, 452);
            this.panelBody.Name = "panelBody";
            this.panel6.Controls.Add(this.label8);
            this.panel6.Controls.Add(this.label7);
            this.panel6.Controls.Add(this.label4);
            this.panel6.Controls.Add(this.label6);
            //
            // frmChiTietXeCB
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChiTietXeCB";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin xe";
            this.Load += new System.EventHandler(this.frmChiTietXeCB_Load);

            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSectionPlate;
        private System.Windows.Forms.Panel lineSectionPlate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblSectionVehicle;
        private System.Windows.Forms.Panel lineSectionVehicle;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtVehicleType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVehicleColor;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtVehicleBrand;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtVehicleModel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtVehicleGroup;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtVehicleDetailInfo;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Label label1Star;
        private System.Windows.Forms.Panel lineFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelBody;
    }
}
