using System;
using System.Data.Common;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using Npgsql;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Reports;

namespace STM_KhaiThac_AnNinh.Core.Common
{
    /// <summary>
    /// Lỗi do phần mềm tự ném ra, câu chữ viết cho người dùng đọc.
    /// Chi tiết kỹ thuật (nếu có) để ở <paramref name="inner"/>: chỉ vào log, không hiện ra.
    /// </summary>
    public class UserMessageException : InvalidOperationException
    {
        public UserMessageException(string message) : base(message) { }
        public UserMessageException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>
    /// Đổi lỗi thành câu người dùng đọc được. Mọi chỗ hiện lỗi lên giao diện đi qua đây,
    /// không đưa thẳng ex.Message / ex.ToString() ra màn hình.
    /// </summary>
    public static class UserError
    {
        static readonly object gate = new object();
        static string lastLogged;
        static DateTime lastLoggedAt;

        /// <summary>Ghi nguyên lỗi vào log và trả về câu để hiện.</summary>
        public static string Text(Exception ex)
        {
            if (ex == null) return Unknown;
            Log(ex);
            return Describe(ex);
        }

        /// <summary>Câu cho một lần gọi máy chủ bị trả mã lỗi HTTP (null = không nhận được trả lời).</summary>
        public static string Http(int? status)
        {
            if (status == null || status == 0)
                return T("Không kết nối được máy chủ. Vui lòng kiểm tra mạng hoặc báo quản trị viên.",
                         "Cannot reach the server. Please check the network or contact the administrator.");
            if (status == 401 || status == 403)
                return T("Sai tài khoản hoặc mật khẩu, hoặc không đủ quyền.", "Wrong user name or password, or permission denied.");
            AppLog.Add(LogType.Error, LogModule.Api, "Máy chủ trả mã lỗi", data: new { status });
            return T("Máy chủ báo lỗi. Vui lòng báo quản trị viên.", "The server returned an error. Please contact the administrator.");
        }

        // nơi gọi lặp lại liên tục (chờ kết nối lại, vẽ lại lưới) không được làm đầy log
        static void Log(Exception ex)
        {
            string key = ex.GetType().FullName + "|" + ex.Message + "|" + ex.GetBaseException().Message;
            lock (gate)
            {
                if (key == lastLogged && DateTime.UtcNow - lastLoggedAt < TimeSpan.FromMinutes(1)) return;
                lastLogged = key;
                lastLoggedAt = DateTime.UtcNow;
            }
            AppLog.Add(LogType.Error, LogModule.UI, "Lỗi đã báo cho người dùng", ex);
        }

        static string Describe(Exception ex)
        {
            // câu phần mềm tự viết cho người dùng thì giữ nguyên
            for (Exception e = ex; e != null; e = e.InnerException)
                if (IsUserMessage(e)) return e.Message;

            for (Exception e = ex; e != null; e = e.InnerException)
            {
                var pg = e as PostgresException;
                if (pg != null) return Database(pg);
                if (e is SmtpException)
                    return T("Không gửi được email. Vui lòng kiểm tra cấu hình máy chủ thư.",
                             "The email could not be sent. Please check the mail server settings.");
            }

            for (Exception e = ex; e != null; e = e.InnerException)
            {
                if (e is TimeoutException || e is OperationCanceledException)
                    return T("Máy chủ phản hồi quá lâu. Vui lòng thử lại.",
                             "The server took too long to respond. Please try again.");
                if (e is SocketException || e is WebException || e is NpgsqlException
                    || e.GetType().FullName == "System.Net.Http.HttpRequestException")
                    return T("Không kết nối được máy chủ. Vui lòng kiểm tra mạng hoặc báo quản trị viên.",
                             "Cannot reach the server. Please check the network or contact the administrator.");
            }

            for (Exception e = ex; e != null; e = e.InnerException)
            {
                if (e is UnauthorizedAccessException)
                    return T("Không có quyền truy cập file hoặc thư mục.", "Access to the file or folder is denied.");
                if (e is FileNotFoundException || e is DirectoryNotFoundException)
                    return T("Không tìm thấy file hoặc thư mục.", "The file or folder was not found.");
                if (e is IOException)
                    return T("Không đọc hoặc ghi được file. File có thể đang mở ở chương trình khác, hoặc ổ đĩa đã đầy.",
                             "The file could not be read or written. It may be open in another program, or the disk may be full.");
                if (e is DbException)
                    return T("Không đọc hoặc ghi được cơ sở dữ liệu. Vui lòng báo quản trị viên.",
                             "The database could not be read or written. Please contact the administrator.");
                if (e is OutOfMemoryException)
                    return T("Máy tính không đủ bộ nhớ để thực hiện. Vui lòng đóng bớt cửa sổ rồi thử lại.",
                             "Not enough memory. Close some windows and try again.");
            }

            return Unknown;
        }

        // các loại lỗi của phần mềm mà Message đã là câu cho người dùng
        static bool IsUserMessage(Exception e)
        {
            if (e is UserMessageException) return true;
            switch (e.GetType().Name)
            {
                case "MasterKeyException":
                case "BackupBusyException":
                case "SchemaTooNewException":
                case "NotifyPermanentException":
                case "SecretKeyException":
                    return true;
                default:
                    return false;
            }
        }

        static string Database(PostgresException pg)
        {
            switch (pg.SqlState)
            {
                case "28P01":
                case "28000":
                    return T("Sai tài khoản hoặc mật khẩu cơ sở dữ liệu.", "Wrong database user name or password.");
                case "3D000":
                    return T("Cơ sở dữ liệu chưa được tạo.", "The database does not exist.");
                case "42501":
                    return T("Tài khoản cơ sở dữ liệu không đủ quyền.", "The database account does not have permission.");
                case "23505":
                    return T("Dữ liệu bị trùng với bản ghi đã có.", "The data duplicates an existing record.");
                case "23503":
                    return T("Dữ liệu đang được dùng ở nơi khác nên không thực hiện được.", "The data is in use elsewhere.");
                default:
                    return T("Cơ sở dữ liệu báo lỗi (mã ", "The database returned an error (code ") + pg.SqlState
                         + T("). Vui lòng báo quản trị viên.", "). Please contact the administrator.");
            }
        }

        static string Unknown
        {
            get
            {
                return T("Đã xảy ra lỗi. Vui lòng thử lại, nếu vẫn lỗi hãy báo quản trị viên.",
                         "Something went wrong. Please try again, or contact the administrator.");
            }
        }

        static string T(string vi, string en) { return ReportText.T(vi, en); }
    }
}
