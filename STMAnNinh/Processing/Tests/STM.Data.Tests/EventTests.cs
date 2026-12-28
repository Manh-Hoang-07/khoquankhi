using System;
using System.Linq;
using System.Collections.Generic;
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
            // tbl_events: cảnh báo AI gộp theo event_type (2 = đám đông); person_count nằm trong extra (jsonb)
            string cols = "event_type, event_time, camera_index, original_image_file, image_file, recognize_time, is_confirmed_delete, thumbnail_time, temp_delete_reason, alert_coordinates, " +
                          "alert_content, point_code, direction_code, detect_confidence, ai_response_json, monitoring_limit_area, rec_list_json, extra, camera_name, processing_ip, longitude, latitude";
            string vals = "2, @t, @cam, @f1, @f2, @rt, @del, @th, @why, @coord, @content, @pc, @dc, @conf, @ai, @area, @rec, cast(@extra as jsonb), @cn, @ip, @lon, @lat";
            var prm = new { p.t, p.cam, p.f1, p.f2, p.rt, p.del, p.th, p.why, p.coord, p.content, p.pc, p.dc, p.conf, p.ai, p.area, p.rec, extra = "{\"person_count\":\"3/10\"}", p.cn, p.ip, p.lon, p.lat };
            long id = fx.Strict.Scalar<long>("insert into tbl_events (" + cols + ") values (" + vals + ")" + " returning id", prm);
            Assert.True(id > 0);

            // bảng tạm: id = id sự kiện chính (không tự tăng), cùng bộ cột
            string tmp = "insert into tbl_temp_events (id, " + cols + ") values (@id, " + vals + ")";
            fx.Strict.Execute(tmp, new
            {
                id, p.t, p.cam, p.f1, p.f2, p.rt, p.del, p.th, p.why, p.coord, p.content, p.pc, p.dc, p.conf, p.ai, p.area, p.rec, extra = "{\"person_count\":\"3/10\"}", p.cn, p.ip, p.lon, p.lat
            });

            // dọn bảng tạm như taoBangLuuDuLieu
            fx.Strict.Execute("delete from tbl_temp_events where event_time < @t", new { t = DateTime.Now.AddDays(1) });
            Assert.Equal(0, fx.Strict.Scalar<int>("select count(*) from tbl_temp_events"));
        }

        /// <summary>
        /// Lấy đúng các từ điển cột mà ucCamera truyền vào InsertEvent/InsertTemp (quét mã nguồn) và ghi thật vào DB:
        /// tên cột sai, cột riêng sai loại, hay SQL lỗi đều bị bắt. Giá trị null đủ để kiểm tên cột (null ghi theo kiểu cột).
        /// </summary>
        [SkippableFact]
        public void AppEventColumns_Insert_For_Every_Call_In_Code()
        {
            fx.RequireDb();
            var repo = new EventRepository(fx.Strict);
            string src = string.Join("\n", System.IO.Directory.GetFiles(System.IO.Path.Combine(DbFixture.SolutionRoot, "FaceRecognition", "Cameras"), "ucCamera*.cs", System.IO.SearchOption.AllDirectories).Select(System.IO.File.ReadAllText));
            var calls = System.Text.RegularExpressions.Regex.Matches(src, @"Events\.(InsertEvent|InsertTemp)\((EventTypes\.\w+|loaiSuKien),\s*(\w+)\)");
            Assert.True(calls.Count >= 8, "Chỉ thấy " + calls.Count + " lời gọi InsertEvent/InsertTemp trong ucCamera");
            // cháy khói và vũ khí dùng chung một đoạn ghi: loại đi vào qua biến loaiSuKien, lấy từ các nơi gọi XuLyPhatHien
            var sharedTypes = System.Text.RegularExpressions.Regex.Matches(src, @"XuLyPhatHien\(EventTypes\.(\w+)")
                .Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
            Assert.NotEmpty(sharedTypes);
            int ok = 0;
            foreach (var call in calls.Cast<System.Text.RegularExpressions.Match>().SelectMany(m =>
                (m.Groups[2].Value == "loaiSuKien" ? sharedTypes : new List<string> { m.Groups[2].Value.Substring("EventTypes.".Length) })
                .Select(typeName => new { Method = m.Groups[1].Value, TypeName = typeName, Dict = m.Groups[3].Value, m.Index })))
            {
                string dictName = call.Dict;
                var decl = System.Text.RegularExpressions.Regex.Matches(src.Substring(0, call.Index),
                    "var " + dictName + @" = new Dictionary<string, object>\s*\{(.*?)\};", System.Text.RegularExpressions.RegexOptions.Singleline);
                if (decl.Count == 0)
                {
                    var copies = System.Text.RegularExpressions.Regex.Matches(src.Substring(0, call.Index),
                        "var " + dictName + @" = new Dictionary<string, object>\((\w+)\);");
                    if (copies.Count > 0)
                    {
                        var copy = copies[copies.Count - 1];
                        string original = copy.Groups[1].Value;
                        decl = System.Text.RegularExpressions.Regex.Matches(src.Substring(0, copy.Index),
                            "var " + original + @" = new Dictionary<string, object>\s*\{(.*?)\};", System.Text.RegularExpressions.RegexOptions.Singleline);
                    }
                }
                Assert.True(decl.Count > 0, "Không thấy khai báo " + dictName);
                string body = decl[decl.Count - 1].Groups[1].Value;
                var cols = new Dictionary<string, object>();
                // mã nguồn có chỗ viết tên cột là "" + "camera_name"
                foreach (System.Text.RegularExpressions.Match k in System.Text.RegularExpressions.Regex.Matches(body, @"\{\s*(?:""""\s*\+\s*)?""([a-z_]+)"""))
                    cols[k.Groups[1].Value] = null;
                cols["event_time"] = DateTime.Now;
                int type = (int)typeof(EventTypes).GetField(call.TypeName).GetValue(null);
                // cột riêng của vũ khí được gán thêm sau khi khai báo từ điển
                if (type == EventTypes.Weapon && call.Method == "InsertEvent") cols["weapon_algorithm"] = null;
                if (call.Method == "InsertEvent")
                {
                    long id = repo.InsertEvent(type, cols);
                    Assert.True(id > 0);
                    Assert.Equal(type, Convert.ToInt32(fx.Strict.Scalar<object>("select event_type from tbl_events where id = @id", new { id })));
                }
                else
                {
                    cols["id"] = 900000000L + ok;
                    repo.InsertTemp(type, cols);
                }
                ok++;
            }
            fx.Strict.Execute("delete from tbl_temp_events where id >= 900000000");
        }

        [SkippableFact]
        public void Extra_Columns_Go_To_Jsonb_Per_Type()
        {
            fx.RequireDb();
            var repo = new EventRepository(fx.Strict);
            long fall = repo.InsertEvent(EventTypes.Fall, new Dictionary<string, object> { { "event_time", DateTime.Now }, { "left_angle", 12.5 }, { "right_angle", 20.0 }, { "limit_angle", 45.0 } });
            var t = fx.Strict.GetTable("select (extra->>'left_angle')::double precision a, (extra->>'limit_angle')::double precision b from tbl_events where id = @id", new { id = fall });
            Assert.Equal(12.5, Convert.ToDouble(t.Rows[0]["a"]));
            Assert.Equal(45.0, Convert.ToDouble(t.Rows[0]["b"]));

            long fight = repo.InsertEvent(EventTypes.Fight, new Dictionary<string, object> { { "event_time", DateTime.Now }, { "ai_person_response_json", "{\"x\":\"'\"}" }, { "rec_crop_image", "c.jpg" } });
            Assert.Equal("c.jpg", fx.Strict.Scalar<string>("select extra->>'rec_crop_image' from tbl_events where id = @id", new { id = fight }));

            // loại không có cột riêng: extra rỗng
            long fire = repo.InsertEvent(EventTypes.FireSmoke, new Dictionary<string, object> { { "event_time", DateTime.Now } });
            Assert.True(fx.Strict.Scalar<bool>("select extra is null from tbl_events where id = @id", new { id = fire }));
            Assert.Throws<ArgumentException>(() => repo.InsertEvent(EventTypes.FireSmoke, new Dictionary<string, object> { { "event_time", DateTime.Now }, { "left_angle", 1 } }));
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
