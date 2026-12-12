using System.Collections.Concurrent;

namespace STM_KhaiThac_AnNinh.Core.Live
{
    /// <summary>
    /// Hàng đợi an toàn giữa các luồng (luồng MQTT ghi, luồng giao diện đọc), có giới hạn số phần tử:
    /// đầy thì bỏ phần tử cũ nhất để không phình bộ nhớ khi giao diện xử lý không kịp.
    /// Giữ tên hàm Enqueue / Dequeue / Count như System.Collections.Queue để chỗ gọi cũ không phải sửa.
    /// </summary>
    public sealed class BoundedQueue
    {
        readonly ConcurrentQueue<string> items = new ConcurrentQueue<string>();
        readonly int capacity;

        public BoundedQueue(int capacity)
        {
            this.capacity = capacity < 1 ? 1 : capacity;
        }

        public int Count { get { return items.Count; } }

        public void Enqueue(string item)
        {
            items.Enqueue(item);
            string dropped;
            while (items.Count > capacity && items.TryDequeue(out dropped)) { }
        }

        /// <summary>Lấy phần tử đầu; hàng đợi rỗng thì trả null (không ném lỗi như Queue cũ).</summary>
        public string Dequeue()
        {
            string item;
            return items.TryDequeue(out item) ? item : null;
        }

        public bool TryDequeue(out string item)
        {
            return items.TryDequeue(out item);
        }

        /// <summary>Lấy phần tử mới nhất, bỏ hết các phần tử cũ hơn (dùng cho khung hình camera).</summary>
        public string DequeueLatest()
        {
            string item, latest = null;
            while (items.TryDequeue(out item)) latest = item;
            return latest;
        }

        public void Clear()
        {
            string item;
            while (items.TryDequeue(out item)) { }
        }
    }
}
