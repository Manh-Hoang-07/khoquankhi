using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using STM_CanhBao.Data.Repository;
using STM_CanhBao.Core.Common;

namespace STM_CanhBao.Controls.Common
{
    /// <summary>
    /// Bảng phân quyền RBAC: mỗi dòng là 1 chức năng (resource), mỗi cột là 1 hành động (action).
    /// Dựng hoàn toàn từ tbl_permissions nên thêm quyền mới vào DB là tự hiện ra, không cần sửa form.
    /// Ô nào DB không có quyền tương ứng thì để trống (không tick được).
    /// </summary>
    public class PermissionMatrix : DataGridView
    {
        const string ViewAction = "view";

        // hành động theo thứ tự hiển thị; hành động lạ trong DB được xếp sau
        static readonly string[] ActionOrder = { "view", "create", "update", "delete", "manage" };

        readonly Dictionary<string, string> codeByCell = new Dictionary<string, string>(); // "dòng|hành động" -> mã quyền
        readonly Dictionary<string, DataGridViewCheckBoxCell> cellByCode = new Dictionary<string, DataGridViewCheckBoxCell>();
        bool binding;
        // quyền của vai trò không thuộc danh sách đang hiển thị (module khác): giữ nguyên khi lưu
        readonly HashSet<string> hiddenKept = new HashSet<string>();

