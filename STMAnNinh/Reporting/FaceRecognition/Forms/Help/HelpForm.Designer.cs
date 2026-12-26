namespace STM_KhaiThac_AnNinh.Forms.Help
{
    partial class HelpForm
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
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.tvTopics = new System.Windows.Forms.TreeView();
            this.wbContent = new System.Windows.Forms.WebBrowser();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.SuspendLayout();
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.tvTopics);
            this.splitMain.Panel2.Controls.Add(this.wbContent);
            this.splitMain.Size = new System.Drawing.Size(1100, 700);
            this.splitMain.SplitterDistance = 270;
            this.splitMain.TabIndex = 0;
            //
            // tvTopics
            //
            this.tvTopics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.tvTopics.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvTopics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvTopics.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.tvTopics.FullRowSelect = true;
            this.tvTopics.HideSelection = false;
            this.tvTopics.ItemHeight = 28;
            this.tvTopics.Location = new System.Drawing.Point(0, 0);
            this.tvTopics.Name = "tvTopics";
            this.tvTopics.ShowLines = false;
            this.tvTopics.Size = new System.Drawing.Size(270, 700);
            this.tvTopics.TabIndex = 0;
            this.tvTopics.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvTopics_AfterSelect);
            //
            // wbContent
            //
            this.wbContent.AllowWebBrowserDrop = false;
            this.wbContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wbContent.IsWebBrowserContextMenuEnabled = false;
            this.wbContent.Location = new System.Drawing.Point(0, 0);
            this.wbContent.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbContent.Name = "wbContent";
            this.wbContent.ScriptErrorsSuppressed = true;
            this.wbContent.Size = new System.Drawing.Size(826, 700);
            this.wbContent.TabIndex = 0;
            this.wbContent.WebBrowserShortcutsEnabled = false;
            //
            // HelpForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.splitMain);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "HelpForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hướng dẫn sử dụng";
            this.Load += new System.EventHandler(this.HelpForm_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.TreeView tvTopics;
        private System.Windows.Forms.WebBrowser wbContent;
    }
}
