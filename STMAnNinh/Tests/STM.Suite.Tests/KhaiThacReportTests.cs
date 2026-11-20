using STM_KhaiThac_AnNinh;

namespace STM.Suite.Tests
{
    /// <summary>KhaiThac đọc sự kiện: cảnh báo AI nằm chung trong tbl_events (lọc theo event_type), khuôn mặt riêng; form vẫn đọc cột theo tên cũ.</summary>
    [Collection("db")]
    public class KhaiThacReportTests
    {
        readonly DbFixture fx;
        public KhaiThacReportTests(DbFixture fx) { this.fx = fx; }

        static readonly string[] AiKeys = { EventTables.FireSmoke, EventTables.Crowd, EventTables.RestrictedArea, EventTables.Fight, EventTables.Fall, EventTables.Weapon, EventTables.CameraTamper };
        static int TypeOf(string key) { return Array.IndexOf(new[] { "", EventTables.FireSmoke, EventTables.Crowd, EventTables.RestrictedArea, EventTables.Fight, EventTables.Fall, EventTables.Weapon, EventTables.CameraTamper }, key); }

        // seed: mỗi loại 2 dòng trong tháng hiện tại, ảnh duy nhất theo loại
        Dictionary<string, long[]> Seed()
        {
            fx.Strict.Execute("delete from tbl_events");   // các test dùng chung DB: mỗi test tự dựng lại dữ liệu của mình
            var ids = new Dictionary<string, long[]>();
            DateTime t = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 8, 0, 0).AddMinutes(5);
            foreach (string key in AiKeys)
            {
                int type = TypeOf(key);
                string extra = key == EventTables.Crowd ? "{\"person_count\":\"3/10\"}"
                             : key == EventTables.Fight ? "{\"ai_person_response_json\":\"[1]\",\"rec_crop_image\":\"crop.jpg\"}"
                             : key == EventTables.Fall ? "{\"left_angle\":12.5,\"right_angle\":20,\"limit_angle\":45}"
                             : key == EventTables.Weapon ? "{\"weapon_algorithm\":2,\"matched_person_coordinates\":\"1;2;3;4\"}" : null;
                var two = new long[2];
                for (int i = 0; i < 2; i++)
                    two[i] = fx.Strict.Scalar<long>(
                        "insert into tbl_events (event_type, event_time, camera_index, camera_name, image_file, original_image_file, alert_content, review_status, extra) " +
                        "values (@type, @t, @cam, @cn, @img, @orig, @content, 0, cast(@extra as jsonb)) returning id",
                        new { type, t = t.AddMinutes(type * 10 + i), cam = 100 + i, cn = "Cam " + (100 + i), img = key + "_" + i + "_" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".jpg", orig = "o_" + key + i + ".jpg", content = key, extra });
                ids[key] = two;
            }
            return ids;
        }

        [SkippableFact]
        public void Events_Of_Each_Ai_Type_Only_Return_That_Type_With_Old_Column_Names()
        {
            fx.RequireDb();
            var rep = new ReportRepository(fx.Strict);
            var ids = Seed();
            DateTime from = DateTime.Now.AddMonths(-1), to = DateTime.Now.AddMonths(1);

            foreach (string key in AiKeys)
            {
                DataTable dt = rep.Events(key, from, to, new[] { new EventCond("NoiDungCanhBao", "=", key) });
                Assert.Equal(2, dt.Rows.Count);
                Assert.Equal(ids[key].OrderBy(x => x), dt.Rows.Cast<DataRow>().Select(r => Convert.ToInt64(r["ID"])).OrderBy(x => x));
                foreach (string oldName in new[] { "ID", "EventDateTime", "indexCamera", "FileAnhGoc", "FileAnh", "ViTri", "TrangThaiKiemDuyet", "NoiDungCanhBao", "TraLoiFullAI", "ListRecCanhBao" })
                    Assert.True(dt.Columns.Contains(oldName), key + " thiếu cột cũ " + oldName);

                // không lẫn loại khác
                Assert.Equal(2, rep.CountEvents(key, from, to));
                // lấy 1 dòng theo id, theo ảnh; id của loại khác không ra
                Assert.Single(rep.Event(key, ids[key][0]).Rows);
                DataTable byTime = rep.Event(key, ids[key][0], null, DateTime.Now);
                Assert.Single(byTime.Rows);
                string img = (string)dt.Rows.Cast<DataRow>().First(r => Convert.ToInt64(r["ID"]) == ids[key][1])["FileAnh"];
                Assert.Equal(ids[key][1], Convert.ToInt64(rep.EventByImage(key, img).Rows[0]["ID"]));
                string other = AiKeys.First(k => k != key);
                Assert.Empty(rep.Event(other, ids[key][0]).Rows);
            }
        }

