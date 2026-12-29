using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core.Logging;

namespace STM_KhaiThac_AnNinh.Core.Ui
{
    /// <summary>
    /// Tải ảnh nhỏ cho các panel khuôn mặt / biển số / an ninh (ô ảnh chỉ khoảng 125x112, chế độ StretchImage).
    /// So với PictureBox.LoadAsync: ảnh được thu về đúng kích thước ô ngay ở luồng nền (không phải co ảnh
    /// Full HD mỗi lần vẽ lại), có cache theo URL (cập nhật lại cùng sự kiện không tải lại), và giới hạn số lượt tải song song.
    /// Mỗi PictureBox nhận bản sao riêng nên giải phóng ảnh của panel không ảnh hưởng cache.
    /// </summary>
    public static class ThumbnailLoader
    {
        const int CacheCapacity = 200;
        const int MaxParallelDownloads = 4;

        static readonly object sync = new object();
        static readonly Dictionary<string, LinkedListNode<KeyValuePair<string, Bitmap>>> map =
            new Dictionary<string, LinkedListNode<KeyValuePair<string, Bitmap>>>();
        static readonly LinkedList<KeyValuePair<string, Bitmap>> lru = new LinkedList<KeyValuePair<string, Bitmap>>();
        static readonly SemaphoreSlim gate = new SemaphoreSlim(MaxParallelDownloads);

        // yêu cầu mới nhất của từng PictureBox: ảnh về muộn của yêu cầu cũ thì bỏ
        sealed class Request { public string Key; }
        static readonly ConditionalWeakTable<PictureBox, Request> latest = new ConditionalWeakTable<PictureBox, Request>();

        /// <summary>Gọi trên luồng giao diện. url là đường dẫn http hoặc đường dẫn file.</summary>
        public static void Load(PictureBox pic, string url)
        {
            if (pic == null || string.IsNullOrEmpty(url) || url.Length <= 10) return;

            Size size = pic.ClientSize;
            if (size.Width < 16 || size.Height < 16) size = new Size(160, 160);
            string key = size.Width + "x" + size.Height + "|" + url;
            latest.GetOrCreateValue(pic).Key = key;

            Bitmap hit = Get(key);
            if (hit != null)
            {
                ImageHelper.SetImage(pic, hit);
                return;
            }

            SynchronizationContext ui = SynchronizationContext.Current;
            Task.Run(async () =>
            {
                Bitmap thumb = null;
                await gate.WaitAsync().ConfigureAwait(false);
                try
                {
                    thumb = MakeThumbnail(Download(url), size);
                }
                catch (Exception ex)
                {
                    AppLog.Add(LogType.Error, LogModule.App, "Tải ảnh lỗi", ex, new { url = url });
                    return;
                }
                finally
                {
                    gate.Release();
                }

                Bitmap copy = Put(key, thumb);
                Apply(ui, pic, key, copy);
            });
        }

        static void Apply(SynchronizationContext ui, PictureBox pic, string key, Bitmap bmp)
        {
            SendOrPostCallback set = _ =>
            {
                Request req;
                if (pic.IsDisposed || !latest.TryGetValue(pic, out req) || req.Key != key) { bmp.Dispose(); return; }
                ImageHelper.SetImage(pic, bmp);
            };

            if (ui != null) { ui.Post(set, null); return; }
            if (!pic.IsDisposed && pic.IsHandleCreated)
            {
                try { pic.BeginInvoke((MethodInvoker)(() => set(null))); return; }
                catch (InvalidOperationException) { }
            }
            bmp.Dispose();
        }

        static byte[] Download(string url)
        {
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                using (var http = new HttpClient()) return http.GetByteArrayAsync(url).GetAwaiter().GetResult();
            }
            return File.ReadAllBytes(url);
        }

        static Bitmap MakeThumbnail(byte[] bytes, Size size)
        {
            using (var ms = new MemoryStream(bytes))
            using (Image src = Image.FromStream(ms, false, false))
            {
                var thumb = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(thumb))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighSpeed;
                    g.DrawImage(src, new Rectangle(0, 0, size.Width, size.Height));
                }
                return thumb;
            }
        }

        // trả bản sao (người gọi sở hữu) hoặc null
        static Bitmap Get(string key)
        {
            lock (sync)
            {
                LinkedListNode<KeyValuePair<string, Bitmap>> node;
                if (!map.TryGetValue(key, out node)) return null;
                lru.Remove(node);
                lru.AddFirst(node);
                return Copy(node.Value.Value);
            }
        }

        // cất ảnh vào cache, trả bản sao cho người gọi
        static Bitmap Put(string key, Bitmap bmp)
        {
            lock (sync)
            {
                LinkedListNode<KeyValuePair<string, Bitmap>> node;
                if (map.TryGetValue(key, out node))
                {
                    lru.Remove(node);
                    node.Value.Value.Dispose();
                    map.Remove(key);
                }
                node = lru.AddFirst(new KeyValuePair<string, Bitmap>(key, bmp));
                map[key] = node;
                while (lru.Count > CacheCapacity)
                {
                    LinkedListNode<KeyValuePair<string, Bitmap>> last = lru.Last;
                    lru.RemoveLast();
                    map.Remove(last.Value.Key);
                    last.Value.Value.Dispose();
                }
                return Copy(bmp);
            }
        }

        static Bitmap Copy(Bitmap bmp)
        {
            return bmp.Clone(new Rectangle(0, 0, bmp.Width, bmp.Height), bmp.PixelFormat);
        }
    }
}
