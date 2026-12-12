using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;

namespace STM_AnNinh.Forms.Main
{
    /// <summary>
    /// Đường đi của sự kiện nhận dạng lên giao diện (giống MainForm của STM_AnNinh bản Postgres):
    ///  luồng camera/AI  →  QueueRealtimeUi (hàng đợi giới hạn 64, đầy thì bỏ tác vụ CŨ NHẤT, không chặn camera)
    ///                   →  1 luồng tiêu thụ: đọc/thu nhỏ ảnh, gom nhóm, ghi DB...
    ///                   →  ChayTrenGiaoDien: chỉ phần gán control (đo thời gian, cảnh báo nếu ≥ 50 ms)
    ///  Popup cảnh báo: BeginInvoke vào hàng đợi popup (≤ 20), hiện lần lượt, không ShowDialog trong Invoke đồng bộ.
    /// Trước đây mỗi sự kiện là một Task.Run + this.Invoke đồng bộ (có cả truy vấn DB và ShowDialog bên trong):
    /// nhiều camera cùng báo thì hàng trăm Task tranh nhau luồng giao diện và popup chặn cả hàng.
    /// </summary>
    public partial class MainForm
    {
        const int GioiHanHangDoiGiaoDien = 64;
        const int GioiHanHangDoiPopup = 20;
        const int NguongCanhBaoInvokeMs = 50;

        private readonly BlockingCollection<Action> realtimeUiQueue =
            new BlockingCollection<Action>(new ConcurrentQueue<Action>(), GioiHanHangDoiGiaoDien);
        private readonly CancellationTokenSource realtimeUiCancellation = new CancellationTokenSource();
        private int realtimeUiStarted;
        private long realtimeUiDropped;
        private volatile string tacVuGiaoDienGanNhat = "";

