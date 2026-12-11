namespace STM_KhaiThac_AnNinh.Forms.Main
{
    partial class frmCheckbox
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckbox));
            this.btnOK = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkPathTC = new System.Windows.Forms.CheckBox();
            this.chkViTri = new System.Windows.Forms.CheckBox();
            this.chkPathBS = new System.Windows.Forms.CheckBox();
            this.chkIPMay = new System.Windows.Forms.CheckBox();
            this.chkMauXe = new System.Windows.Forms.CheckBox();
            this.chkVuViec = new System.Windows.Forms.CheckBox();
            this.chkLoaiXe = new System.Windows.Forms.CheckBox();
            this.chkHoTen = new System.Windows.Forms.CheckBox();
            this.chkMauBien = new System.Windows.Forms.CheckBox();
            this.chkBS = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(211, 147);
            this.btnOK.Name = "btnOK";
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnOK.Image = null;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Size = new System.Drawing.Size(180, 50);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Size = new System.Drawing.Size(579, 34);
            this.lblTieuDe.TabIndex = 134;
            this.lblTieuDe.Text = "TUỲ CHỌN BÁO CÁO";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            this.lblTieuDe.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
            this.lblTieuDe.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.chkPathTC);
            this.panel1.Controls.Add(this.chkViTri);
            this.panel1.Controls.Add(this.chkPathBS);
            this.panel1.Controls.Add(this.chkIPMay);
            this.panel1.Controls.Add(this.chkMauXe);
            this.panel1.Controls.Add(this.chkVuViec);
            this.panel1.Controls.Add(this.chkLoaiXe);
            this.panel1.Controls.Add(this.chkHoTen);
            this.panel1.Controls.Add(this.chkMauBien);
            this.panel1.Controls.Add(this.chkBS);
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(579, 212);
            this.panel1.TabIndex = 135;
            // 
            // chkPathTC
            // 
            this.chkPathTC.AutoSize = true;
            this.chkPathTC.ForeColor = System.Drawing.Color.Black;
            this.chkPathTC.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkPathTC.Location = new System.Drawing.Point(304, 120);
            this.chkPathTC.Margin = new System.Windows.Forms.Padding(4);
            this.chkPathTC.Name = "chkPathTC";
            this.chkPathTC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPathTC.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkPathTC.Size = new System.Drawing.Size(124, 21);
            this.chkPathTC.TabIndex = 283;
            this.chkPathTC.Text = "Ảnh phương tiện";
            this.chkPathTC.UseVisualStyleBackColor = true;
            // 
            // chkViTri
            // 
            this.chkViTri.AutoSize = true;
            this.chkViTri.Checked = true;
            this.chkViTri.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkViTri.ForeColor = System.Drawing.Color.Black;
            this.chkViTri.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkViTri.Location = new System.Drawing.Point(164, 120);
            this.chkViTri.Margin = new System.Windows.Forms.Padding(4);
            this.chkViTri.Name = "chkViTri";
            this.chkViTri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkViTri.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkViTri.Size = new System.Drawing.Size(54, 21);
            this.chkViTri.TabIndex = 283;
            this.chkViTri.Text = "Vị trí";
            this.chkViTri.UseVisualStyleBackColor = true;
            // 
            // chkPathBS
            // 
            this.chkPathBS.AutoSize = true;
            this.chkPathBS.ForeColor = System.Drawing.Color.Black;
            this.chkPathBS.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkPathBS.Location = new System.Drawing.Point(304, 91);
            this.chkPathBS.Margin = new System.Windows.Forms.Padding(4);
            this.chkPathBS.Name = "chkPathBS";
            this.chkPathBS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPathBS.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkPathBS.Size = new System.Drawing.Size(95, 21);
            this.chkPathBS.TabIndex = 283;
            this.chkPathBS.Text = "Ảnh Biến số";
            this.chkPathBS.UseVisualStyleBackColor = true;
            this.chkPathBS.Visible = false;
            // 
            // chkIPMay
            // 
            this.chkIPMay.AutoSize = true;
            this.chkIPMay.Checked = true;
            this.chkIPMay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIPMay.ForeColor = System.Drawing.Color.Black;
            this.chkIPMay.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkIPMay.Location = new System.Drawing.Point(304, 62);
            this.chkIPMay.Margin = new System.Windows.Forms.Padding(4);
            this.chkIPMay.Name = "chkIPMay";
            this.chkIPMay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkIPMay.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkIPMay.Size = new System.Drawing.Size(66, 21);
            this.chkIPMay.TabIndex = 283;
            this.chkIPMay.Text = "IP Máy";
            this.chkIPMay.UseVisualStyleBackColor = true;
            // 
            // chkMauXe
            // 
            this.chkMauXe.AutoSize = true;
            this.chkMauXe.Checked = true;
            this.chkMauXe.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMauXe.ForeColor = System.Drawing.Color.Black;
            this.chkMauXe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkMauXe.Location = new System.Drawing.Point(164, 91);
            this.chkMauXe.Margin = new System.Windows.Forms.Padding(4);
            this.chkMauXe.Name = "chkMauXe";
            this.chkMauXe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMauXe.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkMauXe.Size = new System.Drawing.Size(70, 21);
            this.chkMauXe.TabIndex = 283;
            this.chkMauXe.Text = "Màu xe";
            this.chkMauXe.UseVisualStyleBackColor = true;
            // 
            // chkVuViec
            // 
            this.chkVuViec.AutoSize = true;
            this.chkVuViec.Checked = true;
            this.chkVuViec.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVuViec.ForeColor = System.Drawing.Color.Black;
            this.chkVuViec.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkVuViec.Location = new System.Drawing.Point(304, 33);
            this.chkVuViec.Margin = new System.Windows.Forms.Padding(4);
            this.chkVuViec.Name = "chkVuViec";
            this.chkVuViec.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkVuViec.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkVuViec.Size = new System.Drawing.Size(68, 21);
            this.chkVuViec.TabIndex = 283;
            this.chkVuViec.Text = "Vụ việc";
            this.chkVuViec.UseVisualStyleBackColor = true;
            // 
            // chkLoaiXe
            // 
            this.chkLoaiXe.AutoSize = true;
            this.chkLoaiXe.Checked = true;
            this.chkLoaiXe.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLoaiXe.ForeColor = System.Drawing.Color.Black;
            this.chkLoaiXe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkLoaiXe.Location = new System.Drawing.Point(164, 62);
            this.chkLoaiXe.Margin = new System.Windows.Forms.Padding(4);
            this.chkLoaiXe.Name = "chkLoaiXe";
            this.chkLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLoaiXe.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkLoaiXe.Size = new System.Drawing.Size(68, 21);
            this.chkLoaiXe.TabIndex = 283;
            this.chkLoaiXe.Text = "Loại xe";
            this.chkLoaiXe.UseVisualStyleBackColor = true;
            // 
            // chkHoTen
            // 
            this.chkHoTen.AutoSize = true;
            this.chkHoTen.Checked = true;
            this.chkHoTen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoTen.ForeColor = System.Drawing.Color.Black;
            this.chkHoTen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkHoTen.Location = new System.Drawing.Point(304, 4);
            this.chkHoTen.Margin = new System.Windows.Forms.Padding(4);
            this.chkHoTen.Name = "chkHoTen";
            this.chkHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkHoTen.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkHoTen.Size = new System.Drawing.Size(128, 21);
            this.chkHoTen.TabIndex = 283;
            this.chkHoTen.Text = "Họ tên đối tượng";
            this.chkHoTen.UseVisualStyleBackColor = true;
            // 
            // chkMauBien
            // 
            this.chkMauBien.AutoSize = true;
            this.chkMauBien.Checked = true;
            this.chkMauBien.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMauBien.ForeColor = System.Drawing.Color.Black;
            this.chkMauBien.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkMauBien.Location = new System.Drawing.Point(164, 33);
            this.chkMauBien.Margin = new System.Windows.Forms.Padding(4);
            this.chkMauBien.Name = "chkMauBien";
            this.chkMauBien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkMauBien.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkMauBien.Size = new System.Drawing.Size(82, 21);
            this.chkMauBien.TabIndex = 283;
            this.chkMauBien.Text = "Màu biển";
            this.chkMauBien.UseVisualStyleBackColor = true;
            // 
            // chkBS
            // 
            this.chkBS.AutoSize = true;
            this.chkBS.Checked = true;
            this.chkBS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBS.ForeColor = System.Drawing.Color.Black;
            this.chkBS.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkBS.Location = new System.Drawing.Point(164, 4);
            this.chkBS.Margin = new System.Windows.Forms.Padding(4);
            this.chkBS.Name = "chkBS";
            this.chkBS.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBS.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.chkBS.Size = new System.Drawing.Size(69, 21);
            this.chkBS.TabIndex = 283;
            this.chkBS.Text = "Biển số";
            this.chkBS.UseVisualStyleBackColor = true;
            // 
            // frmCheckbox
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(579, 246);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCheckbox";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmCheckbox_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkBS;
        private System.Windows.Forms.CheckBox chkMauBien;
        private System.Windows.Forms.CheckBox chkLoaiXe;
        private System.Windows.Forms.CheckBox chkMauXe;
        private System.Windows.Forms.CheckBox chkViTri;
        private System.Windows.Forms.CheckBox chkPathTC;
        private System.Windows.Forms.CheckBox chkPathBS;
        private System.Windows.Forms.CheckBox chkIPMay;
        private System.Windows.Forms.CheckBox chkVuViec;
        private System.Windows.Forms.CheckBox chkHoTen;
    }
}