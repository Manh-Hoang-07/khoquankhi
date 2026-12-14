using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;
using STM_KhaiThac_AnNinh.Models.AI;
using STM_KhaiThac_AnNinh.Core.Ui;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Live
{
    /// <summary>
    /// Đưa sự kiện MQTT (khuôn mặt, biển số, an ninh) lên các màn giám sát trực tiếp theo lô:
    /// đọc hàng đợi, parse JSON, đổi đường dẫn ảnh ở luồng nền; luồng giao diện chỉ thêm/cập nhật panel,
    /// với các FlowLayoutPanel tạm ngừng layout trong cả lô (một lần sắp xếp lại thay vì mỗi panel một lần).
    /// </summary>
    public static class LiveEventFeed
    {
        /// <summary>Số sự kiện tối đa mỗi lượt; phần còn lại để lượt timer sau.</summary>
        public const int MaxBatch = 50;

        /// <summary>
        /// Gọi ở luồng nền. prepare chạy cho từng sự kiện (đổi đường dẫn ảnh...), trả false để bỏ sự kiện đó.
        /// Sự kiện lỗi parse được ghi log và bỏ qua.
        /// </summary>
        public static List<KetQuaObjectAI> ReadBatch(BoundedQueue queue, Func<KetQuaObjectAI, bool> prepare)
        {
            var items = new List<KetQuaObjectAI>();
            string data;
            while (items.Count < MaxBatch && queue.TryDequeue(out data))
            {
                try
                {
                    KetQuaObjectAI item = JsonConvert.DeserializeObject<KetQuaObjectAI>(data);
                    if (item != null && (prepare == null || prepare(item))) items.Add(item);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong ReadBatch", ex);
                }
            }
            return items;
        }

        /// <summary>
        /// Gọi ở luồng nền: chuyển cả lô sang luồng giao diện một lần. apply(item, after) làm phần giao diện của từng sự kiện;
        /// việc cần chạy sau khi layout xong (popup, âm thanh) thì thêm vào after để không chạy khi panel đang tạm ngừng layout.
        /// </summary>
        public static void ApplyOnUi(Control owner, FlowLayoutPanel[] panels, List<KetQuaObjectAI> items, Action<KetQuaObjectAI, List<Action>> apply)
        {
            if (items.Count == 0 || owner.IsDisposed || !owner.IsHandleCreated) return;
            try
            {
                owner.Invoke((MethodInvoker)(() =>
                {
                    if (owner.IsDisposed) return;
                    var after = new List<Action>();
                    foreach (FlowLayoutPanel p in panels) p.SuspendLayout();
                    try
                    {
                        foreach (KetQuaObjectAI item in items)
                        {
                            try { apply(item, after); }
                            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong ApplyOnUi", ex); }
                        }
                    }
                    finally
                    {
                        foreach (FlowLayoutPanel p in panels) p.ResumeLayout(true);
                    }
                    foreach (Action a in after)
                    {
                        if (owner.IsDisposed) break;
                        try { a(); }
                        catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.App, "Lỗi trong ApplyOnUi", ex); }
                    }
                }));
            }
            catch (ObjectDisposedException) { }        // form đóng giữa chừng
            catch (InvalidOperationException) { }
        }

        /// <summary>Thêm panel lên đầu danh sách, giữ tối đa max panel (panel cũ nhất bị gỡ và giải phóng).</summary>
        public static void AddOnTop(FlowLayoutPanel flp, Control panel, int max)
        {
            flp.Controls.Add(panel);
            flp.Controls.SetChildIndex(panel, 0);
            // giữ đúng max panel (trước đây ">=" làm luôn thiếu 1 so với cấu hình)
            while (max > 0 && flp.Controls.Count > max)
                flp.Controls.RemoveAtAndDispose(flp.Controls.Count - 1);
        }
    }
}
