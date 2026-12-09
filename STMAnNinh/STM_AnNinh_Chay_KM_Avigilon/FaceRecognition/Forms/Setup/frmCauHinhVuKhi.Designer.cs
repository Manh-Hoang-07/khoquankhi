namespace STM_AnNinh.Forms.Setup
{
    partial class frmCauHinhVuKhi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhVuKhi));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.numTGKhoaGiua2LanCBVuKhi = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxThuatToanVuKhi = new System.Windows.Forms.ComboBox();
            this.numTimerVuKhi = new System.Windows.Forms.NumericUpDown();
            this.label33 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVuKhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVuKhi)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.Location = new System.Drawing.Point(494, 320);
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 25);
            this.btnOK.Location = new System.Drawing.Point(407, 320);
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // numTGKhoaGiua2LanCBVuKhi
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBVuKhi, "numTGKhoaGiua2LanCBVuKhi");
            this.numTGKhoaGiua2LanCBVuKhi.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBVuKhi.Name = "numTGKhoaGiua2LanCBVuKhi";
            this.numTGKhoaGiua2LanCBVuKhi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTGKhoaGiua2LanCBVuKhi.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbxThuatToanVuKhi
            // 
            resources.ApplyResources(this.cbxThuatToanVuKhi, "cbxThuatToanVuKhi");
            this.cbxThuatToanVuKhi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxThuatToanVuKhi.FormattingEnabled = true;
            this.cbxThuatToanVuKhi.Items.AddRange(new object[] {
            resources.GetString("cbxThuatToanVuKhi.Items"),
            resources.GetString("cbxThuatToanVuKhi.Items1")});
            this.cbxThuatToanVuKhi.Name = "cbxThuatToanVuKhi";
            this.cbxThuatToanVuKhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            // 
            // numTimerVuKhi
            // 
            resources.ApplyResources(this.numTimerVuKhi, "numTimerVuKhi");
            this.numTimerVuKhi.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerVuKhi.Name = "numTimerVuKhi";
            this.numTimerVuKhi.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTimerVuKhi.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // frmCauHinhVuKhi
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.label33);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.cbxThuatToanVuKhi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numTimerVuKhi);
            this.Controls.Add(this.numTGKhoaGiua2LanCBVuKhi);
            this.Controls.Add(this.label5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhVuKhi";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBVuKhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerVuKhi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBVuKhi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxThuatToanVuKhi;
        private System.Windows.Forms.NumericUpDown numTimerVuKhi;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
    }
}