        [SkippableFact]
        public void Type_Specific_Columns_Are_Read_From_Extra_Under_Old_Names()
        {
            fx.RequireDb();
            var rep = new ReportRepository(fx.Strict);
            Seed();
            DateTime from = DateTime.Now.AddMonths(-1), to = DateTime.Now.AddMonths(1);

            Assert.Equal("3/10", rep.Events(EventTables.Crowd, from, to, null).Rows[0]["SoNguoi"]);
            DataRow fall = rep.Events(EventTables.Fall, from, to, null).Rows[0];
            Assert.Equal(12.5, Convert.ToDouble(fall["GocTrai"]));
            Assert.Equal(45.0, Convert.ToDouble(fall["GocGioiHan"]));
            DataRow fight = rep.Events(EventTables.Fight, from, to, null).Rows[0];
            Assert.Equal("crop.jpg", fight["RecCropImage"]);
            Assert.Equal("[1]", fight["TraLoiFullAINguoi"]);
            DataRow weapon = rep.Events(EventTables.Weapon, from, to, null).Rows[0];
            Assert.Equal(2, Convert.ToInt32(weapon["ThuatToanVuKhi"]));
            Assert.Equal("1;2;3;4", weapon["ToaDoNguoiTrungKhop"]);

            // lọc theo cột trong extra
            Assert.Equal(2, rep.Events(EventTables.Fall, from, to, new[] { new EventCond("GocTrai", ">=", 10.0) }).Rows.Count);
            Assert.Empty(rep.Events(EventTables.Fall, from, to, new[] { new EventCond("GocTrai", ">", 100.0) }).Rows);
            Assert.Equal(2, rep.Events(EventTables.Crowd, from, to, new[] { new EventCond("SoNguoi", "like", "3/%") }).Rows.Count);
            // lọc kết hợp nhiều điều kiện + chọn cột + giới hạn
            DataTable some = rep.Events(EventTables.Fall, from, to, new[] { new EventCond("indexCamera", "=", 101) }, new[] { "ID", "FileAnh", "GocPhai" }, true, 5);
            Assert.Single(some.Rows);
            Assert.Equal(new[] { "ID", "FileAnh", "GocPhai" }, some.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());
        }

        [SkippableFact]
        public void CountByDate_Update_And_Review_On_Merged_Table()
        {
            fx.RequireDb();
            var rep = new ReportRepository(fx.Strict);
            var ids = Seed();
            DateTime from = DateTime.Now.AddMonths(-1), to = DateTime.Now.AddMonths(1);

            DataTable cnt = rep.CountByDate(EventTables.FireSmoke, from, to, null, false);
            Assert.Equal(2, cnt.Rows.Cast<DataRow>().Sum(r => Convert.ToInt32(r["SoLuong"])));

            Assert.True(rep.UpdateEvent(EventTables.Fall, ids[EventTables.Fall][0], new Dictionary<string, object> { { "TrangThaiKiemDuyet", 1 }, { "NguoiKiemDuyet", "Quản trị '" }, { "GhiChuKiemDuyet", "ghi chú" } }));
            DataRow r0 = rep.Event(EventTables.Fall, ids[EventTables.Fall][0]).Rows[0];
            Assert.Equal(1, Convert.ToInt32(r0["TrangThaiKiemDuyet"]));
            Assert.Equal("Quản trị '", r0["NguoiKiemDuyet"]);
            // chỉ đúng loại: id của ngã không sửa được qua khóa loại khác
            Assert.False(rep.UpdateEvent(EventTables.Crowd, ids[EventTables.Fall][1], new Dictionary<string, object> { { "TrangThaiKiemDuyet", 2 } }));
            Assert.Equal(0, Convert.ToInt32(rep.Event(EventTables.Fall, ids[EventTables.Fall][1]).Rows[0]["TrangThaiKiemDuyet"]));
            // cột nằm trong extra: không sửa trực tiếp
            Assert.Throws<ArgumentException>(() => rep.UpdateEvent(EventTables.Fall, ids[EventTables.Fall][0], new Dictionary<string, object> { { "GocTrai", 1.0 } }));
            // khóa lạ và toán tử lạ bị chặn (không vào SQL)
            Assert.Throws<ArgumentException>(() => rep.Events("tbl_users", from, to, null));
            Assert.Throws<ArgumentException>(() => rep.Events(EventTables.Fall, from, to, new[] { new EventCond("GocTrai", "; drop table x --", 1) }));
            Assert.Throws<ArgumentException>(() => rep.Events(EventTables.Fall, from, to, new[] { new EventCond("khong_co", "=", 1) }));
        }

