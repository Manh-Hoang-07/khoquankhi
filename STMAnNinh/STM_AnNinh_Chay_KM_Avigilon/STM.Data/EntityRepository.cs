using System.Collections.Generic;
using Dapper;
using Databases.PostgreSql;

namespace STM.Data
{
    /// <summary>CRUD tổng quát cho một bảng phẳng; câu SQL sinh từ <see cref="EntityMap"/>, mọi giá trị đều là tham số.</summary>
    public class EntityRepository<T> where T : class
    {
        protected readonly IPgConnection Db;
        protected readonly EntityMap Map = EntityMap.For<T>();

        static EntityRepository()
        {
            // cột full_name -> thuộc tính FullName
            DefaultTypeMap.MatchNamesWithUnderscores = true;
        }

        public EntityRepository(IPgConnection db)
        {
            Db = db;
        }

        public string TableName { get { return Map.Table; } }

        public List<T> GetAll()
        {
            return Db.Query<T>(Map.SelectAllSql) ?? new List<T>();
        }

        public T Get(long id)
        {
            return Db.QueryFirstOrDefault<T>(Map.SelectByIdSql, new { id });
        }

        /// <summary>Thêm dòng mới, trả id mới (-1 nếu lỗi và ThrowOnError = false).</summary>
        public long Insert(T entity)
        {
            return Db.InsertAndGetId(Map.InsertSql, entity, "id");
        }

        public bool Update(T entity)
        {
            return Db.ExecuteCommand(Map.UpdateSql, entity);
        }

        public bool Delete(long id)
        {
            return Db.ExecuteCommand(Map.DeleteSql, new { id });
        }

        public int Count()
        {
            return Db.GetNumberOfRecords("select count(*) from " + Map.Table, null);
        }
    }

    public class LogRepository : EntityRepository<LogRecord>
    {
        public LogRepository(IPgConnection db) : base(db) { }

        /// <summary>Ghi 1 dòng nhật ký thao tác.</summary>
        public bool Write(string computerIp, System.DateTime at, string loginName, string fullName, string description)
        {
            return Insert(new LogRecord
            {
                ComputerIp = computerIp,
                LoggedAt = at,
                LoginName = loginName,
                FullName = fullName,
                Description = description,
                Note = ""
            }) > 0;
        }
    }

    public class EmployeeRepository : EntityRepository<EmployeeRecord>
    {
        public EmployeeRepository(IPgConnection db) : base(db) { }

        /// <summary>Đổi nhóm của 1 nhân viên.</summary>
        public bool SetGroup(long id, string groupName)
        {
            return Db.ExecuteCommand("update tbl_employees set group_name = @g where id = @id", new { g = groupName ?? "", id });
        }

        /// <summary>Đổi tên phòng ban/chức vụ/nhóm hàng loạt. column: department | position | group_name.</summary>
        public bool RenameValue(string column, string oldValue, string newValue)
        {
            if (column != "department" && column != "position" && column != "group_name")
                throw new System.ArgumentException("Cột không hợp lệ: " + column);
            return Db.ExecuteCommand("update tbl_employees set \"" + column + "\" = @n where \"" + column + "\" = @o", new { n = newValue, o = oldValue });
        }

        /// <summary>Cập nhật thông tin khuôn mặt (JSON) và ảnh chính của 1 nhân viên.</summary>
        public bool SetFaceInfo(long id, string faceInfoJson, string mainFaceImageFile)
        {
            return Db.ExecuteCommand("update tbl_employees set face_info_json = @j, main_face_image_file = @f where id = @id",
                new { j = faceInfoJson, f = mainFaceImageFile, id });
        }
    }

    public class VehicleRepository : EntityRepository<VehicleRecord>
    {
        public VehicleRepository(IPgConnection db) : base(db) { }
    }

    public class DoorScheduleRepository : EntityRepository<DoorScheduleRecord>
    {
        public DoorScheduleRepository(IPgConnection db) : base(db) { }

        public bool NameExists(string name, long exceptId)
        {
            object o = Db.GetValue("select count(*) from tbl_door_schedules where name = @n and id <> @id", new { n = name, id = exceptId });
            return o != null && System.Convert.ToInt64(o) > 0;
        }
    }

    public class MonitoringPointRepository : EntityRepository<MonitoringPointRecord>
    {
        public MonitoringPointRepository(IPgConnection db) : base(db) { }
    }
}
