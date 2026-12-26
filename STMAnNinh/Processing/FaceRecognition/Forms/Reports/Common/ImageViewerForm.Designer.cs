namespace STM_AnNinh.Forms.Reports.Common
{
    partial class ImageViewerForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.pic = new STM_AnNinh.Controls.Reports.ZoomPictureBox();
            this.bar = new System.Windows.Forms.Panel();
            this.flowTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.flowRight = new System.Windows.Forms.FlowLayoutPanel();
            this.btnImage1 = new System.Windows.Forms.Button();
            this.btnImage2 = new System.Windows.Forms.Button();
            this.btnImage3 = new System.Windows.Forms.Button();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.bar.SuspendLayout();
            this.flowTabs.SuspendLayout();
            this.flowRight.SuspendLayout();
            this.SuspendLayout();
            //
            // pic
            //
            this.pic.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.pic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic.Location = new System.Drawing.Point(0, 0);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(1200, 768);
            this.pic.TabIndex = 0;
            //
            // bar
            //
            this.bar.BackColor = System.Drawing.Color.White;
            this.bar.Controls.Add(this.flowTabs);
            this.bar.Controls.Add(this.flowRight);
            this.bar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bar.Location = new System.Drawing.Point(0, 768);
            this.bar.Name = "bar";
            this.bar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.bar.Size = new System.Drawing.Size(1200, 52);
            this.bar.TabIndex = 1;
            this.bar.Paint += new System.Windows.Forms.PaintEventHandler(this.bar_Paint);
            //
            // flowTabs
            //
            this.flowTabs.Controls.Add(this.btnImage1);
            this.flowTabs.Controls.Add(this.btnImage2);
            this.flowTabs.Controls.Add(this.btnImage3);
            this.flowTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowTabs.Location = new System.Drawing.Point(12, 10);
            this.flowTabs.Margin = new System.Windows.Forms.Padding(0);
            this.flowTabs.Name = "flowTabs";
            this.flowTabs.Size = new System.Drawing.Size(946, 32);
            this.flowTabs.TabIndex = 0;
            this.flowTabs.WrapContents = false;
            // 
            // btnImage1
            // 
            this.btnImage1.AutoSize = true;
            this.btnImage1.BackColor = System.Drawing.Color.FromArgb(230, 240, 252);
            this.btnImage1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnImage1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnImage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImage1.ForeColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnImage1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnImage1.MinimumSize = new System.Drawing.Size(0, 32);
            this.btnImage1.Name = "btnImage1";
            this.btnImage1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnImage1.Size = new System.Drawing.Size(130, 32);
            this.btnImage1.TabIndex = 0;
            this.btnImage1.Text = "Ảnh phương tiện";
            this.btnImage1.UseVisualStyleBackColor = false;
            this.btnImage1.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnImage2
            // 
            this.btnImage2.AutoSize = true;
            this.btnImage2.BackColor = System.Drawing.Color.White;
            this.btnImage2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnImage2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnImage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImage2.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnImage2.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnImage2.MinimumSize = new System.Drawing.Size(0, 32);
            this.btnImage2.Name = "btnImage2";
            this.btnImage2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnImage2.Size = new System.Drawing.Size(130, 32);
            this.btnImage2.TabIndex = 1;
            this.btnImage2.Text = "Ảnh toàn cảnh";
            this.btnImage2.UseVisualStyleBackColor = false;
            this.btnImage2.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnImage3
            // 
            this.btnImage3.AutoSize = true;
            this.btnImage3.BackColor = System.Drawing.Color.White;
            this.btnImage3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImage3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnImage3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnImage3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImage3.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnImage3.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnImage3.MinimumSize = new System.Drawing.Size(0, 32);
            this.btnImage3.Name = "btnImage3";
            this.btnImage3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnImage3.Size = new System.Drawing.Size(130, 32);
            this.btnImage3.TabIndex = 2;
            this.btnImage3.Text = "Ảnh biển số";
            this.btnImage3.UseVisualStyleBackColor = false;
            this.btnImage3.Click += new System.EventHandler(this.btnImage_Click);
            //
            // flowRight
            //
            this.flowRight.AutoSize = true;
            this.flowRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRight.Controls.Add(this.btnSave);
            this.flowRight.Controls.Add(this.btnClose);
            this.flowRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowRight.Location = new System.Drawing.Point(958, 10);
            this.flowRight.Margin = new System.Windows.Forms.Padding(0);
            this.flowRight.Name = "flowRight";
            this.flowRight.Size = new System.Drawing.Size(230, 32);
            this.flowRight.TabIndex = 1;
            this.flowRight.WrapContents = false;
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 98, 196);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 16;
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Lưu ảnh";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 206, 214);
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 245, 251);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(45, 52, 62);
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconColor = System.Drawing.Color.FromArgb(95, 104, 116);
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 16;
            this.btnClose.Margin = new System.Windows.Forms.Padding(0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // ImageViewerForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 820);
            this.Controls.Add(this.pic);
            this.Controls.Add(this.bar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "ImageViewerForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ImageViewerForm_KeyDown);
            this.flowRight.ResumeLayout(false);
            this.flowTabs.ResumeLayout(false);
            this.flowTabs.PerformLayout();
            this.bar.ResumeLayout(false);
            this.bar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private STM_AnNinh.Controls.Reports.ZoomPictureBox pic;
        private System.Windows.Forms.Panel bar;
        private System.Windows.Forms.FlowLayoutPanel flowTabs;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private System.Windows.Forms.Button btnImage1;
        private System.Windows.Forms.Button btnImage2;
        private System.Windows.Forms.Button btnImage3;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnClose;
    }
}
