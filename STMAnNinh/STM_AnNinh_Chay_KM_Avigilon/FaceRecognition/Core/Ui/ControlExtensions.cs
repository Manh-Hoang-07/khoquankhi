using System.Windows.Forms;

namespace STM_AnNinh.Core.Ui
{
    public static class ControlExtensions
    {
        /// <summary>Bật vẽ đệm đôi cho control (DataGridView... không lộ thuộc tính DoubleBuffered): cuộn mượt, bớt nháy.</summary>
        public static void EnableDoubleBuffer(this Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(control, true, null);
        }
    }
}
