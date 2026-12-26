using System;
using System.Collections.Concurrent;
using System.Threading;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Integration.Api
{
    /// <summary>
    /// Gửi sự kiện sang máy chủ bên ngoài bằng vài luồng riêng, có hàng đợi giới hạn.
    /// Trước đây mỗi sự kiện chạy một Task.Run: khi máy chủ không liên lạc được, mỗi lần gọi giữ một luồng của
    /// thread pool tới khi hết giờ chờ, hàng trăm luồng bị kẹt và việc nhận dạng (cũng chạy trên thread pool) phải xếp hàng.
    /// </summary>
    internal sealed class HangGuiNen
    {
        private const int NghiSauLoiMs = 30000;
        private readonly BlockingCollection<Func<bool>> hangDoi;

        public HangGuiNen(string ten, int soLuong, int sucChua)
        {
            hangDoi = new BlockingCollection<Func<bool>>(sucChua);
            for (int i = 1; i <= soLuong; i++)
                new Thread(Chay) { IsBackground = true, Name = ten + " " + i }.Start();
        }

        // Không bao giờ chặn luồng gọi. Hàng đợi đầy thì bỏ sự kiện mới
        public void Them(Func<bool> gui)
        {
            hangDoi.TryAdd(gui);
        }

        // gui trả về false khi không liên lạc được máy chủ: luồng nghỉ một lúc rồi mới thử sự kiện tiếp theo
        private void Chay()
        {
            foreach (Func<bool> gui in hangDoi.GetConsumingEnumerable())
            {
                bool lienLacDuoc;
                try
                {
                    lienLacDuoc = gui();
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.Api, "Lỗi HangGuiNen", ex);
                    lienLacDuoc = false;
                }
                if (!lienLacDuoc)
                    Thread.Sleep(NghiSauLoiMs);
            }
        }
    }
}
