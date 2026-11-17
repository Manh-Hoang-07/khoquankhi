using System;
using Dapper;

namespace STM.Databases.PostgreSql
{
    public partial class PgConnection
    {
        public DateTime GetServerDateTime()
        {
            // timestamp không múi giờ, cùng quy ước với cột timestamp trong schema
            return Run("GetServerDateTime", "SELECT localtimestamp",
                c => Convert.ToDateTime(c.ExecuteScalar("SELECT localtimestamp")), DateTime.Now);
        }

        public bool IsTableExist(string tableName)
        {
            // so sánh không phân biệt hoa/thường, tìm trong các schema của search_path
            const string sql =
                "SELECT EXISTS (SELECT 1 FROM information_schema.tables " +
                "WHERE table_schema = any (current_schemas(false)) AND lower(table_name) = lower(@name))";
            return Run("IsTableExist", sql, c => Convert.ToBoolean(c.ExecuteScalar(sql, new { name = tableName })), false);
        }

        public bool IsColumnExist(string columnName, string tableName)
        {
            const string sql =
                "SELECT EXISTS (SELECT 1 FROM information_schema.columns " +
                "WHERE table_schema = any (current_schemas(false)) AND lower(table_name) = lower(@t) AND lower(column_name) = lower(@c))";
            return Run("IsColumnExist", sql,
                c => Convert.ToBoolean(c.ExecuteScalar(sql, new { t = tableName, c = columnName })), false);
        }
    }
}