        public PermissionMatrix()
        {
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            RowHeadersVisible = false;
            SelectionMode = DataGridViewSelectionMode.CellSelect;
            MultiSelect = false;
            BackgroundColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 30;
            RowTemplate.Height = 28;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            EnableHeadersVisualStyles = false;
            ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 79, 159);
            ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 79, 159);
            ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 252);
            DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        /// <summary>Chỉ xem (dùng ở form Người dùng: quyền do Vai trò quyết định).</summary>
        public bool ViewOnly { get; set; }

        static string RowKey(PermissionRecord p) { return p.Resource == "system" ? p.Code : p.Resource; }
        static string ColumnAction(PermissionRecord p) { return p.Resource == "system" ? "manage" : p.Action; }

        static bool En { get { return StaticPool.language == "en-US"; } }

        // nhóm theo menu chính của ứng dụng, theo thứ tự hiển thị
        static readonly string[] GroupOrder = { "system", "data", "report", "other" };

        static string GroupLabel(string group)
        {
            switch (group)
            {
                case "system": return En ? "SYSTEM menu" : "Menu HỆ THỐNG";
                case "data": return En ? "DATA menu" : "Menu DỮ LIỆU";
                case "report": return En ? "REPORT menu" : "Menu BÁO CÁO";
                default: return En ? "OTHER" : "KHÁC";
            }
        }

        /// <summary>Nhóm menu, nhãn và mô tả phạm vi (các menu/nút mà quyền này mở) của 1 chức năng.</summary>
        static void ResourceInfo(string resource, out string group, out string label, out string tip)
        {
            group = "report";
            string other = En ? "Used by other STM applications sharing this database; no screen here uses it." : "Dùng ở các ứng dụng STM khác chung DB; ứng dụng này chưa có màn hình dùng.";
            switch (resource)
            {
                case "user":
                    group = "system";
                    label = En ? "Accounts" : "Tài khoản";
                    tip = En ? "Add, edit, delete accounts." : "Thêm, sửa, xóa tài khoản người dùng.";
                    break;
                case "role":
                    group = "system";
                    label = En ? "Roles" : "Vai trò";
                    tip = En ? "Add, edit, delete roles and their permissions." : "Thêm, sửa, xóa vai trò và quyền của vai trò.";
                    break;
                case "machine":
                    group = "system";
                    label = En ? "Processing machines" : "Máy xử lý";
                    tip = En ? "Processing machine list (CMS-AIS)." : "Danh mục máy xử lý (CMS-AIS).";
                    break;
                case "system.option":
                    group = "system";
                    label = En ? "System options" : "Tùy chọn hệ thống";
                    tip = En ? "Allows saving the system options." : "Cho phép lưu tùy chọn hệ thống.";
                    break;
                case "system.connection":
                    group = "system";
                    label = En ? "Database settings" : "Cấu hình CSDL";
                    tip = En ? "Database connection settings." : "Cấu hình kết nối cơ sở dữ liệu.";
                    break;
                case "notify":
                    group = "system";
                    label = En ? "Notifications & recipients" : "Thông báo, người nhận";
                    tip = En ? "Email / SMS / Zalo settings and alert recipients." : "Cài đặt Email / SMS / Zalo và người nhận cảnh báo.";
                    break;
                case "system_log":
                    group = "system";
                    label = En ? "System log report" : "Báo cáo nhật ký hệ thống";
                    tip = En ? "View the log report (exploitation application)." : "Xem báo cáo nhật ký (phần mềm Khai Thác).";
                    break;
                case "checkpoint":
                    group = "data";
                    label = En ? "Monitoring points & system data" : "Điểm giám sát, dữ liệu hệ thống";
                    tip = En ? "Add, edit, delete monitoring points, locations, schedules." : "Thêm, sửa, xóa điểm giám sát, địa điểm, lịch.";
                    break;
                case "device":
                    group = "data";
                    label = En ? "Device declaration" : "Khai báo thiết bị";
                    tip = En ? "IO boxes, technical cabinets, monitored computers." : "Bộ IO, tủ kỹ thuật, máy tính cần giám sát.";
                    break;
                case "device_alert_report":
                    group = "report";
                    label = En ? "Device alert report" : "Báo cáo cảnh báo thiết bị";
                    tip = En ? "View the device alert report." : "Xem báo cáo cảnh báo thiết bị.";
                    break;
                case "employee":
                    group = "data";
                    label = En ? "People & vehicle data" : "Dữ liệu người, xe";
                    tip = other;
                    break;
                case "event_report":
                    label = En ? "Event reports" : "Báo cáo sự kiện";
                    tip = other;
                    break;
                case "thumbnail_report":
                    label = En ? "Image reports" : "Báo cáo ảnh";
                    tip = other;
                    break;
                case "match_report":
                    label = En ? "Face comparison report" : "Báo cáo đối chiếu khuôn mặt";
                    tip = other;
                    break;
                default:
                    group = "other";
                    label = resource;
                    tip = other;
                    break;
            }
        }
        static string ActionLabel(string action)
        {
            switch (action)
            {
                case "view": return En ? "View" : "Xem";
                case "create": return En ? "Add" : "Thêm";
                case "update": return En ? "Edit" : "Sửa";
                case "delete": return En ? "Delete" : "Xóa";
                case "manage": return En ? "Manage" : "Quản lý";
                default: return action;
            }
        }

        /// <summary>Dựng bảng từ danh sách quyền trong DB và tick sẵn các quyền đã có.</summary>
        public void Bind(IList<PermissionRecord> all, ISet<string> selected)
        {
            binding = true;
            try
            {
                Columns.Clear();
                Rows.Clear();
                codeByCell.Clear();
                cellByCode.Clear();
                hiddenKept.Clear();
                if (selected != null)
                    foreach (string c in selected)
                        if (!all.Any(x => x.Code == c)) hiddenKept.Add(c);

                var actions = all.Select(ColumnAction).Distinct()
                    .OrderBy(a => { int i = Array.IndexOf(ActionOrder, a); return i < 0 ? int.MaxValue : i; })
                    .ThenBy(a => a, StringComparer.Ordinal).ToList();
                var resources = all.Select(RowKey).Distinct().ToList(); // giữ thứ tự khai báo trong DB

                var colName = new DataGridViewTextBoxColumn { Name = "colResource", HeaderText = En ? "Function" : "Chức năng", ReadOnly = true, FillWeight = 220 };
                colName.SortMode = DataGridViewColumnSortMode.NotSortable;
                Columns.Add(colName);
                foreach (string a in actions)
                {
                    var c = new DataGridViewCheckBoxColumn { Name = "col_" + a, HeaderText = ActionLabel(a), FillWeight = 60, Tag = a };
                    c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    Columns.Add(c);
                }

                // gom chức năng theo nhóm menu; trong nhóm giữ thứ tự khai báo trong DB
                var infos = resources.Select(res =>
                {
                    string g, l, t;
                    ResourceInfo(res, out g, out l, out t);
                    return new { Res = res, Group = g, Label = l, Tip = t };
                }).ToList();

                foreach (string grp in GroupOrder)
                {
                    var inGroup = infos.Where(x => x.Group == grp).ToList();
                    if (inGroup.Count == 0) continue;

                    // dòng tiêu đề nhóm
                    int h = Rows.Add();
                    DataGridViewRow head = Rows[h];
                    head.Tag = HeaderTag;
                    head.Height = 24;
                    head.Cells[0].Value = GroupLabel(grp);
                    foreach (DataGridViewCell hc in head.Cells) { hc.Tag = HeaderTag; hc.ReadOnly = true; }

                    foreach (var info in inGroup)
                    {
                    string res = info.Res;
                    int r = Rows.Add();
                    DataGridViewRow row = Rows[r];
                    row.Tag = res;
                    row.Cells[0].Value = info.Label;
                    row.Cells[0].ToolTipText = info.Tip;
                    for (int i = 0; i < actions.Count; i++)
                    {
                        PermissionRecord p = all.FirstOrDefault(x => RowKey(x) == res && ColumnAction(x) == actions[i]);
                        if (p == null)
                        {
                            // không có quyền này cho chức năng này: ô xám, không thao tác được
                            var blank = row.Cells[i + 1];
                            blank.Value = false;
                            blank.Tag = BlankTag; // vẽ ô trống ở OnCellPainting
                            blank.ReadOnly = true;
                            continue;
                        }
                        var cell = (DataGridViewCheckBoxCell)row.Cells[i + 1];
                        cell.Value = selected != null && selected.Contains(p.Code);
                        cell.ReadOnly = ViewOnly;
                        cell.ToolTipText = info.Tip + "\n[" + p.Code + "]";
                        codeByCell[res + "|" + actions[i]] = p.Code;
                        cellByCode[p.Code] = cell;
                    }
                    }
                }

                ReadOnly = false; // từng ô tự quyết định ReadOnly; ViewOnly áp lên ô quyền ở trên
                ClearSelection();
            }
            finally { binding = false; }
        }

        /// <summary>Các mã quyền đang được tick.</summary>
        public HashSet<string> GetSelected()
        {
            if (IsCurrentCellInEditMode) EndEdit();
            var set = new HashSet<string>();
            foreach (var kv in cellByCode)
                if (kv.Value.Value is bool && (bool)kv.Value.Value) set.Add(kv.Key);
            set.UnionWith(hiddenKept);
            return set;
        }

        /// <summary>Đổi quyền hiển thị (dùng khi đổi Vai trò ở form Người dùng).</summary>
        public void SetSelected(ISet<string> selected)
        {
            binding = true;
            try
            {
                foreach (var kv in cellByCode)
                    kv.Value.Value = selected != null && selected.Contains(kv.Key);
            }
            finally { binding = false; }
        }

        const string BlankTag = "blank";
        const string HeaderTag = "group";
        Font headerFont;
        Font HeaderFont { get { return headerFont ?? (headerFont = new Font(Font, FontStyle.Bold)); } }

        // ô không có quyền tương ứng: tô nền xám, không vẽ checkbox; dòng nhóm menu: nền xanh nhạt + chữ đậm
        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string tag = Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as string;
                if (tag == BlankTag)
                {
                    using (var b = new SolidBrush(Color.FromArgb(240, 240, 240)))
                        e.Graphics.FillRectangle(b, e.CellBounds);
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
                    e.Handled = true;
                    return;
                }
                if (tag == HeaderTag)
                {
                    using (var b = new SolidBrush(Color.FromArgb(214, 227, 244)))
                        e.Graphics.FillRectangle(b, e.CellBounds);
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
                    if (e.ColumnIndex == 0 && e.Value != null)
                        TextRenderer.DrawText(e.Graphics, e.Value.ToString(), HeaderFont,
                            new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y, e.CellBounds.Width * 3, e.CellBounds.Height),
                            Color.FromArgb(0, 79, 159), TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoClipping);
                    e.Handled = true;
                    return;
                }
            }
            base.OnCellPainting(e);
        }

        protected override void OnCurrentCellDirtyStateChanged(EventArgs e)
        {
            base.OnCurrentCellDirtyStateChanged(e);
            if (IsCurrentCellDirty && CurrentCell is DataGridViewCheckBoxCell)
                CommitEdit(DataGridViewDataErrorContexts.Commit); // ghi nhận tick ngay khi bấm
        }

        // "Xem" là điều kiện của Thêm/Sửa/Xóa: tick Thêm/Sửa/Xóa thì tự tick Xem; bỏ Xem thì bỏ các ô còn lại cùng dòng.
        protected override void OnCellValueChanged(DataGridViewCellEventArgs e)
        {
            base.OnCellValueChanged(e);
            if (binding || ViewOnly || e.RowIndex < 0 || e.ColumnIndex < 1) return;

            string res = Rows[e.RowIndex].Tag as string;
            string action = Columns[e.ColumnIndex].Tag as string;
            var cell = Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewCheckBoxCell;
            if (res == null || action == null || cell == null) return;

            bool on = cell.Value is bool && (bool)cell.Value;
            binding = true;
            try
            {
                if (action == ViewAction)
                {
                    if (!on)
                        foreach (string a in new[] { "create", "update", "delete" })
                            SetIfExists(res, a, false);
                }
                else if (on && (action == "create" || action == "update" || action == "delete"))
                {
                    SetIfExists(res, ViewAction, true);
                }
            }
            finally { binding = false; }
        }

        void SetIfExists(string res, string action, bool value)
        {
            string code;
            DataGridViewCheckBoxCell c;
            if (codeByCell.TryGetValue(res + "|" + action, out code) && cellByCode.TryGetValue(code, out c))
                c.Value = value;
        }
    }
}
