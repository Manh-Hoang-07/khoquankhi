using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using AForge.Vision.Motion;
using Nest;
using Newtonsoft.Json;
using Pg;
using Serilog;
using SilverSea.IODevice;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

namespace STM_AnNinh.Core
{
    public partial class Configuration
    {
        #region check format of license plate number bang Regex
        public bool IsLicensePlateNumber(string plateNumber)
        {
            if (!string.IsNullOrEmpty(plateNumber) && plateNumber.Length >= 8 && plateNumber.Contains('-'))
            {
                // 1. car
                string format = "^[0-9]{2}[A-Z]{1}-[0-9]{4,5}$"; // Car: 30A-1234, 30A-12345
                Regex regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 2. motor
                format = "^[0-9]{2}-[A-Z]{1}[1-9]{1}-[0-9]{4,5}$"; // Motor: 30-A1-1234, 30-A1-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 3. car LD
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe của các doanh nghiệp có vốn nước ngoài, xe thuê của nước ngoài, xe của Công ty nước ngoài trúng thầu có ký hiệu "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 4. car QĐ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 5. motor MĐ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe máy điện có ký hiệu "MĐ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 6. motor 50cc
                format = "^[0-9]{2}-[A-Z]{2}-[0-9]{4,5}$"; // 30-AB-1234, 30-AB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 7. car NN
                format = "^[0-9]{2}-[0-9]{3}-NN-[0-9]{2}$"; // 29-636-NN-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 8. car NN old
                format = "^[0-9]{2}-NN-[0-9]{3}-[0-9]{2}$"; // 29-NN-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 9. car NG
                format = "^[0-9]{2}-[0-9]{3}-NG-[0-9]{2}$"; // 29-636-NG-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 10. car NG old
                format = "^[0-9]{2}-NG-[0-9]{3}-[0-9]{2}$"; // 29-NG-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 11. car QT
                format = "^[0-9]{2}-[0-9]{3}-QT-[0-9]{2}$"; // 29-636-QT-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 12. car QT old
                format = "^[0-9]{2}-QT-[0-9]{3}-[0-9]{2}$"; // 29-QT-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 13. car CV
                format = "^[0-9]{2}-[0-9]{3}-CV-[0-9]{2}$"; // 29-636-CV-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 14. KT
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe Quân đội làm kinh tế có ký hiệu "KT";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 15. LA
                format = "^[0-9]{2}LA-[0-9]{4,5}$"; // 30LA-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 16. LB
                format = "^[0-9]{2}LB-[0-9]{4,5}$"; // 30LB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 17. DA
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe của các Ban quản lý dự án do nước ngoài đầu tư có ký hiệu "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ô tô phạm vi hoạt động hạn chế có ký hiệu "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cơ giới sản xuất, lắp ráp trong nước, được Thủ tướng Chính phủ cho phép triển khai thí điểm có ký hiệu "TĐ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 Máy kéo có ký hiệu "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyên dùng của lực lượng Công an nhân dân sử dụng vào mục đích an ninh: Biển số nền màu xanh, chữ và số màu trắng có ký hiệu "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return true;
            }
            return false;
        }


        public string IsLicensePlateNumberWithVehicleTyoe(string plateNumber)
        {
            if (!string.IsNullOrEmpty(plateNumber) && plateNumber.Length >= 8 && plateNumber.Contains('-'))
            {
                // 1. car
                string format = "^[0-9]{2}[A-Z]{1}-[0-9]{4,5}$"; // Car: 30A-1234, 30A-12345
                Regex regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car";

                // 2. motor
                format = "^[0-9]{2}-[A-Z]{1}[1-9]{1}-[0-9]{4,5}$"; // Motor: 30-A1-1234, 30-A1-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor";

                // 3. car LD
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe của các doanh nghiệp có vốn nước ngoài, xe thuê của nước ngoài, xe của Công ty nước ngoài trúng thầu có ký hiệu "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LD";

                // 4. car QĐ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QĐ";

                // 5. motor MĐ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe máy điện có ký hiệu "MĐ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor MĐ";

                // 6. motor 50cc
                format = "^[0-9]{2}-[A-Z]{2}-[0-9]{4,5}$"; // 30-AB-1234, 30-AB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor 50cc";

                // 7. car NN
                format = "^[0-9]{2}-[0-9]{3}-NN-[0-9]{2}$"; // 29-636-NN-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NN";

                // 8. car NN old
                format = "^[0-9]{2}-NN-[0-9]{3}-[0-9]{2}$"; // 29-NN-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NN old";

                // 9. car NG
                format = "^[0-9]{2}-[0-9]{3}-NG-[0-9]{2}$"; // 29-636-NG-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NG";

                // 10. car NG old
                format = "^[0-9]{2}-NG-[0-9]{3}-[0-9]{2}$"; // 29-NG-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car NG old";

                // 11. car QT
                format = "^[0-9]{2}-[0-9]{3}-QT-[0-9]{2}$"; // 29-636-QT-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QT";

                // 12. car QT old
                format = "^[0-9]{2}-QT-[0-9]{3}-[0-9]{2}$"; // 29-QT-636-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QT old";

                // 13. car CV
                format = "^[0-9]{2}-[0-9]{3}-CV-[0-9]{2}$"; // 29-636-CV-11
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car CV";

                // 14. KT
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe Quân đội làm kinh tế có ký hiệu "KT";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car KT";

                // 15. LA
                format = "^[0-9]{2}LA-[0-9]{4,5}$"; // 30LA-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LA";

                // 16. LB
                format = "^[0-9]{2}LB-[0-9]{4,5}$"; // 30LB-12345
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LB";

                // 17. DA
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe của các Ban quản lý dự án do nước ngoài đầu tư có ký hiệu "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car DA";

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ô tô phạm vi hoạt động hạn chế có ký hiệu "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car HC";

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cơ giới sản xuất, lắp ráp trong nước, được Thủ tướng Chính phủ cho phép triển khai thí điểm có ký hiệu "TĐ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car TD";

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 Máy kéo có ký hiệu "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car MK";

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyên dùng của lực lượng Công an nhân dân sử dụng vào mục đích an ninh: Biển số nền màu xanh, chữ và số màu trắng có ký hiệu "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car CD";
            }
            return "";
        }
        #endregion
    }
}
