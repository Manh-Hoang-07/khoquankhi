using System.Linq;
using System.Text.RegularExpressions;

namespace STM_KhaiThac_AnNinh.Core.Plates
{
    /// <summary>
    /// Định dạng biển số hợp lệ. Cùng quy tắc với app Avigilon (Core/Plates/PlateFormat.cs) dùng lúc nhận dạng để ghi cờ
    /// IsDungDinhDangBS: sửa quy tắc thì sửa cả hai nơi.
    /// </summary>
    public static class PlateFormat
    {
        static readonly Regex[] Patterns =
        {
            new Regex("^[0-9]{2}([A-Z]|LD|KT|LA|LB|DA|HC|TD|MK|CD)-[0-9]{4,5}$"),    // ô tô: 30A-12345, 30LD-12345
            new Regex("^[0-9]{2}-([A-Z][1-9]|[A-Z]{2}|MD[1-9])-[0-9]{4,5}$"),       // xe máy: 30-A1-12345, 30-AB-12345, 30-MD1-12345
            new Regex("^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"),                              // quân đội: KP-34-56
            new Regex("^[0-9]{2}-[0-9]{3}-(NN|NG|QT|CV)-[0-9]{2}$"),                // ngoại giao, nước ngoài: 29-636-NN-11
            new Regex("^[0-9]{2}-(NN|NG|QT)-[0-9]{3}-[0-9]{2}$")                    // kiểu cũ: 29-NN-636-11
        };

        public static bool IsValid(string plate)
        {
            return !string.IsNullOrEmpty(plate) && plate.Length >= 8 && Patterns.Any(p => p.IsMatch(plate));
        }
    }
}
