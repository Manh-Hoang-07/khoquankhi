using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh;
using STM_KhaiThac_AnNinh.Data.Repository;
using STM_KhaiThac_AnNinh.Models.Domain;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Services;

namespace STM_KhaiThac_AnNinh.Forms.Setup.Devices
{
    /// <summary>
    /// Form thêm mới / sửa một bộ IO, dạng tổng quát: kết nối qua mạng (Modbus TCP) hoặc cổng COM (Modbus RTU),
    /// địa chỉ và số kênh đầu vào / đầu ra. Chọn loại có trong danh mục (tbl_io_module_types) thì điền sẵn thông số;
    /// gõ tên loại khác thì tự nhập theo tài liệu của bộ IO. Lưu ngay khi bấm Đồng ý; lỗi hiện ngay trong form.
    /// </summary>
    public partial class frmBoIOEdit : Form
    {
        const string LoaiMacDinh = "Adam-6060";

        readonly IoModuleObject module;   // null = thêm mới
        readonly List<IoModuleTypeRecord> mau;

        public frmBoIOEdit(IoModuleObject m)
        {
            InitializeComponent();
            Lang.Apply(this);
            module = m;

            mau = IoModuleService.GetIoModuleTypes();
            cboMau.Items.AddRange(mau.Cast<object>().ToArray());
            NapCongCom(m != null && m.IsSerial ? m.ComPort : 0);

            if (m == null)
            {
                lblTieuDe.Text = Lang.T("Thêm bộ IO");
                this.Text = Lang.T("Thêm bộ IO");
                IoModuleTypeRecord macDinh = mau.FirstOrDefault(t => string.Equals(t.Model, LoaiMacDinh, StringComparison.OrdinalIgnoreCase));
                if (macDinh != null)
                {
                    cboMau.SelectedItem = macDinh;
                    ApDungMau(macDinh);
                }
                else
                {
                    cboMau.Text = LoaiMacDinh;
                    cboBaud.SelectedItem = "9600";
                    cboDiMode.SelectedIndex = 0;
                }
            }
            else
            {
                lblTieuDe.Text = Lang.T("Sửa bộ IO");
                this.Text = Lang.T("Sửa bộ IO");
                txtTen.Text = m.Name;
                IoModuleTypeRecord t = mau.FirstOrDefault(x => string.Equals(x.Model, m.ModuleType, StringComparison.OrdinalIgnoreCase));
                if (t != null) cboMau.SelectedItem = t; else cboMau.Text = m.ModuleType;

                rdoCom.Checked = m.IsSerial;
                rdoTcp.Checked = !m.IsSerial;
                txtIP.Text = m.IP;
                Dat(numPort, m.Port);
                cboBaud.SelectedItem = m.BaudRate.ToString(CultureInfo.InvariantCulture);
                if (cboBaud.SelectedIndex < 0) cboBaud.SelectedItem = "9600";
                Dat(numUnit, m.UnitId);
                Dat(numDiAddr, m.DiAddress);
                Dat(numKenh, m.ChannelCount);
                cboDiMode.SelectedIndex = m.DiMode == 2 ? 1 : 0;
                Dat(numDoAddr, m.DoAddress);
                Dat(numDoCount, m.DoCount);
                // loại không có trong danh mục, hoặc thông số Modbus khác mẫu: mở sẵn phần nâng cao để thấy
                chkNangCao.Checked = (t == null && mau.Count > 0) || (t != null && (m.UnitId != 0 || m.DiAddress != t.DiAddress
                                     || (m.DiMode == 2 ? 2 : 1) != (t.DiMode == 2 ? 2 : 1) || m.DoAddress != t.DoAddress));
            }
            CapNhatKetNoi();
        }

        /// <summary>Chiều cao form khi ẩn phần nâng cao (theo Designer).</summary>
        int chieuCaoGoc;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            chieuCaoGoc = ClientSize.Height - (grpNangCao.Visible ? grpNangCao.Height + 8 : 0);
            CapNhatNangCao();
        }

