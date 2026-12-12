using System.Linq;
using System.Windows.Forms;

namespace STM_KhaiThac_AnNinh.Core.Ui
{
    /// <summary>
    /// Gỡ control khỏi container và giải phóng luôn. Controls.Remove / RemoveAt / Clear của WinForms
    /// không Dispose control bị gỡ, nên các panel tạo động (khuôn mặt, biển số...) để lại handle cửa sổ
    /// và ảnh trong bộ nhớ, app chạy lâu sẽ chậm dần rồi lỗi "Error creating window handle".
    /// Việc Dispose được hoãn tới sau thông điệp hiện tại (BeginInvoke) để an toàn khi lệnh gỡ
    /// chạy ngay trong sự kiện của chính control bị gỡ (ví dụ bấm vào một panel làm nạp lại danh sách).
    /// </summary>
    public static class ControlExtensions
    {
        public static void RemoveAndDispose(this Control.ControlCollection controls, Control control)
        {
            if (control == null) return;
            controls.Remove(control);
            DisposeLater(controls.Owner, control);
        }

        public static void RemoveAtAndDispose(this Control.ControlCollection controls, int index)
        {
            if (index < 0 || index >= controls.Count) return;
            Control control = controls[index];
            controls.RemoveAt(index);
            DisposeLater(controls.Owner, control);
        }

        public static void ClearAndDispose(this Control.ControlCollection controls)
        {
            Control[] old = controls.Cast<Control>().ToArray();
            controls.Clear();
            DisposeLater(controls.Owner, old);
        }

        /// <summary>
        /// Đổ nhiều dòng vào lưới một lượt: tạm tắt tự co dòng/cột (AllCells... đo lại mọi ô sau MỖI dòng thêm vào)
        /// và tạm ngừng layout, xong thì trả lại chế độ cũ để lưới đo kích thước đúng một lần.
        /// </summary>
        public static void BulkUpdate(this DataGridView grid, MethodInvoker fill)
        {
            DataGridViewAutoSizeRowsMode rowsMode = grid.AutoSizeRowsMode;
            DataGridViewAutoSizeColumnsMode colsMode = grid.AutoSizeColumnsMode;
            bool measureColumns = colsMode != DataGridViewAutoSizeColumnsMode.None && colsMode != DataGridViewAutoSizeColumnsMode.Fill;
            grid.SuspendLayout();
            try
            {
                if (rowsMode != DataGridViewAutoSizeRowsMode.None) grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                if (measureColumns) grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                fill();
            }
            finally
            {
                if (measureColumns) grid.AutoSizeColumnsMode = colsMode;
                if (rowsMode != DataGridViewAutoSizeRowsMode.None) grid.AutoSizeRowsMode = rowsMode;
                grid.ResumeLayout();
            }
        }

        /// <summary>Bật vẽ đệm đôi cho control (DataGridView, FlowLayoutPanel... không lộ thuộc tính DoubleBuffered): bớt nháy khi cuộn/cập nhật.</summary>
        public static void EnableDoubleBuffer(this Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(control, true, null);
        }

        static void DisposeLater(Control owner, params Control[] items)
        {
            if (items.Length == 0) return;
            MethodInvoker dispose = () => { foreach (Control c in items) if (!c.IsDisposed) c.Dispose(); };
            if (owner != null && owner.IsHandleCreated && !owner.IsDisposed)
                owner.BeginInvoke(dispose);
            else
                dispose();
        }
    }
}