        #region hàng đợi hiển thị
        private void StartRealtimeUiQueue()
        {
            if (Interlocked.Exchange(ref realtimeUiStarted, 1) != 0)
                return;

            Task.Factory.StartNew(() =>
            {
                try
                {
                    foreach (Action action in realtimeUiQueue.GetConsumingEnumerable(realtimeUiCancellation.Token))
                    {
                        if (StaticPool.prepareToRestartOrShutdown || IsDisposed)
                            continue;
                        try
                        {
                            action();
                        }
                        catch (ObjectDisposedException) { }
                        catch (InvalidOperationException) when (IsDisposed || Disposing) { }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error("Hiển thị sự kiện (" + tacVuGiaoDienGanNhat + ") lỗi: " + ex);
                        }
                    }
                }
                catch (OperationCanceledException) { }
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        /// <summary>
        /// Đưa một tác vụ hiển thị vào hàng đợi (gọi từ luồng camera/AI, trả về ngay).
        /// Đầy thì bỏ tác vụ cũ nhất: sự kiện đã ghi DB từ trước, chỉ mất phần vẽ lên màn hình.
        /// </summary>
        private void QueueRealtimeUi(string ten, Action action)
        {
            if (StaticPool.prepareToRestartOrShutdown || realtimeUiQueue.IsAddingCompleted)
                return;
            StartRealtimeUiQueue();

            Action viec = () => { tacVuGiaoDienGanNhat = ten; action(); };
            if (realtimeUiQueue.TryAdd(viec))
                return;

            Action boDi;
            realtimeUiQueue.TryTake(out boDi);
            realtimeUiQueue.TryAdd(viec);
            long n = Interlocked.Increment(ref realtimeUiDropped);
            if (n == 1 || n % 100 == 0)
                Configuration.logger.Warning("Hàng đợi hiển thị đầy (" + GioiHanHangDoiGiaoDien + "): đã bỏ " + n + " tác vụ hiển thị cũ nhất");
        }

        private void StopRealtimeUiQueue()
        {
            try
            {
                realtimeUiQueue.CompleteAdding();
                realtimeUiCancellation.Cancel();
            }
            catch { }
        }
        #endregion

        #region chạy trên luồng giao diện
        /// <summary>Invoke đồng bộ có đo thời gian: chỉ để gán control. Đọc file, gọi HTTP, truy vấn DB phải làm TRƯỚC khi gọi.</summary>
        private bool ChayTrenGiaoDien(string ten, MethodInvoker viec)
        {
            if (IsDisposed || !IsHandleCreated || StaticPool.prepareToRestartOrShutdown)
                return false;

            if (!InvokeRequired)
            {
                viec();
                return true;
            }

            long batDau = Stopwatch.GetTimestamp();
            long choDen = 0;
            try
            {
                Invoke((MethodInvoker)delegate
                {
                    choDen = Stopwatch.GetTimestamp();
                    viec();
                });
            }
            catch (ObjectDisposedException) { return false; }
            catch (InvalidOperationException) when (IsDisposed || Disposing) { return false; }

            long ketThuc = Stopwatch.GetTimestamp();
            double chayMs = (ketThuc - choDen) * 1000.0 / Stopwatch.Frequency;
            if (chayMs >= NguongCanhBaoInvokeMs)
            {
                double choMs = (choDen - batDau) * 1000.0 / Stopwatch.Frequency;
                Configuration.logger.Warning("Giao diện: " + ten + " chạy " + chayMs.ToString("0") + " ms trên luồng giao diện (chờ " + choMs.ToString("0") + " ms)");
            }
            return true;
        }
        #endregion

        #region popup cảnh báo
        // Chỉ truy cập trên luồng giao diện
        private readonly Queue<Func<Form>> hangDoiPopup = new Queue<Func<Form>>();
        private bool dangHienPopup;

        /// <summary>Hiện popup cảnh báo không chặn luồng gọi. Popup hiện lần lượt; quá 20 cái chờ thì bỏ cái cũ nhất.</summary>
        private void HienPopupCanhBao(Func<Form> taoForm)
        {
            if (IsDisposed || !IsHandleCreated || StaticPool.prepareToRestartOrShutdown)
                return;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    hangDoiPopup.Enqueue(taoForm);
                    while (hangDoiPopup.Count > GioiHanHangDoiPopup)
                        hangDoiPopup.Dequeue();
                    if (!dangHienPopup)
                        HienPopupTiepTheo();
                });
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void HienPopupTiepTheo()
        {
            dangHienPopup = true;
            try
            {
                while (hangDoiPopup.Count > 0 && !IsDisposed && !StaticPool.prepareToRestartOrShutdown)
                {
                    Func<Form> taoForm = hangDoiPopup.Dequeue();
                    try
                    {
                        using (Form frm = taoForm())
                        {
                            if (frm != null)
                                frm.ShowDialog(this);   // vòng lặp modal vẫn xử lý BeginInvoke khác: danh sách sự kiện vẫn cập nhật
                        }
                    }
                    catch (Exception ex)
                    {
                        Configuration.logger.Error("Popup cảnh báo lỗi: " + ex);
                    }
                }
            }
            finally
            {
                dangHienPopup = false;
            }
        }
        #endregion

        #region đo độ trễ giao diện
        private System.Threading.Timer timerDoTreGiaoDien;
        private long nhipGuiLuc;          // Stopwatch timestamp lúc gửi nhịp; 0 = không có nhịp đang chờ
        private DateTime lanGhiTreCuoi = DateTime.MinValue;

        /// <summary>Mỗi 100 ms gửi một nhịp BeginInvoke; nhịp tới muộn hơn 150 ms thì ghi log (tác vụ hiển thị gần nhất, GC, RAM).</summary>
        private void BatDoDungGiaoDien()
        {
            if (timerDoTreGiaoDien != null)
                return;
            timerDoTreGiaoDien = new System.Threading.Timer(_ =>
            {
                if (IsDisposed || !IsHandleCreated || Interlocked.Read(ref nhipGuiLuc) != 0)
                    return;
                long gui = Stopwatch.GetTimestamp();
                Interlocked.Exchange(ref nhipGuiLuc, gui);
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        double treMs = (Stopwatch.GetTimestamp() - gui) * 1000.0 / Stopwatch.Frequency;
                        Interlocked.Exchange(ref nhipGuiLuc, 0);
                        if (treMs > 150 && (DateTime.UtcNow - lanGhiTreCuoi).TotalSeconds >= 5)
                        {
                            lanGhiTreCuoi = DateTime.UtcNow;
                            Configuration.logger.Warning("Giao diện bị đứng " + treMs.ToString("0") + " ms; tác vụ hiển thị gần nhất: " + tacVuGiaoDienGanNhat +
                                "; hàng đợi: " + realtimeUiQueue.Count + "; GC0/1/2: " + GC.CollectionCount(0) + "/" + GC.CollectionCount(1) + "/" + GC.CollectionCount(2) +
                                "; RAM quản lý: " + (GC.GetTotalMemory(false) / (1024 * 1024)) + " MB");
                        }
                    });
                }
                catch
                {
                    Interlocked.Exchange(ref nhipGuiLuc, 0);
                }
            }, null, 1000, 100);
        }

        private void TatDoDungGiaoDien()
        {
            var t = timerDoTreGiaoDien;
            timerDoTreGiaoDien = null;
            if (t != null) t.Dispose();
        }
        #endregion
    }
}
