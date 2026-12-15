namespace STM_AnNinh.Controls.Maps
{
    partial class LocationMapCard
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

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.card = new STM_AnNinh.Controls.Common.CardTable();
            this.map = new GMap.NET.WindowsForms.GMapControl();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblCoordinates = new System.Windows.Forms.Label();
            this.btnEnlarge = new STM_AnNinh.Controls.Common.RoundButton();
            this.lblAttribution = new System.Windows.Forms.Label();
            this.card.SuspendLayout();
            this.map.SuspendLayout();
            this.SuspendLayout();
            //
            // card
            //
            this.card.BackColor = System.Drawing.Color.White;
            this.card.ColumnCount = 2;
            this.card.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.card.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.card.Controls.Add(this.map, 0, 0);
            this.card.Controls.Add(this.lblCoordinates, 0, 1);
            this.card.Controls.Add(this.btnEnlarge, 1, 1);
            this.card.Controls.Add(this.lblAttribution, 0, 2);
            this.card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card.Name = "card";
            this.card.Padding = new System.Windows.Forms.Padding(10);
            this.card.RowCount = 3;
            this.card.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.card.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.card.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.card.SetColumnSpan(this.map, 2);
            this.card.SetColumnSpan(this.lblAttribution, 2);
            this.card.TabIndex = 0;
            //
            // map
            //
            this.map.Bearing = 0F;
            this.map.CanDragMap = true;
            this.map.Controls.Add(this.lblMessage);
            this.map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.map.DragButton = System.Windows.Forms.MouseButtons.Left;
            this.map.EmptyTileColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.map.GrayScaleMode = false;
            this.map.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.map.LevelsKeepInMemory = 5;
            this.map.Margin = new System.Windows.Forms.Padding(0);
            this.map.MarkersEnabled = true;
            this.map.MaxZoom = 17;
            this.map.MinZoom = 5;
            this.map.MouseWheelZoomEnabled = true;
            this.map.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.map.Name = "map";
            this.map.NegativeMode = false;
            this.map.PolygonsEnabled = true;
            this.map.RetryLoadTile = 0;
            this.map.RoutesEnabled = true;
            this.map.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.map.ShowCenter = false;
            this.map.ShowTileGridLines = false;
            this.map.TabIndex = 0;
            this.map.Zoom = 16D;
            //
            // lblMessage
            //
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(255, 244, 229);
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(256, 24);
            this.lblMessage.Text = "Không kết nối được máy chủ bản đồ.";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.Visible = false;
            //
            // lblCoordinates
            //
            this.lblCoordinates.AutoEllipsis = true;
            this.lblCoordinates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCoordinates.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.lblCoordinates.Margin = new System.Windows.Forms.Padding(0);
            this.lblCoordinates.Name = "lblCoordinates";
            this.lblCoordinates.Text = "—";
            this.lblCoordinates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnEnlarge
            //
            this.btnEnlarge.BackColor = System.Drawing.Color.White;
            this.btnEnlarge.BorderColor = System.Drawing.Color.FromArgb(214, 220, 228);
            this.btnEnlarge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnlarge.FlatAppearance.BorderSize = 0;
            this.btnEnlarge.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 240, 251);
            this.btnEnlarge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnlarge.ForeColor = System.Drawing.Color.FromArgb(30, 36, 44);
            this.btnEnlarge.IconChar = FontAwesome.Sharp.IconChar.Expand;
            this.btnEnlarge.IconColor = System.Drawing.Color.FromArgb(0, 79, 159);
            this.btnEnlarge.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnEnlarge.IconSize = 14;
            this.btnEnlarge.Margin = new System.Windows.Forms.Padding(6, 5, 0, 1);
            this.btnEnlarge.Name = "btnEnlarge";
            this.btnEnlarge.Size = new System.Drawing.Size(96, 30);
            this.btnEnlarge.TabIndex = 1;
            this.btnEnlarge.Text = "Phóng to";
            this.btnEnlarge.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEnlarge.UseVisualStyleBackColor = false;
            this.btnEnlarge.Click += new System.EventHandler(this.btnEnlarge_Click);
            //
            // lblAttribution
            //
            this.lblAttribution.AutoEllipsis = true;
            this.lblAttribution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAttribution.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblAttribution.ForeColor = System.Drawing.Color.FromArgb(118, 128, 142);
            this.lblAttribution.Margin = new System.Windows.Forms.Padding(0);
            this.lblAttribution.Name = "lblAttribution";
            this.lblAttribution.Text = "© OpenStreetMap contributors, Silver Sea Software";
            //
            // LocationMapCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.card);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "LocationMapCard";
            this.Size = new System.Drawing.Size(276, 270);
            this.card.ResumeLayout(false);
            this.map.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private STM_AnNinh.Controls.Common.CardTable card;
        private GMap.NET.WindowsForms.GMapControl map;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblCoordinates;
        private STM_AnNinh.Controls.Common.RoundButton btnEnlarge;
        private System.Windows.Forms.Label lblAttribution;
    }
}
