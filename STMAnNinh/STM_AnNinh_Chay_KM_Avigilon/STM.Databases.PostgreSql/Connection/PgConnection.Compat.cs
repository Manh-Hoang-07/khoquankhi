using Dapper;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Các hàm kiểu cũ (xem <see cref="IPgConnectionCompat"/>), giữ để code cũ không phải đổi.
    /// Tất cả đều quy về các hàm lõi trong PgConnection.Queries.cs.
    /// </summary>
    public partial class PgConnection
    {
        public int GetNumberOfRecords(string tableName)
        {
            return GetNumberOfRecords("SELECT count(*) FROM " + tableName, (object)null);
        }

        public int GetNumberOfRecords(string tableName, string conditionString)
        {
            string sql = "SELECT count(*) FROM " + tableName;
            if (!string.IsNullOrWhiteSpace(conditionString))
                sql += " WHERE " + conditionString;
            return GetNumberOfRecords(sql, (object)null);
        }

        public bool ExecuteCommand(string sql, string parameter, byte[] value)
        {
            var p = new DynamicParameters();
            AddBinary(p, parameter, value);
            return ExecuteCommand(sql, p);
        }

        public bool ExecuteCommand(string sql, string parameter1, byte[] value1, string parameter2, byte[] value2)
        {
            var p = new DynamicParameters();
            AddBinary(p, parameter1, value1);
            AddBinary(p, parameter2, value2);
            return ExecuteCommand(sql, p);
        }

        public bool ExecuteCommand(string sql, string parameter1, byte[] value1, string parameter2, byte[] value2, string parameter3, byte[] value3)
        {
            var p = new DynamicParameters();
            AddBinary(p, parameter1, value1);
            AddBinary(p, parameter2, value2);
            AddBinary(p, parameter3, value3);
            return ExecuteCommand(sql, p);
        }
    }
}
