using System;
using System.Linq;
using Pg;
using Pg.Crud;
using Xunit;

namespace STM.Data.Tests
{
    /// <summary>CRUD các bảng phẳng trên PostgreSQL thật, với dữ liệu "khó": dấu ', tiếng Việt, chuỗi giống SQL injection.</summary>
    [Collection("db")]
    public class RepositoryTests
    {
        readonly DbFixture fx;
        public RepositoryTests(DbFixture fx) { this.fx = fx; }

        // chuỗi cố ý gây lỗi nếu SQL bị nối chuỗi
        public static readonly string Nasty = "O'Brien \"x\" \\ ; drop table tbl_employees; -- Nguyễn Văn Á 日本";

        static readonly DateTime Dt = new DateTime(2026, 11, 17, 13, 45, 59);

        EmployeeRecord NewEmployee(string name)
        {
            return new EmployeeRecord
            {
                IdentityCode = "ID'1", FullName = name, BirthYear = "1990", Gender = 1, Phone = "0912'345", Address = Nasty,
                EmployeeCode = "NV-01", Position = "Trưởng phòng", Department = "Kỹ thuật", Unit = "Đơn vị 1", Note = Nasty,
                MainFaceImageFile = @"D:\DuLieuAnh\a'b.jpg", FaceInfoJson = "[{\"fileAnh\":\"a'b\",\"ten\":\"" + Nasty.Replace("\"", "\\\"") + "\"}]",
                MatchTrackbarThreshold = 55, MatchScoreLimit = 80, RepeatRecognitionCount = 3,
                IsSkipDeviationCompare = true, IsLocked = true, IsDoorLimited = true, DoorCameraIndexes = "0,1",
                DoorScheduleId = 7, AdAccount = "ad'acc", PlateNumber = "30A-123.45", Alias = "bí danh", CaseName = "vụ việc",
                GroupName = "Nhóm A", WantedOrderDate = Dt, WantedUnit = "đv", WantedReason = "lý do", AlertUnit = "cb",
                IsBlacklist = 1, BlacklistGroupName = "bl", IsWhitelist = 0, WhitelistGroupName = "wl", Status = 2, Description = "mô tả"
            };
        }

        [SkippableFact]
        public void Employee_Insert_Get_Update_Delete_RoundTrip()
        {
            fx.RequireDb();
            var repo = new EmployeeRepository(fx.Strict);
            var e = NewEmployee(Nasty);

            long id = repo.Insert(e);
            Assert.True(id > 0);

            var got = repo.Get(id);
            Assert.NotNull(got);
            Assert.Equal(id, got.Id);
            // mọi thuộc tính (trừ Id) phải đọc ra đúng như đã ghi
            foreach (var p in typeof(EmployeeRecord).GetProperties().Where(p => p.Name != "Id"))
                Assert.True(Equals(p.GetValue(e), p.GetValue(got)), "Sai thuộc tính " + p.Name + ": ghi '" + p.GetValue(e) + "' đọc '" + p.GetValue(got) + "'");

            got.FullName = "Tên mới ' sửa";
            got.IsLocked = false;
            got.Status = 9;
            Assert.True(repo.Update(got));
            var again = repo.Get(id);
            Assert.Equal("Tên mới ' sửa", again.FullName);
            Assert.False(again.IsLocked);
            Assert.Equal(9, again.Status);
            Assert.Equal(e.Address, again.Address); // cột không sửa phải giữ nguyên

            Assert.True(repo.Delete(id));
            Assert.Null(repo.Get(id));
        }

        [SkippableFact]
        public void Employee_Injection_String_Does_Not_Damage_Table()
        {
            fx.RequireDb();
            var repo = new EmployeeRepository(fx.Strict);
            long id = repo.Insert(NewEmployee("x'); drop table tbl_employees; --"));
            Assert.True(id > 0);
            Assert.True(repo.Count() >= 1); // bảng còn nguyên
            Assert.Equal("x'); drop table tbl_employees; --", repo.Get(id).FullName);
        }

        [SkippableFact]
        public void Employee_SetGroup_Rename_SetFaceInfo()
        {
            fx.RequireDb();
            var repo = new EmployeeRepository(fx.Strict);
            string dept = "PB-" + Guid.NewGuid().ToString("N");
            var a = NewEmployee("A"); a.Department = dept;
            var b = NewEmployee("B"); b.Department = dept;
            long ia = repo.Insert(a), ib = repo.Insert(b);

            Assert.True(repo.SetGroup(ia, "Nhóm ' mới"));
            Assert.Equal("Nhóm ' mới", repo.Get(ia).GroupName);

            Assert.True(repo.RenameValue("department", dept, dept + "-moi'"));
            Assert.Equal(dept + "-moi'", repo.Get(ia).Department);
            Assert.Equal(dept + "-moi'", repo.Get(ib).Department);

            Assert.True(repo.SetFaceInfo(ib, "[{\"x\":\"'\"}]", @"C:\a'b.jpg"));
            Assert.Equal("[{\"x\":\"'\"}]", repo.Get(ib).FaceInfoJson);

            // tên cột lạ bị từ chối (không cho ghép vào SQL)
            Assert.Throws<ArgumentException>(() => repo.RenameValue("full_name; drop table tbl_employees", "a", "b"));
        }

