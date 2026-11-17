using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using NpgsqlTypes;

namespace STM.Databases.PostgreSql
{
    public partial class PgConnection
    {
        public void BulkCopy(DataSet fromDataSet, string toTableName)
        {
            if (fromDataSet == null || fromDataSet.Tables.Count == 0) return;
            BulkCopy(fromDataSet.Tables[0], toTableName);
        }

        public void BulkCopy(DataTable fromDataTable, string toTableName)
        {
            if (fromDataTable == null || fromDataTable.Rows.Count == 0) return;

            Run("BulkCopy", "COPY " + toTableName, c =>
            {
                var cols = fromDataTable.Columns.Cast<DataColumn>().ToList();

                // tên bảng/cột đúng hoa/thường như trong DB (nếu chưa biết thì dùng nguyên tên được truyền vào)
                var q = GetQuoter();
                string table = (q != null ? q.ExactTable(toTableName) : null) ?? toTableName;
                string colList = string.Join(", ",
                    cols.Select(x => QuoteIdent((q != null ? q.ExactColumn(x.ColumnName) : null) ?? x.ColumnName)));
                string sql = "COPY " + QuoteIdent(table) + " (" + colList + ") FROM STDIN (FORMAT BINARY)";

                using (var writer = c.BeginBinaryImport(sql))
                {
                    foreach (DataRow row in fromDataTable.Rows)
                    {
                        writer.StartRow();
                        foreach (var col in cols)
                        {
                            object v = row[col];
                            if (v == null || v is DBNull) writer.WriteNull();
                            else writer.Write(NormalizeValue(v), MapType(col.DataType));
                        }
                    }
                    writer.Complete();
                }
                return true;
            }, false);
        }

        private static string QuoteIdent(string name)
        {
            return "\"" + name.Replace("\"", "\"\"") + "\"";
        }

        private static object NormalizeValue(object v)
        {
            if (v is DateTime dt) return DateTimeHandler.Normalize(dt);
            return v;
        }

        /// <summary>Kiểu .NET của cột DataTable -> kiểu PostgreSQL khi ghi nhị phân. Kiểu lạ ghi dạng text.</summary>
        private static NpgsqlDbType MapType(Type t)
        {
            if (t == typeof(long)) return NpgsqlDbType.Bigint;
            if (t == typeof(int)) return NpgsqlDbType.Integer;
            if (t == typeof(short)) return NpgsqlDbType.Smallint;
            if (t == typeof(byte)) return NpgsqlDbType.Smallint;
            if (t == typeof(bool)) return NpgsqlDbType.Boolean;
            if (t == typeof(double)) return NpgsqlDbType.Double;
            if (t == typeof(float)) return NpgsqlDbType.Real;
            if (t == typeof(decimal)) return NpgsqlDbType.Numeric;
            if (t == typeof(DateTime)) return NpgsqlDbType.Timestamp;
            if (t == typeof(DateTimeOffset)) return NpgsqlDbType.TimestampTz;
            if (t == typeof(TimeSpan)) return NpgsqlDbType.Interval;
            if (t == typeof(byte[])) return NpgsqlDbType.Bytea;
            if (t == typeof(Guid)) return NpgsqlDbType.Uuid;
            return NpgsqlDbType.Text;
        }
    }
}
