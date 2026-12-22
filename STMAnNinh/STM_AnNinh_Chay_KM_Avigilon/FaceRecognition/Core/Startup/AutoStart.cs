using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Reports;

namespace STM_AnNinh.Core.Startup
{
    /// <summary>
    /// Tự mở phần mềm khi đăng nhập Windows, bằng tác vụ trong Task Scheduler chạy với quyền cao nhất.
    /// Không dùng mục Run của registry: phần mềm đòi quyền quản trị (app.manifest) nên Windows bỏ qua mục đó.
    /// </summary>
    public static class AutoStart
    {
        public static bool IsEnabled(string name)
        {
            string error;
            return Run("/Query /TN " + Quote(name), out error) == 0;
        }

        /// <summary>Tạo hoặc xóa tác vụ. Không làm được thì ném <see cref="UserMessageException"/>.</summary>
        public static void Set(string name, bool enabled)
        {
            string error;
            int code;
            if (enabled)
            {
                string file = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xml");
                File.WriteAllText(file, TaskXml(Application.ExecutablePath, WindowsIdentity.GetCurrent().Name), Encoding.Unicode);
                try
                {
                    code = Run("/Create /TN " + Quote(name) + " /XML " + Quote(file) + " /F", out error);
                }
                finally
                {
                    File.Delete(file);
                }
            }
            else
            {
                if (!IsEnabled(name)) return;
                code = Run("/Delete /TN " + Quote(name) + " /F", out error);
            }

            if (code != 0)
                throw new UserMessageException(Denied(), new Exception("schtasks mã " + code + ": " + error));
            AppLog.Add(LogType.Info, LogModule.App, enabled ? "Đã bật tự khởi động" : "Đã tắt tự khởi động", data: new { task = name });
        }

        static string Denied()
        {
            return ReportText.T("Windows không cho phép thay đổi. Hãy chạy phần mềm bằng quyền quản trị rồi thử lại.",
                                        "Windows did not allow the change. Run the software as administrator and try again.");
        }

        // Mặc định của Task Scheduler không hợp với phần mềm giám sát: tắt sau 3 ngày, không chạy khi dùng pin, ưu tiên thấp.
        static string TaskXml(string exe, string user)
        {
            string account = SecurityElement.Escape(user);
            return "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                "  <Triggers><LogonTrigger><Enabled>true</Enabled><UserId>" + account + "</UserId></LogonTrigger></Triggers>\r\n" +
                "  <Principals><Principal id=\"Author\"><UserId>" + account + "</UserId>" +
                "<LogonType>InteractiveToken</LogonType><RunLevel>HighestAvailable</RunLevel></Principal></Principals>\r\n" +
                "  <Settings>\r\n" +
                "    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
                "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
                "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
                "    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n" +
                "    <Priority>5</Priority>\r\n" +
                "  </Settings>\r\n" +
                "  <Actions Context=\"Author\"><Exec><Command>" + SecurityElement.Escape(exe) + "</Command>" +
                "<WorkingDirectory>" + SecurityElement.Escape(Path.GetDirectoryName(exe)) + "</WorkingDirectory></Exec></Actions>\r\n" +
                "</Task>\r\n";
        }

        static string Quote(string value)
        {
            return "\"" + value + "\"";
        }

        static int Run(string arguments, out string error)
        {
            // đường dẫn đầy đủ: phần mềm chạy quyền quản trị, không lấy nhầm schtasks.exe ở thư mục khác
            var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "schtasks.exe"), arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
            };
            using (var process = Process.Start(info))
            {
                error = process.StandardError.ReadToEnd().Trim();
                process.WaitForExit();
                return process.ExitCode;
            }
        }
    }
}
