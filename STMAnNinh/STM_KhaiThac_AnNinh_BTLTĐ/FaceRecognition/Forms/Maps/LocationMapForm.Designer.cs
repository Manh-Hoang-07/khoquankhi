namespace STM_KhaiThac_AnNinh.Forms.Maps
{
    partial class LocationMapForm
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
            this.mapView = new STM_KhaiThac_AnNinh.Controls.Maps.WebMapView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblCoordinates = new System.Windows.Forms.Label();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // mapView
            //
            this.mapView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mapView.Name = "mapView";
            this.mapView.TabIndex = 0;
            //
            // panelBottom
            //
            this.panelBottom.BackColor = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.lblCoordinates);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelBottom.Size = new System.Drawing.Size(900, 30);
            this.panelBottom.TabIndex = 1;
            //
            // lblCoordinates
            //
            this.lblCoordinates.AutoSize = true;
            this.lblCoordinates.Location = new System.Drawing.Point(12, 7);
            this.lblCoordinates.Name = "lblCoordinates";
            this.lblCoordinates.Text = "—";
            //
            // LocationMapForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.mapView);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "LocationMapForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bản đồ";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LocationMapForm_KeyDown);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private STM_KhaiThac_AnNinh.Controls.Maps.WebMapView mapView;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblCoordinates;
    }
}
