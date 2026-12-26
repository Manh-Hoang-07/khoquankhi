using System;
using System.Collections.Generic;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>Repository cấu hình, sự kiện và bộ lọc tìm kiếm (các nơi trước đây viết SQL trực tiếp trong form/Configuration).</summary>
    [Collection("db")]
    public class ConfigAndEventRepositoryTests
    {
        readonly DbFixture fx;
        public ConfigAndEventRepositoryTests(DbFixture fx) { this.fx = fx; }

        // ---------- không cần DB ----------

        [Fact]
        public void EventRepository_Rejects_Bad_Table_And_Column_Names()
        {
            var repo = new EventRepository(new Db("Host=localhost;Database=x;Username=x"));
            var cols = new Dictionary<string, object> { { "event_time", DateTime.Now } };
            Assert.Throws<ArgumentException>(() => repo.Insert("tbl_face_events; drop table tbl_users", cols));
            Assert.Throws<ArgumentException>(() => repo.Insert("tbl_users", cols));
            Assert.Throws<ArgumentException>(() => repo.Insert("tbl_face_events", new Dictionary<string, object> { { "a; drop", 1 } }));
            Assert.Throws<ArgumentException>(() => repo.SetReview("users", 1, 1, "r", null));
            Assert.Throws<ArgumentException>(() => repo.SetReview("tbl_crowd_events", 1, 1, "r", null));   // bảng cũ đã gộp vào tbl_events
            Assert.Throws<ArgumentException>(() => repo.InsertEvent(99, cols));                           // loại không có
            Assert.Throws<ArgumentException>(() => repo.InsertEvent(EventTypes.Fall, new Dictionary<string, object> { { "person_count", "3" } }));   // person_count chỉ hợp lệ với đám đông
        }

        [Fact]
        public void OptionRepository_Rejects_Bad_Column_Name()
        {
            var repo = new OptionRepository(new Db("Host=localhost;Database=x;Username=x"));
            Assert.Throws<ArgumentException>(() => repo.Update(new Dictionary<string, object> { { "page_record_count = 1; --", 1 } }));
        }

        // ---------- cần DB ----------

        [SkippableFact]
        public void Event_Insert_Update_Review_Uid_And_GetById()
        {
            fx.RequireDb();
            var repo = new EventRepository(fx.Strict);
            long id = repo.Insert("tbl_face_events", new Dictionary<string, object>
            {
                { "event_time", DateTime.Now }, { "camera_index", 1 }, { "employee_name", "O'Brien" }, { "is_match_success", true }, { "age", null }
            });
            Assert.True(id > 0);

            repo.Update("tbl_face_events", id, new Dictionary<string, object> { { "emotion_text", "vui" }, { "mask", "co" }, { "glasses", "khong" }, { "beard", "khong" } });
            repo.SetUid("tbl_face_events", id, "uid-1", 3L);
            repo.SetReview("tbl_face_events", id, 1, "Quản trị '", "lý do ' xử lý");

            var t = repo.GetTableById("tbl_face_events", id);
            Assert.Single(t.Rows);
            Assert.Equal("vui", t.Rows[0]["emotion_text"]);
            Assert.Equal("uid-1", t.Rows[0]["uid_code"]);
            Assert.Equal(3, Convert.ToInt32(t.Rows[0]["repeat_count"]));
            Assert.Equal(1, Convert.ToInt32(t.Rows[0]["review_status"]));
            Assert.Equal("lý do ' xử lý", t.Rows[0]["review_note"]);

            repo.SetReview("tbl_face_events", id, 2, "Quản trị", null);   // bỏ qua: không đụng review_note
            t = repo.GetTableById("tbl_face_events", id);
            Assert.Equal(2, Convert.ToInt32(t.Rows[0]["review_status"]));
            Assert.Equal("lý do ' xử lý", t.Rows[0]["review_note"]);

            var group = repo.GetFaceGroup(id, 100, "uid-1");
            Assert.Single(group.Rows);
            Assert.Single(repo.GetFaceGroup(id, 100, "").Rows);
            Assert.Empty(repo.GetFaceGroup(id, 100, "khac").Rows);
        }

        [SkippableFact]
        public void Event_Temp_Insert_Clean_And_Partitions()
        {
            fx.RequireDb();
            var repo = new EventRepository(fx.Strict);
            long id = repo.InsertEvent(EventTypes.Crowd, new Dictionary<string, object> { { "event_time", DateTime.Now }, { "person_count", "3/10" } });
            repo.InsertTemp(EventTypes.Crowd, new Dictionary<string, object> { { "id", id }, { "event_time", DateTime.Now.AddDays(-2) }, { "person_count", "3/10" } });
            Assert.Equal(1, fx.Strict.Scalar<int>("select count(*) from tbl_temp_events where id = @id", new { id }));
            // person_count nằm trong extra (jsonb), event_type = 2
            var row = fx.Strict.GetTable("select event_type, extra->>'person_count' as pc from tbl_events where id = @id", new { id });
            Assert.Equal(2, Convert.ToInt32(row.Rows[0]["event_type"]));
            Assert.Equal("3/10", row.Rows[0]["pc"]);

            repo.CleanTempBefore(DateTime.Now.AddDays(-1));
            Assert.Equal(0, fx.Strict.Scalar<int>("select count(*) from tbl_temp_events where id = @id", new { id }));

            repo.CreatePartitions(12);   // gọi lại không lỗi
        }

        [SkippableFact]
        public void Options_And_Company_Read_Update()
        {
            fx.RequireDb();
            fx.Strict.Execute("insert into tbl_options (id, page_record_count) values (0, 10) on conflict (id) do nothing");
            fx.Strict.Execute("insert into tbl_company_infos (id) values (0) on conflict (id) do nothing");

            var opt = new OptionRepository(fx.Strict);
            opt.Update(new Dictionary<string, object> { { "page_record_count", 25 }, { "departments_json", "[\"A\",\"B\"]" }, { "is_show_face_box", true }, { "min_score_threshold", 61.5 } });
            var row = opt.GetTable().Rows[0];
            Assert.Equal(25, Convert.ToInt32(row["page_record_count"]));
            Assert.Equal("[\"A\",\"B\"]", row["departments_json"]);
            Assert.Equal(61.5, Convert.ToDouble(row["min_score_threshold"]));

            var at = new DateTime(2026, 11, 18, 10, 30, 0);
            opt.Touch(at, true);
            Assert.Equal(at, opt.GetUpdatedAt());
            Assert.Equal(at, Convert.ToDateTime(opt.GetUpdateTimes().Rows[0]["camera_updated_at"]));

            var company = new CompanyInfoRepository(fx.Strict);
            company.Update("Tên '", "Địa chỉ", "0123", "web", new byte[] { 1, 2, 3 }, "Báo cáo", "ĐC báo cáo");
            var c = company.GetTable().Rows[0];
            Assert.Equal("Tên '", c["company_name"]);
            Assert.Equal(new byte[] { 1, 2, 3 }, (byte[])c["logo_company_image"]);
            company.Update("x", "y", "z", "w", null, "r", "a");
            Assert.True(company.GetTable().Rows[0]["logo_company_image"] is DBNull);
        }

        [SkippableFact]
        public void Employee_And_Vehicle_Search_Count()
        {
            fx.RequireDb();
            string tag = Guid.NewGuid().ToString("N").Substring(0, 8);
            var emp = new EmployeeRepository(fx.Strict);
            emp.Insert(new EmployeeRecord { FullName = "Nguyễn " + tag, Department = "PB" + tag, IsLocked = false });
            emp.Insert(new EmployeeRecord { FullName = "Trần " + tag, Department = "PB" + tag, IsLocked = true });

            var f = new EmployeeFilter { Department = "PB" + tag };
            Assert.Equal(2, emp.Count(f));
            f.Status = 2;
            Assert.Equal(1, emp.Count(f));
            Assert.Equal("Trần " + tag, emp.Search(f).Rows[0]["full_name"]);
            f.Status = 0; f.FullName = "nguyễn";                       // không phân biệt hoa/thường
            Assert.Equal(1, emp.Search(f).Rows.Count);
            Assert.True(emp.GetFaceInfoForSync().Rows.Count >= 2);

            var veh = new VehicleRepository(fx.Strict);
            veh.Insert(new VehicleRecord { PlateNumber = "29A-" + tag, OwnerName = "Chủ " + tag, Status = 0 });
            Assert.Equal(1, veh.Count("29a-" + tag, null));
            Assert.Equal(1, veh.Search(null, "chủ " + tag).Rows.Count);
            Assert.True(veh.GetActiveTable().Rows.Count >= 1);
        }

        [SkippableFact]
        public void DoorSchedule_GetById_And_DeactivateAll()
        {
            fx.RequireDb();
            var repo = new DoorScheduleRepository(fx.Strict);
            long id = repo.Insert(new DoorScheduleRecord { Name = "L" + Guid.NewGuid().ToString("N").Substring(0, 8), IsActive = true, CreatedAt = DateTime.Now, Note = "" });
            Assert.Single(repo.GetTableById(id).Rows);
            repo.DeactivateAll();
            Assert.False(repo.Get(id).IsActive);
        }
    }
}
