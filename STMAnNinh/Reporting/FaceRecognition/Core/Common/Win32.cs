using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM_KhaiThac_AnNinh.Core.Common
{
    using System;
    using System.Runtime.InteropServices;

    /// <summary>
    /// Windows API functions and structures.
    /// </summary>
    /// 
    /// <remarks>The class provides Video for Windows and some other Win32 functions and structurs.</remarks>
    /// 
    internal static class Win32
    {
        // GetSystemMetrics - retrieve various system metrics and
        // system configuration settings
        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(
            [MarshalAs(UnmanagedType.I4)] SystemMetrics metric);

        [DllImport("user32.dll")]
        public static extern void
            SetWindowPos(IntPtr hwnd, IntPtr hwndInsertAfter,
                         int X, int Y, int width, int height, uint flags);

        // System metrics
        public enum SystemMetrics
        {
            CXSCREEN = 0,
            CYSCREEN = 1,
            CYCAPTION = 4,
            CYMENU = 15,
            CXFRAME = 32,
            CYFRAME = 33
        }

        private static IntPtr HWND_TOP = IntPtr.Zero;
        private const int SWP_SHOWWINDOW = 64; // 0x0040

        public static void SetWinFullScreen(IntPtr hwnd, int x, int y)
        {
            SetWindowPos(hwnd, HWND_TOP, x, y, GetSystemMetrics(SystemMetrics.CXSCREEN), GetSystemMetrics(SystemMetrics.CYSCREEN), SWP_SHOWWINDOW);
        }

        /// <summary>
        /// Copy a block of memory.
        /// </summary>
        /// 
        /// <param name="dst">Destination pointer.</param>
        /// <param name="src">Source pointer.</param>
        /// <param name="count">Memory block's length to copy.</param>
        /// 
        /// <returns>Return's the value of <b>dst</b> - pointer to destination.</returns>
        /// 
        [DllImport("ntdll.dll")]
        public static extern int memcpy(
            int dst,
            int src,
            int count);
    }
}
