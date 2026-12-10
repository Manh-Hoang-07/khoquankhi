using System;
using System.Drawing;
using System.Windows.Forms;
using Pg;
using STM_KhaiThac_AnNinh.Core;

namespace STM_KhaiThac_AnNinh.Forms.Setup
{
    /// <summary>
    /// Cấu hình kết nối CSDL PostgreSQL (máy chủ[:cổng], tên CSDL, tài khoản, mật khẩu), có kiểm tra kết nối trước khi lưu.
    /// Hiện khi khởi động không kết nối được; ghi vào configFile\connections.json (tài khoản/mật khẩu được mã hóa như trước).
    /// </summary>
    public class frmCauHinhPostgreSQL : Form
    {
        readonly TextBox txtServer = new TextBox { Width = 280 };
        readonly TextBox txtDatabase = new TextBox { Width = 280 };
        readonly TextBox txtUser = new TextBox { Width = 280 };
        readonly TextBox txtPassword = new TextBox { Width = 280, UseSystemPasswordChar = true };
        readonly Label lblKetQua = new Label { AutoSize = true, MaximumSize = new Size(420, 0) };

        public frmCauHinhPostgreSQL()
        {
            Text = Lang.T("Cấu hình kết nối PostgreSQL");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var table = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
            Action<string, Control> row = (label, box) =>
            {
                table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 8, 0) });
                table.Controls.Add(box);
            };
            row(Lang.T("Máy chủ (host hoặc host:cổng)"), txtServer);
            row(Lang.T("Tên CSDL"), txtDatabase);
            row(Lang.T("Tài khoản"), txtUser);
            row(Lang.T("Mật khẩu"), txtPassword);

            var btnTest = new Button { Text = Lang.T("Kiểm tra kết nối"), AutoSize = true, Margin = new Padding(4) };
            var btnSave = new Button { Text = Lang.T("Lưu"), AutoSize = true, Margin = new Padding(4) };
            var btnCancel = new Button { Text = Lang.T("Hủy"), AutoSize = true, Margin = new Padding(4), DialogResult = DialogResult.Cancel };
            btnTest.Click += (s, e) => KiemTra();
            btnSave.Click += (s, e) => Luu();
            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            buttons.Controls.AddRange(new Control[] { btnTest, btnSave, btnCancel });
            table.Controls.Add(buttons);
            table.SetColumnSpan(buttons, 2);
            table.Controls.Add(lblKetQua);
            table.SetColumnSpan(lblKetQua, 2);

            Controls.Add(table);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            txtServer.Text = Configuration.databaseServerName;
            txtDatabase.Text = Configuration.databaseName;
            txtUser.Text = Configuration.databaseUserName;
            txtPassword.Text = Configuration.databasePassword;
        }

        PgOptions Options()
        {
            return new PgOptions
            {
                Host = txtServer.Text.Trim(),
                Database = txtDatabase.Text.Trim(),
                Username = txtUser.Text.Trim(),
                Password = txtPassword.Text,
                ConnectTimeoutSeconds = 5,
                ApplicationName = "STM-KhaiThac-Config"
            };
        }

        bool Nhap()
        {
            if (txtServer.Text.Trim() == "" || txtDatabase.Text.Trim() == "" || txtUser.Text.Trim() == "")
            {
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = Lang.T("Hãy nhập máy chủ, tên CSDL và tài khoản.");
                return false;
            }
            return true;
        }

        bool KiemTra()
        {
            if (!Nhap()) return false;
            string loi;
            Cursor = Cursors.WaitCursor;
            try { return Report(new Db(Options()).Ping(out loi), loi); }
            finally { Cursor = Cursors.Default; }
        }

        bool Report(bool ok, string loi)
        {
            lblKetQua.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
            lblKetQua.Text = ok ? Lang.T("Kết nối thành công.") : Lang.T("Không kết nối được: ") + loi;
            return ok;
        }

        void Luu()
        {
            if (!KiemTra()) return;   // chỉ lưu cấu hình đã kết nối được
            try
            {
                Configuration.databaseServerName = txtServer.Text.Trim();
                Configuration.databaseName = txtDatabase.Text.Trim();
                Configuration.databaseUserName = txtUser.Text.Trim();
                Configuration.databasePassword = txtPassword.Text;
                Configuration.SaveDatabaseConnection();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error("Không ghi được cấu hình CSDL: " + ex);
                lblKetQua.ForeColor = Color.Firebrick;
                lblKetQua.Text = Lang.T("Không ghi được file cấu hình: ") + ex.Message;
            }
        }
    }
}
