using System;
using System.Collections.Generic;
using System.Data;
using Pg;

namespace STM_KhaiThac_AnNinh
{
    /// <summary>Tên camera đã cấu hình ở phần mềm nhận dạng (tbl_cameras), dùng cho các ô lọc camera ở báo cáo.</summary>
    public class CameraNameRepository
    {
        readonly Db db;
        public CameraNameRepository(Db db) { this.db = db; }

        /// <summary>Tên camera không trùng, theo thứ tự máy/camera; bỏ camera không có tên.</summary>
        public List<string> GetNames()
        {
            return db.Query<string>("select name from tbl_cameras where name is not null and name <> '' group by name order by min(machine_id), min(camera_no)");
        }
    }

    /// <summary>Bản ghi file ghi hình (tbl_recording_files, cũ tblRecordingFile của ViewPro). Dữ liệu do phần mềm ghi hình ghi vào PostgreSQL (hoặc công cụ đồng bộ).</summary>
    public class RecordingFileRepository
    {
        readonly Db db;
        public RecordingFileRepository(Db db) { this.db = db; }

        /// <summary>File ghi hình gần nhất của camera có thời điểm bắt đầu &lt;= thời điểm sự kiện. Cột trả về theo tên cũ: ID, CameraID, CreationTime, LastWriteTime, Location, VideoSize, IsProtected, Description, RecordingServerID.</summary>
        public DataTable GetLatestBefore(int cameraId, DateTime at)
        {
            return db.GetTable(
                "select id as \"ID\", camera_id as \"CameraID\", created_at as \"CreationTime\", last_write_time as \"LastWriteTime\", " +
                "location as \"Location\", video_size as \"VideoSize\", is_protected as \"IsProtected\", description as \"Description\", recording_server_id as \"RecordingServerID\" " +
                "from tbl_recording_files where camera_id = @cam and created_at <= @at order by created_at desc limit 1",
                new { cam = cameraId, at = at });
        }
    }
}