        [SkippableFact]
        public void Face_Events_Still_Use_Their_Own_Table()
        {
            fx.RequireDb();
            var rep = new ReportRepository(fx.Strict);
            DateTime t = DateTime.Now;
            fx.Strict.Execute("insert into tbl_face_events (event_time, camera_index, image_file, employee_name, is_match_success) values (@t, 1, 'face1.jpg', 'Nguyễn A', true), (@t, 2, 'face2.jpg', '', false)", new { t });
            DataTable dt = rep.Events(EventTables.Face, t.AddHours(-1), t.AddHours(1), new[] { new EventCond("IsDoiChieuThanhCong", "=", true) });
            Assert.Single(dt.Rows);
            Assert.Equal("Nguyễn A", dt.Rows[0]["TenNhanVien"]);
            DataTable byDay = rep.CountByDate(EventTables.Face, t.AddHours(-1), t.AddHours(1), null, true);
            Assert.Equal(2, byDay.Rows.Count);   // 2 trạng thái đối chiếu
            Assert.Equal(2, rep.CountEvents(EventTables.Face, null, null));
            Assert.Equal(1, rep.LatestMatchedFaces(t.AddHours(-1), 10).Rows.Count);
            Assert.Equal("face1.jpg", rep.EventByImage(EventTables.Face, "face1.jpg").Rows[0]["FileAnh"]);
        }

        [SkippableFact]
        public void Every_LegacyColumns_Mapping_Selects_Without_Error()
        {
            fx.RequireDb();
            var field = typeof(LegacyColumns).GetField("maps", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            var maps = (System.Collections.IDictionary)field.GetValue(null);
            Assert.True(maps.Count >= 10);
            foreach (string key in maps.Keys)
            {
                string source = key.StartsWith("ai_") ? EventTables.AiEvents : key;
                // chạy thật câu select đầy đủ cột: cột nào ánh xạ sai sẽ ném lỗi PostgreSQL
                fx.Strict.GetTable("select " + LegacyColumns.SelectList(key) + " from " + source + " limit 1");
            }
            // mọi loại AI đều có ánh xạ
            foreach (string key in AiKeys) Assert.True(maps.Contains(key), "Thiếu ánh xạ " + key);
        }

        [Fact]
        public void EventTables_FromLegacy_Maps_Old_Names()
        {
            Assert.Equal(EventTables.Fall, EventTables.FromLegacy("tblEventNga_2026_11"));
            Assert.Equal(EventTables.Crowd, EventTables.FromLegacy("tblEventDamDong_2026_11"));
            Assert.Equal(EventTables.RestrictedArea, EventTables.FromLegacy("tblEventVungCam_2026_11"));
            Assert.Equal(EventTables.FireSmoke, EventTables.FromLegacy("tblEventKhoiChay_2026_11"));
            Assert.Equal(EventTables.Fight, EventTables.FromLegacy("tblEventDanhNhau_2026_11"));
            Assert.Equal(EventTables.Weapon, EventTables.FromLegacy("tblEventVuKhi_2026_11"));
            Assert.Equal(EventTables.CameraTamper, EventTables.FromLegacy("tblEventCamChe_2026_11"));
            Assert.Equal(EventTables.Face, EventTables.FromLegacy("tblEvent_2026_11"));
            Assert.Throws<ArgumentException>(() => EventTables.FromLegacy("tblUsers"));
            Assert.Equal("tbl_events", EventTables.Source(EventTables.Fall));
            Assert.Equal("tbl_face_events", EventTables.Source(EventTables.Face));
            Assert.Equal("", EventTables.TypeFilter(EventTables.Face));
            Assert.Equal(" and event_type = 5", EventTables.TypeFilter(EventTables.Fall));
        }

        [SkippableFact]
        public void Schema_Version_Check_Needs_Canhbao_4_And_Khaithac_1()
        {
            fx.RequireDb();
            Assert.Equal(4, Migrator.GetCurrentVersion(fx.Strict, "canhbao"));
            Assert.Equal(1, Migrator.GetCurrentVersion(fx.Strict, "khaithac"));
            var rf = new RecordingFileRepository(fx.Strict);
            Assert.Empty(rf.GetLatestBefore(1, DateTime.Now).Rows);
        }
    }
}
