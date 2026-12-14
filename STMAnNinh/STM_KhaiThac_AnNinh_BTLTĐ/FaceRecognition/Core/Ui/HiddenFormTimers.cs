using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Ui
{
    /// <summary>
    /// Form không bị tạm dừng timer khi bị ẩn: việc của nó phải chạy tiếp ở nền
    /// (phân tích video đang chạy, trạng thái thiết bị / cảnh báo tủ kỹ thuật).
    /// </summary>
    public interface IKeepRunningWhenHidden { }

    /// <summary>
    /// Các màn báo cáo nhúng trong MainForm chỉ bị Hide() khi chuyển màn (để giữ kết quả tìm kiếm), nên timer của chúng
    /// vẫn chạy: đọc hàng đợi cảnh báo (tranh với màn đang xem), chạy BackgroundWorker, Invoke lên giao diện vô ích.
    /// Gắn vào form: khi form ẩn thì tắt các timer đang bật và nhớ lại; khi hiện lại thì bật lại đúng các timer đó.
    /// Timer đang tắt lúc ẩn thì vẫn tắt khi hiện lại (không bật nhầm timer form chủ động dừng).
    /// </summary>
    public static class HiddenFormTimers
    {
        const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static void PauseWhileHidden(Form form)
        {
            if (form == null || form is IKeepRunningWhenHidden) return;

            var paused = new List<Timer>();
            form.VisibleChanged += (s, e) =>
            {
                try
                {
                    if (form.IsDisposed) return;
                    if (!form.Visible)
                    {
                        foreach (Timer t in FindTimers(form))
                        {
                            if (t.Enabled && !paused.Contains(t))
                            {
                                t.Enabled = false;
                                paused.Add(t);
                            }
                        }
                    }
                    else
                    {
                        foreach (Timer t in paused) t.Enabled = true;
                        paused.Clear();
                    }
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Không tạm dừng / chạy lại được timer của", ex, new { getTypeName = form.GetType().Name });
                }
            };
            form.Disposed += (s, e) => paused.Clear();
        }

        // Timer khai báo là field (Designer) của form và của các UserControl con
        static IEnumerable<Timer> FindTimers(Control root)
        {
            var result = new List<Timer>();
            Collect(root, result);
            return result;
        }

        static void Collect(Control c, List<Timer> result)
        {
            if (c is Form || c is UserControl)
            {
                foreach (FieldInfo f in TimerFields(c.GetType()))
                {
                    var timer = f.GetValue(c) as Timer;
                    if (timer != null && !result.Contains(timer)) result.Add(timer);
                }
            }
            foreach (Control child in c.Controls)
                Collect(child, result);
        }

        // field kiểu Timer theo từng kiểu control (cache: các panel khuôn mặt/biển số lặp lại hàng trăm lần)
        static readonly Dictionary<Type, FieldInfo[]> fieldCache = new Dictionary<Type, FieldInfo[]>();

        static FieldInfo[] TimerFields(Type type)
        {
            FieldInfo[] fields;
            if (fieldCache.TryGetValue(type, out fields)) return fields;
            var list = new List<FieldInfo>();
            for (Type t = type; t != null && t != typeof(Form) && t != typeof(UserControl); t = t.BaseType)
                foreach (FieldInfo f in t.GetFields(InstanceFields))
                    if (f.FieldType == typeof(Timer)) list.Add(f);
            fields = list.ToArray();
            fieldCache[type] = fields;
            return fields;
        }
    }
}
