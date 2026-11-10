namespace STM_AnNinh.ObjectControl
{
    partial class ucCameraConfig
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucCameraConfig));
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
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.txtCamera1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnImageSetting1, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCameraSetting1, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelCamera1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnDel, 4, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // txtCamera1
            // 
            resources.ApplyResources(this.txtCamera1, "txtCamera1");
            this.txtCamera1.BackColor = System.Drawing.Color.White;
            this.txtCamera1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtCamera1.Name = "txtCamera1";
            this.txtCamera1.ReadOnly = true;
            // 
            // btnImageSetting1
            // 
            resources.ApplyResources(this.btnImageSetting1, "btnImageSetting1");
            this.btnImageSetting1.Image = global::STM_AnNinh.Properties.Resources.Setting;
            this.btnImageSetting1.Name = "btnImageSetting1";
            this.btnImageSetting1.UseVisualStyleBackColor = true;
            this.btnImageSetting1.Click += new System.EventHandler(this.btnImageSetting1_Click);
            // 
            // btnCameraSetting1
            // 
            resources.ApplyResources(this.btnCameraSetting1, "btnCameraSetting1");
            this.btnCameraSetting1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCameraSetting1.Name = "btnCameraSetting1";
            this.btnCameraSetting1.UseVisualStyleBackColor = true;
            this.btnCameraSetting1.Click += new System.EventHandler(this.btnCameraSetting1_Click);
            // 
            // labelCamera1
            // 
            resources.ApplyResources(this.labelCamera1, "labelCamera1");
            this.labelCamera1.Name = "labelCamera1";
            // 
            // btnDel
            // 
            resources.ApplyResources(this.btnDel, "btnDel");
            this.btnDel.Image = global::STM_AnNinh.Properties.Resources.trash_32x32;
            this.btnDel.Name = "btnDel";
            this.btnDel.UseVisualStyleBackColor = true;
            this.btnDel.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // ucCameraConfig
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ucCameraConfig";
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
