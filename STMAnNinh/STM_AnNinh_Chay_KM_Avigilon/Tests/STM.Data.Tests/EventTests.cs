using System;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>Bảng sự kiện partition theo tháng + bảng tạm + trigger: kiểm tra đúng cách app ghi (INSERT ... RETURNING id, tham số có kiểu).</summary>
    [Collection("db")]
    public class EventTests
    {
        readonly DbFixture fx;
        public EventTests(DbFixture fx) { this.fx = fx; }

        const string FaceInsert =
            "insert into tbl_face_events (event_time, camera_index, original_image_file, image_file, face_rec_x, face_rec_y, face_rec_width, face_rec_height, " +
            "gender, age, rec_list_json, is_match_success, employee_id, employee_name, match_score, display_match_score, detect_confidence, camera_name, longitude, latitude) " +
            "values (@t, @cam, @f1, @f2, @x, @y, @w, @h, @g, @age, @rec, @ok, @eid, @en, @sc, @ds, @dc, @cn, @lon, @lat)";

        object FaceParams(DateTime t, string name)
        {
            return new
            {
                t, cam = 1, f1 = @"D:\a'b.jpg", f2 = "c.jpg", x = 1, y = 2, w = 3, h = 4, g = "Nam", age = 30, rec = "[{\"x\":1}]",
                ok = true, eid = 5L, en = name, sc = 77.6, ds = 0.776, dc = 0.99, cn = "Cam ' 1", lon = "105.8", lat = "21.03"
            };
        }

        [SkippableFact]
        public void FaceEvent_Insert_Returns_Id_Now_And_Next_Month()
        {
            fx.RequireDb();
            long id1 = fx.Strict.Scalar<long>(FaceInsert + " returning id", FaceParams(DateTime.Now, "O'Brien"));
            long id2 = fx.Strict.Scalar<long>(FaceInsert + " returning id", FaceParams(DateTime.Now.AddMonths(3), "Nguyễn"));
            Assert.True(id1 > 0);
            Assert.True(id2 > id1);

            var dt = fx.Strict.GetTable("select employee_name, match_score, camera_name, is_match_success from tbl_face_events where id = @id", new { id = id1 });
            Assert.Equal("O'Brien", dt.Rows[0]["employee_name"]);
            Assert.Equal(78, Convert.ToInt32(dt.Rows[0]["match_score"])); // double 77.6 -> integer (làm tròn như SQL Server)
            Assert.Equal("Cam ' 1", dt.Rows[0]["camera_name"]);
            Assert.True((bool)dt.Rows[0]["is_match_success"]);
        }

        [SkippableFact]
        public void FaceEvent_Far_Future_Goes_To_Default_Partition_Not_Lost()
        {
            fx.RequireDb();
            long id = fx.Strict.Scalar<long>(FaceInsert + " returning id", FaceParams(DateTime.Now.AddYears(5), "Xa"));
            Assert.True(id > 0);
            object part = fx.Strict.Scalar<object>("select tableoid::regclass::text from tbl_face_events where id = @id", new { id });
            Assert.Contains("default", part.ToString());
        }

        [SkippableFact]
        public void CreatePartitions_Is_Idempotent()
        {
            fx.RequireDb();
            fx.Strict.Scalar<object>("select fn_create_all_event_partitions(12)");
            fx.Strict.Scalar<object>("select fn_create_all_event_partitions(12)"); // gọi lại không lỗi (app gọi mỗi lần khởi động)
        }

        [SkippableFact]
        public void Crowd_Event_Then_Temp_Table_Like_App()
        {
            fx.RequireDb();
            var p = new
            {
                t = DateTime.Now, cam = 2, f1 = "a.jpg", f2 = "b.jpg", rt = 120, del = false, th = "t", why = "", coord = "[1,2]", content = "nd",
                pc = 3, dc = 4, conf = 0.5, ai = "{\"a\":\"'\"}", area = "v", rec = "[]", people = "3/10", cn = "Cam", ip = "127.0.0.1", lon = "1", lat = "2"
            };
            string cols = "event_time, camera_index, original_image_file, image_file, recognize_time, is_confirmed_delete, thumbnail_time, temp_delete_reason, alert_coordinates, " +
                          "alert_content, point_code, direction_code, detect_confidence, ai_response_json, monitoring_limit_area, rec_list_json, person_count, camera_name, processing_ip, longitude, latitude";
            string vals = "@t, @cam, @f1, @f2, @rt, @del, @th, @why, @coord, @content, @pc, @dc, @conf, @ai, @area, @rec, @people, @cn, @ip, @lon, @lat";
            long id = fx.Strict.Scalar<long>("insert into tbl_crowd_events (" + cols + ") values (" + vals + ")" + " returning id", p);
            Assert.True(id > 0);

            // bảng tạm: id = id sự kiện chính (không tự tăng), cùng bộ cột
            string tmp = "insert into tbl_temp_crowd_events (id, " + cols + ") values (@id, " + vals + ")";
            fx.Strict.Execute(tmp, new
            {
                id, p.t, p.cam, p.f1, p.f2, p.rt, p.del, p.th, p.why, p.coord, p.content, p.pc, p.dc, p.conf, p.ai, p.area, p.rec, p.people, p.cn, p.ip, p.lon, p.lat
            });

            // dọn bảng tạm như taoBangLuuDuLieu
            fx.Strict.Execute("delete from tbl_temp_crowd_events where event_time < @t", new { t = DateTime.Now.AddDays(1) });
            Assert.Equal(0, fx.Strict.Scalar<int>("select count(*) from tbl_temp_crowd_events"));
        }

        [SkippableFact]
        public void Review_Update_Uses_Id_Only_Even_On_Partitioned_Table()
        {
            fx.RequireDb();
            long id = fx.Strict.Scalar<long>(FaceInsert + " returning id", FaceParams(DateTime.Now, "A"));
            Assert.Equal(1, fx.Strict.Execute("update tbl_face_events set review_status = 1, reviewer = @r, review_note = @n where id = @id",
                new { r = "Quản trị '", n = "lý do ' xử lý", id }));
            var dt = fx.Strict.GetTable("select reviewer, review_note, review_status from tbl_face_events where id = @id", new { id });
            Assert.Equal("Quản trị '", dt.Rows[0]["reviewer"]);
            Assert.Equal(1, Convert.ToInt32(dt.Rows[0]["review_status"]));
        }

        [SkippableFact]
        public void Recordings_Trigger_Keeps_Last_1000()
        {
            fx.RequireDb();
            // trigger giữ 1000 dòng cuối: chèn 1005 dòng thì dòng cũ nhất bị xóa
            var cols = fx.Strict.GetTable("select column_name from information_schema.columns where table_name = 'tbl_recordings' and is_nullable = 'NO' and column_default is null and column_name <> 'id'");
            Skip.If(cols.Rows.Count > 0, "tbl_recordings có cột bắt buộc, bỏ qua");
            fx.Strict.Execute("insert into tbl_recordings default values");
            long first = Convert.ToInt64(fx.Strict.Scalar<object>("select min(id) from tbl_recordings"));
            fx.Strict.Execute("insert into tbl_recordings select from generate_series(1, 1005)");
            long min = Convert.ToInt64(fx.Strict.Scalar<object>("select min(id) from tbl_recordings"));
            Assert.True(min > first);
            Assert.True(Convert.ToInt32(fx.Strict.Scalar<object>("select count(*) from tbl_recordings")) <= 1001);
        }
    }
}
