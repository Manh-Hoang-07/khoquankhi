using System;
using Npgsql;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Lỗi khi làm việc với PostgreSQL. Giữ đủ thông tin để debug: thao tác nào, câu SQL nào,
    /// mã lỗi PostgreSQL (SqlState) và ngoại lệ gốc (InnerException).
    /// </summary>
    public class PgException : Exception
    {
        private const int MaxSqlLength = 1000;

        public PgException(string operation, string sql, Exception inner)
            : base(BuildMessage(operation, sql, inner), inner)
        {
            Operation = operation;
            Sql = sql;

            var pg = inner as PostgresException;
            if (pg != null)
            {
                SqlState = pg.SqlState;
                TableName = pg.TableName;
                ColumnName = pg.ColumnName;
                ConstraintName = pg.ConstraintName;
            }
        }

        /// <summary>Tên thao tác (GetTable, ExecuteCommand, Open...).</summary>
        public string Operation { get; }

        /// <summary>Câu SQL đã gửi tới PostgreSQL (sau khi đặt ngoặc kép tên nếu có); null với lỗi kết nối.</summary>
        public string Sql { get; }

        /// <summary>Mã lỗi PostgreSQL 5 ký tự (vd "23505" = trùng khóa), null nếu không phải lỗi do server trả về.</summary>
        public string SqlState { get; }

        public string TableName { get; }
        public string ColumnName { get; }
        public string ConstraintName { get; }

        /// <summary>True nếu lỗi do mất/không có kết nối tới server (khác với lỗi câu SQL).</summary>
        public bool IsConnectionError
        {
            get
            {
                var ne = InnerException as NpgsqlException;
                if (ne == null || InnerException is PostgresException) return false;
                return ne.InnerException is System.Net.Sockets.SocketException
                    || ne.InnerException is System.IO.IOException
                    || ne.IsTransient;
            }
        }

        private static string BuildMessage(string operation, string sql, Exception inner)
        {
            string msg = operation + " lỗi: " + (inner != null ? inner.Message : "(không rõ)");
            if (!string.IsNullOrEmpty(sql))
                msg += Environment.NewLine + "SQL: " + (sql.Length > MaxSqlLength ? sql.Substring(0, MaxSqlLength) + "..." : sql);
            return msg;
        }
    }
}
