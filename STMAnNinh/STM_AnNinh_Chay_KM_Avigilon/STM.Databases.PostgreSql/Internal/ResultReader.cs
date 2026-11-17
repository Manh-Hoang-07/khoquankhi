using System;
using System.Collections.Generic;
using System.Data;

namespace STM.Databases.PostgreSql
{
    /// <summary>Đọc kết quả truy vấn vào DataTable.</summary>
    internal static class ResultReader
    {
        /// <summary>Đọc một result set vào DataTable. Cột trùng tên được thêm hậu tố _1, _2... để không làm hỏng DataTable.</summary>
        public static DataTable ReadTable(IDataReader reader, string tableName)
        {
            var dt = new DataTable(tableName);
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string name = reader.GetName(i);
                if (string.IsNullOrEmpty(name)) name = "Column" + i;
                string unique = name;
                int n = 1;
                while (!used.Add(unique)) unique = name + "_" + n++;
                dt.Columns.Add(unique, reader.GetFieldType(i));
            }

            dt.BeginLoadData();
            try
            {
                var values = new object[reader.FieldCount];
                while (reader.Read())
                {
                    reader.GetValues(values);
                    dt.LoadDataRow(values, true);
                }
            }
            finally
            {
                dt.EndLoadData();
            }
            return dt;
        }
    }
}