        private void chkNangCao_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatNangCao();
        }

        /// <summary>Hiện / ẩn thông số Modbus nâng cao, kéo dài form tương ứng.</summary>
        void CapNhatNangCao()
        {
            if (chieuCaoGoc == 0) return;   // chưa Load
            grpNangCao.Visible = chkNangCao.Checked;
            ClientSize = new System.Drawing.Size(ClientSize.Width, chieuCaoGoc + (chkNangCao.Checked ? grpNangCao.Height + 8 : 0));
        }

        private void cboMau_Leave(object sender, EventArgs e)
        {
            // gõ tên model không có trong danh mục: mở phần nâng cao để nhập thông số theo tài liệu
            string ten = cboMau.Text.Trim();
            if (ten != "" && mau.Count > 0 && !mau.Any(t => string.Equals(t.Model, ten, StringComparison.OrdinalIgnoreCase)))
                chkNangCao.Checked = true;
        }

        static void Dat(NumericUpDown n, int v)
        {
            n.Value = Math.Min(Math.Max(v, (int)n.Minimum), (int)n.Maximum);
        }

        /// <summary>Các cổng COM có trên máy (kèm cổng đang khai báo nếu máy này không có).</summary>
        void NapCongCom(int hienTai)
        {
            var so = new SortedSet<int>();
            foreach (string p in System.IO.Ports.SerialPort.GetPortNames())
            {
                int n;
                if (p.StartsWith("COM", StringComparison.OrdinalIgnoreCase) && int.TryParse(p.Substring(3), out n)) so.Add(n);
            }
            if (hienTai > 0) so.Add(hienTai);
            foreach (int n in so) cboCom.Items.Add("COM" + n);
            if (hienTai > 0) cboCom.SelectedItem = "COM" + hienTai;
            else if (cboCom.Items.Count > 0) cboCom.SelectedIndex = 0;
        }

        /// <summary>Điền thông số của loại bộ IO trong danh mục.</summary>
        void ApDungMau(IoModuleTypeRecord t)
        {
            bool com = string.Equals(t.ConnectionType, "serial", StringComparison.OrdinalIgnoreCase);
            rdoCom.Checked = com;
            rdoTcp.Checked = !com;
            if (t.Port > 0) Dat(numPort, t.Port);
            cboBaud.SelectedItem = (t.BaudRate > 0 ? t.BaudRate : 9600).ToString(CultureInfo.InvariantCulture);
            if (cboBaud.SelectedIndex < 0) cboBaud.SelectedItem = "9600";
            Dat(numDiAddr, t.DiAddress);
            if (t.DiCount > 0) Dat(numKenh, t.DiCount);
            cboDiMode.SelectedIndex = t.DiMode == 2 ? 1 : 0;
            Dat(numDoAddr, t.DoAddress);
            Dat(numDoCount, t.DoCount);
            chkNangCao.Checked = false;   // mẫu có sẵn: không cần nhập thông số Modbus
            CapNhatKetNoi();
        }

        private void cboMau_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var t = cboMau.SelectedItem as IoModuleTypeRecord;
            if (t != null) ApDungMau(t);
        }

        private void rdoKetNoi_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatKetNoi();
        }

        /// <summary>Hiện ô IP / cổng hoặc cổng COM / baud theo kiểu kết nối.</summary>
        void CapNhatKetNoi()
        {
            bool com = rdoCom.Checked;
            label2.Visible = txtIP.Visible = lblPort.Visible = numPort.Visible = !com;
            lblCom.Visible = cboCom.Visible = lblBaud.Visible = cboBaud.Visible = com;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            bool com = rdoCom.Checked;
            int comPort = 0;
            string c = Convert.ToString(cboCom.SelectedItem ?? cboCom.Text) ?? "";
            if (com && (!c.StartsWith("COM", StringComparison.OrdinalIgnoreCase) || !int.TryParse(c.Substring(3), out comPort)))
            {
                lblLoi.Text = Lang.T("Chọn cổng COM của bộ IO.");
                return;
            }
            int baud;
            if (!int.TryParse(Convert.ToString(cboBaud.SelectedItem), out baud)) baud = 9600;

            string ip = com ? "" : txtIP.Text.Trim();
            var m = new IoModuleObject
            {
                ID = module != null ? module.ID : -1,
                Name = txtTen.Text.Trim(),
                ConnectionType = com ? "serial" : "tcp",
                IP = ip,
                Port = (int)numPort.Value,
                ComPort = comPort,
                BaudRate = baud,
                UnitId = (int)numUnit.Value,
                ModuleType = cboMau.Text.Trim(),
                ChannelCount = (int)numKenh.Value,
                DiAddress = (int)numDiAddr.Value,
                DiMode = cboDiMode.SelectedIndex == 1 ? 2 : 1,
                DoAddress = (int)numDoAddr.Value,
                DoCount = (int)numDoCount.Value
            };
            if (m.Name == "") m.Name = Lang.T("Bộ IO ") + m.Endpoint;

            string loi = IoModuleService.SaveIoModule(m);
            if (loi != null)
            {
                lblLoi.Text = loi;
                return;
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
