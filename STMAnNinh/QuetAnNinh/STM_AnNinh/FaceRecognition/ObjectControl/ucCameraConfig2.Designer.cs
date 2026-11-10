namespace STM_AnNinh.ObjectControl
{
    partial class ucCameraConfig2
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtCamera1 = new System.Windows.Forms.TextBox();
            this.btnImageSetting1 = new System.Windows.Forms.Button();
            this.btnCameraSetting1 = new System.Windows.Forms.Button();
            this.labelCamera1 = new System.Windows.Forms.Label();
            this.btnDel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.txtCamera1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnImageSetting1, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCameraSetting1, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelCamera1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnDel, 4, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1036, 46);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // txtCamera1
            // 
            this.txtCamera1.BackColor = System.Drawing.Color.White;
            this.txtCamera1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCamera1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCamera1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtCamera1.Location = new System.Drawing.Point(125, 6);
            this.txtCamera1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.txtCamera1.Multiline = true;
            this.txtCamera1.Name = "txtCamera1";
            this.txtCamera1.ReadOnly = true;
            this.txtCamera1.Size = new System.Drawing.Size(673, 36);
            this.txtCamera1.TabIndex = 20;
            // 
            // btnImageSetting1
            // 
            this.btnImageSetting1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnImageSetting1.Image = global::STM_AnNinh.Properties.Resources.Setting;
            this.btnImageSetting1.Location = new System.Drawing.Point(906, 4);
            this.btnImageSetting1.Name = "btnImageSetting1";
            this.btnImageSetting1.Size = new System.Drawing.Size(74, 38);
            this.btnImageSetting1.TabIndex = 22;
            this.btnImageSetting1.UseVisualStyleBackColor = true;
            this.btnImageSetting1.Click += new System.EventHandler(this.btnImageSetting1_Click);
            // 
            // btnCameraSetting1
            // 
            this.btnCameraSetting1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCameraSetting1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCameraSetting1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCameraSetting1.Location = new System.Drawing.Point(805, 4);
            this.btnCameraSetting1.Name = "btnCameraSetting1";
            this.btnCameraSetting1.Size = new System.Drawing.Size(94, 38);
            this.btnCameraSetting1.TabIndex = 21;
            this.btnCameraSetting1.Text = "Thiết lập";
            this.btnCameraSetting1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCameraSetting1.UseVisualStyleBackColor = true;
            this.btnCameraSetting1.Click += new System.EventHandler(this.btnCameraSetting1_Click);
            // 
            // labelCamera1
            // 
            this.labelCamera1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCamera1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCamera1.Location = new System.Drawing.Point(4, 1);
            this.labelCamera1.Name = "labelCamera1";
            this.labelCamera1.Size = new System.Drawing.Size(114, 44);
            this.labelCamera1.TabIndex = 1;
            this.labelCamera1.Text = "Camera 01";
            this.labelCamera1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDel
            // 
            this.btnDel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDel.Image = global::STM_AnNinh.Properties.Resources.trash_32x32;
            this.btnDel.Location = new System.Drawing.Point(987, 4);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(45, 38);
            this.btnDel.TabIndex = 24;
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // ucCameraConfig2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(1);
            this.Name = "ucCameraConfig2";
            this.Size = new System.Drawing.Size(1036, 46);
            this.Load += new System.EventHandler(this.ucCameraConfig_Load);
            this.Resize += new System.EventHandler(this.ucCameraConfig_Resize);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelCamera1;
        private System.Windows.Forms.TextBox txtCamera1;
        private System.Windows.Forms.Button btnImageSetting1;
        private System.Windows.Forms.Button btnCameraSetting1;
        private System.Windows.Forms.Button btnDel;
    }
}
