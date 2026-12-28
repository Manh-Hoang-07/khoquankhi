using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Cameras
{
    public partial class ucCamera
    {
        // Mỗi camera giữ tối đa một lượt đang chạy cho từng loại AI.
        private readonly ConcurrentDictionary<string, byte> aiWorkInFlight = new ConcurrentDictionary<string, byte>();
        private long aiWorkSkipped;

        private async Task RunAiIfIdleAsync(string kind, Func<Task> work)
        {
            if (prepareToStop || !aiWorkInFlight.TryAdd(kind, 0))
            {
                Interlocked.Increment(ref aiWorkSkipped);
                return;
            }

            try
            {
                await Task.Run(async () =>
                {
                    if (!prepareToStop)
                        await work().ConfigureAwait(false);
                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.AI, "Lỗi lượt AI", ex, new { cameraId = currentCamera.ID, kind });
            }
            finally
            {
                aiWorkInFlight.TryRemove(kind, out _);
            }
        }
    }
}
