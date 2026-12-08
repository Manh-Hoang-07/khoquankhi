using System;
using System.Collections.Generic;
using Pg;

namespace STM_AnNinh.Data.Repository
{
    /// <summary>Một máy xử lý (tbl_processing_machines).</summary>
    public class MachineRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string HostName { get; set; }
        public string Ip { get; set; }
        public string AppVersion { get; set; }
        public int? MaxCameras { get; set; }
        public string Note { get; set; }
        public bool IsActive { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? LastHeartbeat { get; set; }
        /// <summary>Số camera đang gán (chỉ có khi đọc bằng <see cref="MachineRepository.GetAll"/>).</summary>
        public int CameraCount { get; set; }
        /// <summary>Máy còn gửi nhịp tim trong 90 giây gần nhất (tính ở máy chủ CSDL).</summary>
        public bool IsOnline { get; set; }

        public string DisplayText
        {
            get { return Id + " - " + (string.IsNullOrWhiteSpace(Name) ? "(chưa đặt tên)" : Name); }
        }
    }

    /// <summary>Danh mục máy xử lý; camera gán cố định cho máy qua tbl_cameras.machine_id (không tự chuyển khi máy chết).</summary>
    public class MachineRepository
    {
        /// <summary>Quá thời gian này không có nhịp tim thì coi là offline.</summary>
        public const int OnlineSeconds = 90;

        readonly Db db;

        public MachineRepository(Db db)
        {
            this.db = db;
        }

        const string SelectSql =
            "select m.id, m.name, m.host_name, m.ip, m.app_version, m.max_cameras, m.note, m.is_active, m.started_at, m.last_heartbeat," +
            " (select count(*) from tbl_cameras c where c.machine_id = m.id)::int as camera_count," +
            " coalesce(m.last_heartbeat > now() - make_interval(secs => @online), false) as is_online" +
            " from tbl_processing_machines m";

        public List<MachineRecord> GetAll()
        {
            return db.Query<MachineRecord>(SelectSql + " order by m.id", new { online = OnlineSeconds });
        }

        public MachineRecord Get(int id)
        {
            return db.QueryFirstOrDefault<MachineRecord>(SelectSql + " where m.id = @id", new { id, online = OnlineSeconds });
        }

        /// <summary>Số máy nhỏ nhất chưa dùng (bắt đầu từ 1).</summary>
        public int NextId()
        {
            return db.Scalar<int>("select coalesce(max(id), 0) + 1 from tbl_processing_machines");
        }

        public void Insert(MachineRecord m)
        {
            db.Execute("insert into tbl_processing_machines (id, name, note, max_cameras, is_active) values (@Id, @Name, @Note, @MaxCameras, @IsActive)", m);
        }

        public void Update(MachineRecord m)
        {
            db.Execute("update tbl_processing_machines set name = @Name, note = @Note, max_cameras = @MaxCameras, is_active = @IsActive, updated_at = now()" +
                       " where id = @Id", m);
        }

        /// <summary>Xóa máy (chỉ khi không còn camera; tbl_cameras chặn bằng khóa ngoại).</summary>
        public void Delete(int id)
        {
            db.Execute("delete from tbl_processing_machines where id = @id", new { id });
        }

        /// <summary>Gọi lúc khởi động: tạo dòng nếu chưa có, ghi tên máy, IP, phiên bản, thời điểm chạy.</summary>
        public void RegisterSelf(int id, string hostName, string ip, string appVersion)
        {
            db.Execute(
                "insert into tbl_processing_machines (id, name, host_name, ip, app_version, started_at, last_heartbeat)" +
                " values (@id, @name, @hostName, @ip, @appVersion, now(), now())" +
                " on conflict (id) do update set host_name = excluded.host_name, ip = excluded.ip, app_version = excluded.app_version," +
                " started_at = now(), last_heartbeat = now(), updated_at = now()",
                new { id, name = hostName, hostName, ip, appVersion });
        }

        public void Heartbeat(int id)
        {
            db.Execute("update tbl_processing_machines set last_heartbeat = now() where id = @id", new { id });
        }

        /// <summary>
        /// Chuyển camera sang máy khác: đặt cuối danh sách của máy đích. id camera (= camera_index trong sự kiện) giữ nguyên.
        /// Máy nguồn và máy đích tự nạp lại nhờ tbl_options.camera_updated_at.
        /// </summary>
        public void MoveCamera(int cameraId, int toMachineId)
        {
            db.InTransaction(tx =>
            {
                int next = tx.Scalar<int>("select coalesce(max(camera_no), -1) + 1 from tbl_cameras where machine_id = @m", new { m = toMachineId });
                tx.Execute("update tbl_cameras set machine_id = @m, camera_no = @no, display_slot = null, updated_at = now() where id = @id",
                    new { m = toMachineId, no = next, id = cameraId });
                tx.Execute("update tbl_options set camera_updated_at = now() where id = 0");
            });
        }

        /// <summary>Camera của một máy (id, thứ tự, tên, bật) để hiển thị trong danh mục máy.</summary>
        public List<MachineCameraRow> GetCameras(int machineId)
        {
            return db.Query<MachineCameraRow>(
                "select id, camera_no, name, enable, video_source, display_slot from tbl_cameras where machine_id = @m order by camera_no",
                new { m = machineId });
        }
    }

    public class MachineCameraRow
    {
        public int Id { get; set; }
        public int CameraNo { get; set; }
        public string Name { get; set; }
        public bool Enable { get; set; }
        public string VideoSource { get; set; }
        public int? DisplaySlot { get; set; }
    }
}
