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
using Pg;
using Serilog;
using SilverSea.Registration;
using SilverSea.Untilities;
using SilverSea.Video.Tools;

namespace STM_AnNinh.Core.Plates
{
    public static class PlateFormat
    {
        #region check format of license plate number bang Regex
        public static string GetVehicleType(string plateNumber)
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
                format = "^[0-9]{2}LD-[0-9]{4,5}$"; // 30LD-1234, 30LD-12345 Xe cá»§a cÃ¡c doanh nghiá»‡p cÃ³ vá»‘n nÆ°á»›c ngoÃ i, xe thuÃª cá»§a nÆ°á»›c ngoÃ i, xe cá»§a CÃ´ng ty nÆ°á»›c ngoÃ i trÃºng tháº§u cÃ³ kÃ½ hiá»‡u "LD";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car LD";

                // 4. car QÄ
                format = "^[A-Z]{2}-[0-9]{2}-[0-9]{2}$"; // KP-34-56
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car QÄ";

                // 5. motor MÄ
                format = "^[0-9]{2}-MD[1-9]{1}-[0-9]{4,5}$"; // 30-MD1-12345 Xe mÃ¡y Ä‘iá»‡n cÃ³ kÃ½ hiá»‡u "MÄ";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "motor MÄ";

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
                format = "^[0-9]{2}KT-[0-9]{4,5}$"; // 30KT-12345 Xe QuÃ¢n Ä‘á»™i lÃ m kinh táº¿ cÃ³ kÃ½ hiá»‡u "KT";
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
                format = "^[0-9]{2}DA-[0-9]{4,5}$"; // 30DA-12345 Xe cá»§a cÃ¡c Ban quáº£n lÃ½ dá»± Ã¡n do nÆ°á»›c ngoÃ i Ä‘áº§u tÆ° cÃ³ kÃ½ hiá»‡u "DA";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car DA";

                // 18. HC
                format = "^[0-9]{2}HC-[0-9]{4,5}$"; // 30HC-12345 - Ã” tÃ´ pháº¡m vi hoáº¡t Ä‘á»™ng háº¡n cháº¿ cÃ³ kÃ½ hiá»‡u "HC".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car HC";

                // 19. TD
                format = "^[0-9]{2}TD-[0-9]{4,5}$"; // 30TD-12345 - Xe cÆ¡ giá»›i sáº£n xuáº¥t, láº¯p rÃ¡p trong nÆ°á»›c, Ä‘Æ°á»£c Thá»§ tÆ°á»›ng ChÃ­nh phá»§ cho phÃ©p triá»ƒn khai thÃ­ Ä‘iá»ƒm cÃ³ kÃ½ hiá»‡u "TÄ"
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car TD";

                // 20. MK
                format = "^[0-9]{2}MK-[0-9]{4,5}$"; // 30MK-12345 MÃ¡y kÃ©o cÃ³ kÃ½ hiá»‡u "MK";
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car MK";

                // 21. CD
                format = "^[0-9]{2}CD-[0-9]{4,5}$"; // 30CD-12345 - Xe chuyÃªn dÃ¹ng cá»§a lá»±c lÆ°á»£ng CÃ´ng an nhÃ¢n dÃ¢n sá»­ dá»¥ng vÃ o má»¥c Ä‘Ã­ch an ninh: Biá»ƒn sá»‘ ná»n mÃ u xanh, chá»¯ vÃ  sá»‘ mÃ u tráº¯ng cÃ³ kÃ½ hiá»‡u "CD".
                regex = new Regex(format);
                if (regex.IsMatch(plateNumber))
                    return "car CD";
            }
            return "";
        }
        #endregion
    }
}
