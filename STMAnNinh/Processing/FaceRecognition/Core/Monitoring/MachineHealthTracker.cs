using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Pg;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Startup;
using STM_AnNinh.Data.Repository;

namespace STM_AnNinh.Core.Monitoring
{
    /// <summary>
    /// Sức khoẻ máy xử lý: bộ đếm trong RAM (không ghi theo khung hình) + nhịp tim 30 giây lên CSDL.
    /// - Heartbeat: update last_heartbeat (đã có) + upsert tbl_machine_health (1 câu/phút).
    /// - Trạng thái camera: ghi lô tbl_camera_status mỗi statusIntervalSec giây (mặc định 60, cho phép 30..300).
    /// Lỗi CSDL/mạng chỉ ghi log warning, không lây sang luồng nhận diện.
    /// </summary>
    public static class MachineHealthTracker
    {
        /// <summary>Chu kỳ nhịp tim (giây): bất biến, quyết định offline sau 90 giây không tim.</summary>
        public const int HeartbeatSeconds = 30;
        /// <summary>Chu kỳ ghi trạng thái camera mặc định (giây).</summary>
        public const int StatusIntervalDefault = 60;
        public const int StatusIntervalMin = 30;
        public const int StatusIntervalMax = 300;

        static Timer heartbeatTimer;
        static Db healthDb;
        static int machineId = -1;

        // ---- bộ đếm RAM: cameraId -> (lastFrameAt, connected, lastError) ----
        sealed class CamState
        {
            public long lastFrameTicks;          // DateTime.UtcNow.Ticks của frame mới nhất; 0 = chưa có
            public int connected;                // 1 = stream đang kết nối (Volatile)
            public string lastError;
        }
        static readonly ConcurrentDictionary<int, CamState> cameras = new ConcurrentDictionary<int, CamState>();
        static long eventsTotal;                 // Interlocked: số sự kiện đã xử lý
        static readonly object eventsWindowLock = new object();
        static long eventsWindowStartTicks;      // mốc 5 phút hiện tại
        static long eventsInWindow;

        static long diskFreeMbCache;
        static DateTime diskFreeChecked = DateTime.MinValue;

        /// <summary>Khởi động theo dõi: gọi sau khi đã có MachineId và CSDL chạy được.</summary>
        public static void Start(int idMachine)
        {
            if (idMachine <= 0) return;
            if (heartbeatTimer != null && machineId == idMachine) return;
            Stop();
            machineId = idMachine;
            if (DatabaseBootstrap.Current == null) return;

            try
            {
                PgOptions o = DatabaseBootstrap.Current.ToPgOptions(DatabaseBootstrap.AppName("health"));
                o.MaxPoolSize = 1;
                healthDb = new Db(o);
                healthDb.Error += (sql, ex) => AppLog.Add(LogType.Warning, LogModule.Db, "Heartbeat/sức khoẻ máy lỗi", ex,
                    new { sql = sql.Length > 200 ? sql.Substring(0, 200) : sql });

                int interval = StatusIntervalDefault;
                heartbeatTimer = new Timer(_ => Tick(), null, TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(HeartbeatSeconds));
                AppLog.Add(LogType.Info, LogModule.Db, "Đã bật theo dõi sức khoẻ máy", data: new { machineId = idMachine, statusIntervalSec = interval });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Db, "Không bật được theo dõi sức khoẻ máy", ex);
            }
        }

        public static void Stop()
        {
            try { if (heartbeatTimer != null) heartbeatTimer.Dispose(); } catch { }
            heartbeatTimer = null;
            healthDb = null;
            machineId = -1;
        }

        // ---- API cho camera/luồng nhận diện gọi (rẻ, không lock DB) ----

        /// <summary>Camera vừa nhận được khung hình mới.</summary>
        public static void FrameReceived(int cameraId)
        {
            if (cameraId <= 0) return;
            CamState st = cameras.GetOrAdd(cameraId, _ => new CamState());
            st.lastFrameTicks = DateTime.UtcNow.Ticks;
            st.connected = 1;
            if (st.lastError != null) st.lastError = null;
        }

        /// <summary>Camera báo lỗi stream (CameraError).</summary>
        public static void CameraError(int cameraId, string error)
        {
            if (cameraId <= 0) return;
            CamState st = cameras.GetOrAdd(cameraId, _ => new CamState());
            st.connected = 0;
            st.lastError = (error ?? "").Length > 480 ? (error ?? "").Substring(0, 480) : error;
        }

        /// <summary>Một sự kiện vừa được xử lý xong (nhận diện/ANPR...).</summary>
        public static void EventProcessed()
        {
            Interlocked.Increment(ref eventsTotal);
            lock (eventsWindowLock)
            {
                long now = DateTime.UtcNow.Ticks;
                if (eventsWindowStartTicks == 0 || now - eventsWindowStartTicks >= TimeSpan.TicksPerMinute * 5)
                {
                    eventsWindowStartTicks = now;
                    eventsInWindow = 0;
                }
                eventsInWindow++;
            }
        }

        /// <summary>Camera vừa tắt/bị gỡ: xóa khỏi bảng theo dõi lô kế tiếp.</summary>
        public static void ForgetCamera(int cameraId)
        {
            CamState st;
            cameras.TryRemove(cameraId, out st);
        }