        [SkippableFact]
        public void Vehicle_RoundTrip()
        {
            fx.RequireDb();
            var repo = new VehicleRepository(fx.Strict);
            var v = new VehicleRecord
            {
                PlateNumber = "30A-9999'", VehicleType = "Ô tô", VehicleColor = "Đen", VehicleBrand = "Toyota", VehicleModel = "Camry",
                VehicleGroup = "g", VehicleDetailInfo = Nasty, OwnerCode = "c", OwnerName = Nasty, OwnerBirthday = Dt, OwnerGender = 1,
                OwnerPhone = "0912", OwnerAddress = "Hà Nội", OwnerGroup = "og", OwnerCompany = "cty", OwnerDepartment = "pb",
                OwnerDetailInfo = "d", GroupName = "n", WantedOrderDate = Dt, WantedUnit = "u", WantedReason = "r", AlertUnit = "a",
                IsBlacklist = 1, BlacklistGroupName = "b", IsWhitelist = 0, WhitelistGroupName = "w", Status = 0, Description = "mô tả"
            };
            long id = repo.Insert(v);
            var got = repo.Get(id);
            foreach (var p in typeof(VehicleRecord).GetProperties().Where(p => p.Name != "Id"))
                Assert.True(Equals(p.GetValue(v), p.GetValue(got)), "Sai thuộc tính " + p.Name);

            got.PlateNumber = "29B-1'1";
            Assert.True(repo.Update(got));
            Assert.Equal("29B-1'1", repo.Get(id).PlateNumber);
            Assert.True(repo.Delete(id));
            Assert.Null(repo.Get(id));
        }

        [SkippableFact]
        public void DoorSchedule_RoundTrip_And_NameExists()
        {
            fx.RequireDb();
            var repo = new DoorScheduleRepository(fx.Strict);
            string name = "Lịch ' " + Guid.NewGuid().ToString("N");
            var s = new DoorScheduleRecord
            {
                Name = name, CreatedAt = Dt, CreatedBy = "admin", IsActive = true,
                MondaySchedule = "[{\"from\":\"08:00\",\"to\":\"17:00\"}]", TuesdaySchedule = "[]", WednesdaySchedule = "[]",
                ThursdaySchedule = "[]", FridaySchedule = "[]", SaturdaySchedule = "[]", SundaySchedule = "[]", Note = ""
            };
            long id = repo.Insert(s);
            Assert.True(repo.NameExists(name, -1));
            Assert.False(repo.NameExists(name, id)); // trừ chính nó
            var got = repo.Get(id);
            Assert.Equal(s.MondaySchedule, got.MondaySchedule);
            Assert.True(got.IsActive);
            got.IsActive = false;
            Assert.True(repo.Update(got));
            Assert.False(repo.Get(id).IsActive);
            Assert.True(repo.Delete(id));
        }

        [SkippableFact]
        public void MonitoringPoint_RoundTrip_With_Image_Bytes()
        {
            fx.RequireDb();
            var repo = new MonitoringPointRepository(fx.Strict);
            var img = Enumerable.Range(0, 5000).Select(i => (byte)(i % 251)).ToArray();
            var p = new MonitoringPointRecord
            {
                PointCode = 12, Name = "Cổng ' chính", Description = "d", DirectionCode = 2, DirectionDescription = "dd",
                ManagingUnit = "mu", Note = "n", ProvinceName = "HN", DistrictName = "CG", WardName = "NT", StreetName = "B19",
                MapImage = img, HasGpsText = 1, GoogleGpsAddress = "g", GpsCoordinates = "21.0,105.8",
                Longitude = "105.8", Latitude = "21.03", OperatingUnit = "ou", PointIp = "10.0.0.1", VmsIp = "10.0.0.2",
                ProcessingIp = "10.0.0.3", ImageFolder = @"D:\Anh", Status = 1
            };
            long id = repo.Insert(p);
            var got = repo.Get(id);
            Assert.Equal(img, got.MapImage);
            Assert.Equal("105.8", got.Longitude);
            Assert.Equal("Cổng ' chính", got.Name);
            Assert.True(repo.Delete(id));
        }

        [SkippableFact]
        public void Log_Write_Is_Parameterized()
        {
            fx.RequireDb();
            var repo = new LogRepository(fx.Strict);
            string desc = "Thêm nhân viên O'Brien ; drop table tbl_logs; --";
            Assert.True(repo.Write("10.0.0.5", Dt, "ad'min", "Quản trị ' viên", desc));
            var last = repo.GetAll().Last();
            Assert.Equal(desc, last.Description);
            Assert.Equal("ad'min", last.LoginName);
            Assert.Equal(Dt, last.LoggedAt);
        }

        [SkippableFact]
        public void Insert_Failure_Throws_And_Raises_Error_Event()
        {
            fx.RequireDb();
            // tên quá dài cho varchar(50) trong tbl_door_schedules.name => lỗi, kiểu hành vi của app (không ném)
            var repo = new DoorScheduleRepository(fx.Strict);
            string raised = null;
            var db = new Db(fx.ConnectionString);
            db.Error += (sql, ex) => raised = sql;
            Assert.ThrowsAny<Exception>(() => new DoorScheduleRepository(db).Insert(new DoorScheduleRecord { Name = new string('x', 500) }));
            Assert.NotNull(raised);
        }
    }
}
