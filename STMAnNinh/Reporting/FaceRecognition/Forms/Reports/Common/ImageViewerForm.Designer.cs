namespace STM_KhaiThac_AnNinh.Forms.Reports.Common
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
            this.pic = new STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox();
            this.bar = new System.Windows.Forms.Panel();
            this.flowRight = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.bar.SuspendLayout();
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
            this.bar.Controls.Add(this.flowRight);
            this.bar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bar.Location = new System.Drawing.Point(0, 768);
            this.bar.Name = "bar";
            this.bar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.bar.Size = new System.Drawing.Size(1200, 52);
            this.bar.TabIndex = 1;
            this.bar.Paint += new System.Windows.Forms.PaintEventHandler(this.bar_Paint);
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
            this.bar.ResumeLayout(false);
            this.bar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private STM_KhaiThac_AnNinh.Controls.Reports.ZoomPictureBox pic;
        private System.Windows.Forms.Panel bar;
        private System.Windows.Forms.FlowLayoutPanel flowRight;
        private FontAwesome.Sharp.IconButton btnSave;
        private FontAwesome.Sharp.IconButton btnClose;
    }
}