        // ---- nhịp tim ----
        static void Tick()
        {
            if (healthDb == null || machineId <= 0) return;
            try
            {
                long events5;
                lock (eventsWindowLock) { events5 = eventsInWindow; if (eventsInWindow > 0) eventsInWindow = 0; }

                var list = cameras.ToArray();
                int connected = list.Count(x => Volatile.Read(ref x.Value.connected) == 1);
                long nowTicks = DateTime.UtcNow.Ticks;
                long activeCut = nowTicks - TimeSpan.TicksPerMinute * 5;
                int active = list.Count(x => x.Value.lastFrameTicks >= activeCut);
                DateTime? lastFrame = null;
                foreach (var kv in list)
                    if (kv.Value.lastFrameTicks > 0)
                    {
                        DateTime d = new DateTime(kv.Value.lastFrameTicks, DateTimeKind.Utc);
                        if (lastFrame == null || d > lastFrame) lastFrame = d;
                    }

                int total = ConnectedCameraCount();
                string err = lastErrorText();

                healthDb.Execute(
                    "insert into tbl_machine_health (machine_id, cam_total, cam_connected, cam_active, last_frame_at, events_5min, disk_free_mb, mem_used_mb, last_error, updated_at)" +
                    " values (@machineId, @total, @connected, @active, @lastFrame, @events5, @diskFreeMb, @memUsedMb, @lastError, now())" +
                    " on conflict (machine_id) do update set cam_total = excluded.cam_total, cam_connected = excluded.cam_connected, cam_active = excluded.cam_active," +
                    " last_frame_at = excluded.last_frame_at, events_5min = excluded.events_5min, disk_free_mb = excluded.disk_free_mb, mem_used_mb = excluded.mem_used_mb," +
                    " last_error = excluded.last_error, updated_at = now()",
                    new
                    {
                        machineId,
                        total,
                        connected,
                        active,
                        lastFrame = (object)lastFrame ?? DBNull.Value,
                        events5,
                        diskFreeMb = DiskFreeMb(),
                        memUsedMb = Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024),
                        lastError = (object)err ?? DBNull.Value,
                    });

                WriteCameraStatus(list);
            }
            catch (Exception ex)
            {
                // mạng/CSDL chập chờn: chỉ log, không làm gì thêm (heartbeat sẽ thử lại ở nhịp sau)
                AppLog.Add(LogType.Warning, LogModule.Db, "Không ghi được sức khoẻ máy lên CSDL", ex);
            }
        }

        static int ConnectedCameraCount()
        {
            try
            {
                return healthDb.Scalar<int>("select count(*) from tbl_cameras where machine_id = @id and enable", new { id = machineId });
            }
            catch { return cameras.Count; }
        }

        static string lastErrorText()
        {
            try
            {
                var first = cameras.Values.FirstOrDefault(x => !string.IsNullOrEmpty(x.lastError));
                return first == null ? null : first.lastError;
            }
            catch { return null; }
        }

        static long DiskFreeMb()
        {
            // kiểm tra mỗi 60 giây một lần; DriveInfo rẻ nhưng không cần gọi mỗi nhịp tim
            if (DateTime.UtcNow - diskFreeChecked < TimeSpan.FromSeconds(55)) return diskFreeMbCache;
            try
            {
                string dir = STM_AnNinh.Core.Storage.StorageFolders.All().FirstOrDefault(f => !STM_AnNinh.Core.Storage.StorageFolders.LaDuongDanMang(f));
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    diskFreeMbCache = new DriveInfo(Path.GetPathRoot(dir)).AvailableFreeSpace / (1024 * 1024);
            }
            catch { }
            diskFreeChecked = DateTime.UtcNow;
            return diskFreeMbCache;
        }

        // ---- ghi trạng thái camera theo lô: 1 câu SQL cho tất cả camera ----
        static void WriteCameraStatus(KeyValuePair<int, CamState>[] list)
        {
            try
            {
                if (list.Length == 0)
                {
                    healthDb.Execute("delete from tbl_camera_status where machine_id = @id", new { id = machineId });
                    return;
                }
                // dùng table-valued qua unnest: truyền mảng giá trị, 1 round-trip.
                // Mảng có kiểu thật (int[], DateTime?[], string[]) được Npgsql tự suy ra kiểu;
                // tuyệt đối không dùng Object[] vì Npgsql không suy được kiểu.
                int[] ids = list.Select(x => x.Key).ToArray();
                DateTime?[] frames = list.Select(x => x.Value.lastFrameTicks > 0 ? (DateTime?)new DateTime(x.Value.lastFrameTicks, DateTimeKind.Utc) : null).ToArray();
                string[] errs = list.Select(x => x.Value.lastError).ToArray();
                healthDb.Execute(
                    "insert into tbl_camera_status (camera_id, machine_id, last_frame_at, last_error, enable, updated_at)" +
                    " select v.camera_id, @id, v.last_frame_at, v.last_error, true, now() from unnest(@ids, @frames, @errs) as v(camera_id, last_frame_at, last_error)" +
                    " on conflict (camera_id) do update set last_frame_at = excluded.last_frame_at, last_error = excluded.last_error, enable = true, updated_at = now()",
                    new { id = machineId, ids, frames, errs });
                // xóa camera đã tắt/gỡ khỏi bảng
                healthDb.Execute(
                    "delete from tbl_camera_status where machine_id = @id and camera_id <> all(@ids::integer[])",
                    new { id = machineId, ids });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Warning, LogModule.Db, "Không ghi được trạng thái camera lên CSDL", ex);
            }
        }
    }
}