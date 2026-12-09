namespace STM_AnNinh.Forms.Setup
{
    partial class frmCauHinhNga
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCauHinhNga));
            this.label4 = new System.Windows.Forms.Label();
            this.numTimerNga = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.cbxThuatToanNga = new System.Windows.Forms.ComboBox();
            this.numTGKhoaGiua2LanCBNga = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTimerNga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBNga)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // numTimerNga
            // 
            resources.ApplyResources(this.numTimerNga, "numTimerNga");
            this.numTimerNga.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numTimerNga.Name = "numTimerNga";
            this.numTimerNga.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTimerNga.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label33
            // 
            resources.ApplyResources(this.label33, "label33");
            this.label33.Name = "label33";
            // 
            // cbxThuatToanNga
            // 
            resources.ApplyResources(this.cbxThuatToanNga, "cbxThuatToanNga");
            this.cbxThuatToanNga.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxThuatToanNga.FormattingEnabled = true;
            this.cbxThuatToanNga.Items.AddRange(new object[] {
            resources.GetString("cbxThuatToanNga.Items"),
            resources.GetString("cbxThuatToanNga.Items1")});
            this.cbxThuatToanNga.Name = "cbxThuatToanNga";
            this.cbxThuatToanNga.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            // 
            // numTGKhoaGiua2LanCBNga
            // 
            resources.ApplyResources(this.numTGKhoaGiua2LanCBNga, "numTGKhoaGiua2LanCBNga");
            this.numTGKhoaGiua2LanCBNga.Maximum = new decimal(new int[] {
            1316134912,
            2328,
            0,
            0});
            this.numTGKhoaGiua2LanCBNga.Name = "numTGKhoaGiua2LanCBNga";
            this.numTGKhoaGiua2LanCBNga.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.numTGKhoaGiua2LanCBNga.Value = new decimal(new int[] {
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
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // frmCauHinhNga
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numTimerNga);
            this.Controls.Add(this.numTGKhoaGiua2LanCBNga);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxThuatToanNga);
            this.Controls.Add(this.label33);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhNga";
            this.Load += new System.EventHandler(this.frmEditPlateNumber_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTimerNga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTGKhoaGiua2LanCBNga)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numTimerNga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.ComboBox cbxThuatToanNga;
        private System.Windows.Forms.NumericUpDown numTGKhoaGiua2LanCBNga;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label3;
    }
}