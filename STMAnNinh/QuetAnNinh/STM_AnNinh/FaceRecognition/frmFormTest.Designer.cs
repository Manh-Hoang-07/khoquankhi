namespace SPM
{
    partial class frmFormTest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.radCar = new System.Windows.Forms.RadioButton();
            this.radBike = new System.Windows.Forms.RadioButton();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.picPlate = new System.Windows.Forms.PictureBox();
            this.btnRecognize = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // radCar
            // 
            this.radCar.AutoSize = true;
            this.radCar.Location = new System.Drawing.Point(12, 46);
            this.radCar.Name = "radCar";
            this.radCar.Size = new System.Drawing.Size(45, 17);
            this.radCar.TabIndex = 15;
            this.radCar.Text = "Ô tô";
            this.radCar.UseVisualStyleBackColor = true;
            // 
            // radBike
            // 
            this.radBike.AutoSize = true;
            this.radBike.Checked = true;
            this.radBike.Location = new System.Drawing.Point(12, 12);
            this.radBike.Name = "radBike";
            this.radBike.Size = new System.Drawing.Size(60, 17);
            this.radBike.TabIndex = 14;
            this.radBike.TabStop = true;
            this.radBike.Text = "Xe máy";
            this.radBike.UseVisualStyleBackColor = true;
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlateNumber.Location = new System.Drawing.Point(12, 322);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(409, 43);
            this.txtPlateNumber.TabIndex = 13;
            // 
            // picPlate
            // 
            this.picPlate.Location = new System.Drawing.Point(302, 242);
            this.picPlate.Name = "picPlate";
            this.picPlate.Size = new System.Drawing.Size(119, 70);
            this.picPlate.TabIndex = 12;
            this.picPlate.TabStop = false;
            // 
            // btnRecognize
            // 
            this.btnRecognize.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecognize.Location = new System.Drawing.Point(12, 242);
            this.btnRecognize.Name = "btnRecognize";
            this.btnRecognize.Size = new System.Drawing.Size(112, 70);
            this.btnRecognize.TabIndex = 11;
            this.btnRecognize.Text = "Recognize";
            this.btnRecognize.UseVisualStyleBackColor = true;
            this.btnRecognize.Click += new System.EventHandler(this.btnRecognize_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFileName.Location = new System.Drawing.Point(528, 334);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(299, 25);
            this.txtFileName.TabIndex = 10;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(427, 326);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(95, 37);
            this.btnBrowse.TabIndex = 9;
            this.btnBrowse.Text = " Browse ...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(427, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(400, 300);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // frmTestPlateNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 373);
            this.Controls.Add(this.radCar);
            this.Controls.Add(this.radBike);
            this.Controls.Add(this.txtPlateNumber);
            this.Controls.Add(this.picPlate);
            this.Controls.Add(this.btnRecognize);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmTestPlateNumber";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmTestPlateNumber";
            this.Load += new System.EventHandler(this.frmTestPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPlate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radCar;
        private System.Windows.Forms.RadioButton radBike;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.PictureBox picPlate;
        private System.Windows.Forms.Button btnRecognize;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}