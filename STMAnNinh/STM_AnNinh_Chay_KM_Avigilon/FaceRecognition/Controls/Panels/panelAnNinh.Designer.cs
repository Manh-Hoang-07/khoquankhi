namespace STM_AnNinh.Controls.Panels
{
    partial class panelAnNinh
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBoxFaceImage = new System.Windows.Forms.PictureBox();
            this.labelThongTin = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Controls.Add(this.pictureBoxFaceImage);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(125, 97);
            this.panel2.TabIndex = 2;
            // 
            // pictureBoxFaceImage
            // 
            this.pictureBoxFaceImage.BackColor = System.Drawing.Color.Gray;
            this.pictureBoxFaceImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxFaceImage.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxFaceImage.Name = "pictureBoxFaceImage";
            this.pictureBoxFaceImage.Size = new System.Drawing.Size(125, 97);
            this.pictureBoxFaceImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFaceImage.TabIndex = 0;
            this.pictureBoxFaceImage.TabStop = false;
            this.pictureBoxFaceImage.MouseDown += new System.Windows.Forms.MouseEventHandler(this.card_MouseDown);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelTitle.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.Yellow;
            this.labelTitle.Location = new System.Drawing.Point(0, 97);
            this.labelTitle.MaximumSize = new System.Drawing.Size(125, 0);
            this.labelTitle.MinimumSize = new System.Drawing.Size(125, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 1);
            this.labelTitle.Size = new System.Drawing.Size(125, 19);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "...";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.UseMnemonic = false;
            this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.card_MouseDown);
            // 
            // labelThongTin
            // 
            this.labelThongTin.AutoSize = true;
            this.labelThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelThongTin.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelThongTin.ForeColor = System.Drawing.Color.Yellow;
            this.labelThongTin.Location = new System.Drawing.Point(0, 116);
            this.labelThongTin.MaximumSize = new System.Drawing.Size(125, 0);
            this.labelThongTin.MinimumSize = new System.Drawing.Size(125, 0);
            this.labelThongTin.Name = "labelThongTin";
            this.labelThongTin.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.labelThongTin.Size = new System.Drawing.Size(125, 34);
            this.labelThongTin.TabIndex = 0;
            this.labelThongTin.Text = "...";
            this.labelThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelThongTin.UseMnemonic = false;
            this.labelThongTin.MouseDown += new System.Windows.Forms.MouseEventHandler(this.card_MouseDown);
            // 
            // panelAnNinh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gray;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelThongTin);
            this.MinimumSize = new System.Drawing.Size(80, 100);
            this.Name = "panelAnNinh";
            this.Size = new System.Drawing.Size(125, 150);
            this.Load += new System.EventHandler(this.panelAnNinh_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.card_MouseDown);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFaceImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxFaceImage;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelThongTin;
        private System.Windows.Forms.Label labelTitle;
    }
}
