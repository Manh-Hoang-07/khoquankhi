namespace STM_AnNinh.Controls.Reports
{
    partial class ImageTile
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                SetImage(null);
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.pic = new System.Windows.Forms.PictureBox();
            this.caption = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // pic
            // 
            this.pic.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.pic.Location = new System.Drawing.Point(5, 5);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(220, 150);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            // 
            // caption
            // 
            this.caption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.caption.Location = new System.Drawing.Point(5, 157);
            this.caption.Name = "caption";
            this.caption.Size = new System.Drawing.Size(220, 54);
            this.caption.TabIndex = 1;
            this.caption.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // ImageTile
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pic);
            this.Controls.Add(this.caption);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ImageTile";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Size = new System.Drawing.Size(232, 214);
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Label caption;
    }
}
