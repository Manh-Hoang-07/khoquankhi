namespace STM_AnNinh.Forms.QuickAdd
{
    partial class QuickAddForm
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
            this.components = new System.ComponentModel.Container();
            this.picFrame = new System.Windows.Forms.PictureBox();
            this.pnlSide = new System.Windows.Forms.Panel();
            this.pnlFaces = new System.Windows.Forms.Panel();
            this.lvFaces = new System.Windows.Forms.ListView();
            this.ilFaces = new System.Windows.Forms.ImageList(this.components);
            this.lblFaceStatus = new System.Windows.Forms.Label();
            this.lblFaces = new System.Windows.Forms.Label();
            this.pnlPlates = new System.Windows.Forms.Panel();
            this.lvPlates = new System.Windows.Forms.ListView();
            this.ilPlates = new System.Windows.Forms.ImageList(this.components);
            this.pnlPlateFooter = new System.Windows.Forms.Panel();
            this.lblPlateStatus = new System.Windows.Forms.Label();
            this.btnManualPlate = new System.Windows.Forms.Button();
            this.lblPlates = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnRecapture = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame)).BeginInit();
            this.pnlSide.SuspendLayout();
            this.pnlFaces.SuspendLayout();
            this.pnlPlates.SuspendLayout();
            this.pnlPlateFooter.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // picFrame
            //
            this.picFrame.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.picFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFrame.Location = new System.Drawing.Point(0, 0);
            this.picFrame.Name = "picFrame";
            this.picFrame.Size = new System.Drawing.Size(720, 588);
            this.picFrame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFrame.TabIndex = 0;
            this.picFrame.TabStop = false;
            this.picFrame.Paint += new System.Windows.Forms.PaintEventHandler(this.picFrame_Paint);
            //
            // pnlSide
            //
            this.pnlSide.Controls.Add(this.pnlFaces);
            this.pnlSide.Controls.Add(this.pnlPlates);
            this.pnlSide.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSide.Location = new System.Drawing.Point(720, 0);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Padding = new System.Windows.Forms.Padding(10, 6, 10, 0);
            this.pnlSide.Size = new System.Drawing.Size(380, 588);
            this.pnlSide.TabIndex = 1;
            //
            // pnlFaces
            //
            this.pnlFaces.Controls.Add(this.lvFaces);
            this.pnlFaces.Controls.Add(this.lblFaceStatus);
            this.pnlFaces.Controls.Add(this.lblFaces);
            this.pnlFaces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFaces.Location = new System.Drawing.Point(10, 306);
            this.pnlFaces.Name = "pnlFaces";
            this.pnlFaces.Size = new System.Drawing.Size(360, 282);
            this.pnlFaces.TabIndex = 1;
            //
            // lvFaces
            //
            this.lvFaces.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvFaces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvFaces.HideSelection = false;
            this.lvFaces.LargeImageList = this.ilFaces;
            this.lvFaces.Location = new System.Drawing.Point(0, 30);
            this.lvFaces.MultiSelect = false;
            this.lvFaces.Name = "lvFaces";
            this.lvFaces.Size = new System.Drawing.Size(360, 226);
            this.lvFaces.TabIndex = 0;
            this.lvFaces.UseCompatibleStateImageBehavior = false;
            this.lvFaces.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvFaces_KeyDown);
            this.lvFaces.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvFaces_MouseClick);
            //
            // ilFaces
            //
            this.ilFaces.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.ilFaces.ImageSize = new System.Drawing.Size(96, 120);
            this.ilFaces.TransparentColor = System.Drawing.Color.Transparent;
            //
            // lblFaceStatus
            //
            this.lblFaceStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFaceStatus.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblFaceStatus.Location = new System.Drawing.Point(0, 256);
            this.lblFaceStatus.Name = "lblFaceStatus";
            this.lblFaceStatus.Size = new System.Drawing.Size(360, 26);
            this.lblFaceStatus.TabIndex = 2;
            this.lblFaceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFaces
            //
            this.lblFaces.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFaces.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFaces.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblFaces.Location = new System.Drawing.Point(0, 0);
            this.lblFaces.Name = "lblFaces";
            this.lblFaces.Size = new System.Drawing.Size(360, 30);
            this.lblFaces.TabIndex = 1;
            this.lblFaces.Text = "Khuôn mặt (bấm vào ảnh để thêm)";
            this.lblFaces.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlPlates
            //
            this.pnlPlates.Controls.Add(this.lvPlates);
            this.pnlPlates.Controls.Add(this.pnlPlateFooter);
            this.pnlPlates.Controls.Add(this.lblPlates);
            this.pnlPlates.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPlates.Location = new System.Drawing.Point(10, 6);
            this.pnlPlates.Name = "pnlPlates";
            this.pnlPlates.Size = new System.Drawing.Size(360, 300);
            this.pnlPlates.TabIndex = 0;
            //
            // lvPlates
            //
            this.lvPlates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lvPlates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPlates.HideSelection = false;
            this.lvPlates.LargeImageList = this.ilPlates;
            this.lvPlates.Location = new System.Drawing.Point(0, 30);
            this.lvPlates.MultiSelect = false;
            this.lvPlates.Name = "lvPlates";
            this.lvPlates.Size = new System.Drawing.Size(360, 232);
            this.lvPlates.TabIndex = 0;
            this.lvPlates.UseCompatibleStateImageBehavior = false;
            this.lvPlates.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvPlates_KeyDown);
            this.lvPlates.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvPlates_MouseClick);
            //
            // ilPlates
            //
            this.ilPlates.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.ilPlates.ImageSize = new System.Drawing.Size(150, 70);
            this.ilPlates.TransparentColor = System.Drawing.Color.Transparent;
            //
            // pnlPlateFooter
            //
            this.pnlPlateFooter.Controls.Add(this.lblPlateStatus);
            this.pnlPlateFooter.Controls.Add(this.btnManualPlate);
            this.pnlPlateFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPlateFooter.Location = new System.Drawing.Point(0, 262);
            this.pnlPlateFooter.Name = "pnlPlateFooter";
            this.pnlPlateFooter.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlPlateFooter.Size = new System.Drawing.Size(360, 38);
            this.pnlPlateFooter.TabIndex = 1;
            //
            // lblPlateStatus
            //
            this.lblPlateStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPlateStatus.ForeColor = System.Drawing.Color.FromArgb(110, 120, 135);
            this.lblPlateStatus.Location = new System.Drawing.Point(0, 4);
            this.lblPlateStatus.Name = "lblPlateStatus";
            this.lblPlateStatus.Size = new System.Drawing.Size(260, 30);
            this.lblPlateStatus.TabIndex = 0;
            this.lblPlateStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnManualPlate
            //
            this.btnManualPlate.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnManualPlate.Location = new System.Drawing.Point(260, 4);
            this.btnManualPlate.Name = "btnManualPlate";
            this.btnManualPlate.Size = new System.Drawing.Size(100, 30);
            this.btnManualPlate.TabIndex = 1;
            this.btnManualPlate.Text = "Nhập tay";
            this.btnManualPlate.UseVisualStyleBackColor = true;
            this.btnManualPlate.Click += new System.EventHandler(this.btnManualPlate_Click);
            //
            // lblPlates
            //
            this.lblPlates.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPlates.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlates.ForeColor = System.Drawing.Color.FromArgb(33, 43, 60);
            this.lblPlates.Location = new System.Drawing.Point(0, 0);
            this.lblPlates.Name = "lblPlates";
            this.lblPlates.Size = new System.Drawing.Size(360, 30);
            this.lblPlates.TabIndex = 2;
            this.lblPlates.Text = "Biển số (bấm vào biển để thêm)";
            this.lblPlates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBottom
            //
            this.pnlBottom.Controls.Add(this.btnRecapture);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 588);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1100, 52);
            this.pnlBottom.TabIndex = 2;
            //
            // btnRecapture
            //
            this.btnRecapture.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRecapture.Location = new System.Drawing.Point(12, 10);
            this.btnRecapture.Name = "btnRecapture";
            this.btnRecapture.Size = new System.Drawing.Size(120, 32);
            this.btnRecapture.TabIndex = 0;
            this.btnRecapture.Text = "Chụp lại";
            this.btnRecapture.UseVisualStyleBackColor = true;
            this.btnRecapture.Click += new System.EventHandler(this.btnRecapture_Click);
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(988, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // QuickAddForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.picFrame);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.pnlBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "QuickAddForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm nhanh từ camera";
            this.Shown += new System.EventHandler(this.QuickAddForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.picFrame)).EndInit();
            this.pnlSide.ResumeLayout(false);
            this.pnlFaces.ResumeLayout(false);
            this.pnlPlates.ResumeLayout(false);
            this.pnlPlateFooter.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picFrame;
        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Panel pnlFaces;
        private System.Windows.Forms.ListView lvFaces;
        private System.Windows.Forms.ImageList ilFaces;
        private System.Windows.Forms.Label lblFaceStatus;
        private System.Windows.Forms.Label lblFaces;
        private System.Windows.Forms.Panel pnlPlates;
        private System.Windows.Forms.ListView lvPlates;
        private System.Windows.Forms.ImageList ilPlates;
        private System.Windows.Forms.Panel pnlPlateFooter;
        private System.Windows.Forms.Label lblPlateStatus;
        private System.Windows.Forms.Button btnManualPlate;
        private System.Windows.Forms.Label lblPlates;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnRecapture;
        private System.Windows.Forms.Button btnClose;
    }
}
