using System;
using System.Linq;

namespace STM_KhaiThac_AnNinh.Core.Live
{
    /// <summary>
    /// Chia sự kiện cảnh báo MQTT (khuôn mặt, biển số, an ninh, khung hình camera) cho các màn cảnh báo trực tiếp.
    /// Mỗi màn đăng ký một <see cref="LiveEventSubscriber"/> có hàng đợi và bộ lọc riêng, nên các màn mở cùng lúc
    /// (báo cáo cập nhật, cửa sổ giám sát) đều nhận đủ sự kiện; trước đây dùng chung một hàng đợi nên màn nào lấy trước
    /// thì màn kia mất, và đổi bộ lọc ở màn này làm đổi luôn màn kia.
    /// </summary>
    public static class LiveEventHub
    {
        public const string TopicFace = "STM_AnNinh/KhuonMat";
        public const string TopicPlate = "STM_AnNinh/BienSo";
        public const string TopicSecurity = "STM_AnNinh/AnNinh";
        public const string TopicCamera = "STM_AnNinh/Cam";

        static readonly object gate = new object();
        static LiveEventSubscriber[] subscribers = new LiveEventSubscriber[0];   // thay cả mảng khi thêm/bớt: luồng MQTT đọc không cần khóa

        /// <summary>Đăng ký nhận sự kiện; nhớ Dispose khi đóng màn.</summary>
        public static LiveEventSubscriber Subscribe(bool active = true)
        {
            var s = new LiveEventSubscriber(active);
            lock (gate) subscribers = subscribers.Concat(new[] { s }).ToArray();
            return s;
        }

        internal static void Unsubscribe(LiveEventSubscriber s)
        {
            lock (gate) subscribers = subscribers.Where(x => x != s).ToArray();
        }

        /// <summary>Gọi từ luồng MQTT: chép bản tin vào hàng đợi của mọi nơi đang nhận loại đó.</summary>
        public static void Publish(string topic, string data)
        {
            foreach (LiveEventSubscriber s in subscribers)
            {
                if (!s.Active) continue;
                if (topic == TopicFace) { if (s.ReceiveFaces) s.Faces.Enqueue(data); }
                else if (topic == TopicPlate) { if (s.ReceivePlates) s.Plates.Enqueue(data); }
                else if (topic == TopicSecurity) { if (s.ReceiveSecurity) s.Security.Enqueue(data); }
                else if (topic == TopicCamera) { if (s.ReceiveCameraFrames) s.CameraFrames.Enqueue(data); }
            }
        }
    }

    /// <summary>Hàng đợi và bộ lọc sự kiện của một màn cảnh báo (xem <see cref="LiveEventHub"/>).</summary>
    public sealed class LiveEventSubscriber : IDisposable
    {
        public readonly BoundedQueue Faces = new BoundedQueue(500);
        public readonly BoundedQueue Plates = new BoundedQueue(500);
        public readonly BoundedQueue Security = new BoundedQueue(500);
        public readonly BoundedQueue CameraFrames = new BoundedQueue(2);   // chỉ cần khung hình mới nhất

        public volatile bool ReceiveFaces = true;
        public volatile bool ReceivePlates = true;
        public volatile bool ReceiveSecurity = true;
        public volatile bool ReceiveCameraFrames = true;

        volatile bool active;

        internal LiveEventSubscriber(bool active)
        {
            this.active = active;
        }

        /// <summary>Đang nhận sự kiện. Tắt thì bỏ luôn các sự kiện đang chờ (không hiện dồn sự kiện cũ khi bật lại).</summary>
        public bool Active
        {
            get { return active; }
            set
            {
                active = value;
                if (!value) ClearQueues();
            }
        }

        void ClearQueues()
        {
            Faces.Clear();
            Plates.Clear();
            Security.Clear();
            CameraFrames.Clear();
        }

        public void Dispose()
        {
            active = false;
            LiveEventHub.Unsubscribe(this);
            ClearQueues();
        }
    }
}
