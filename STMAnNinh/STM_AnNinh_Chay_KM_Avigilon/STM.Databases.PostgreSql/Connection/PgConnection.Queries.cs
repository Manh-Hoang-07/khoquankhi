using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using Dapper;

namespace STM.Databases.PostgreSql
{
    public partial class PgConnection
    {
        private static readonly Regex ReturningRegex = new Regex(@"\breturning\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SafeIdentifier = new Regex(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

        public DataTable GetTable(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("GetTable", sql, c =>
            {
                using (var reader = c.ExecuteReader(sql, Wrap(param)))
                {
                    return ResultReader.ReadTable(reader, "Table");
                }
            }, null);
        }

        public DataSet GetDataSet(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("GetDataSet", sql, c =>
            {
                var ds = new DataSet();
                using (var reader = c.ExecuteReader(sql, Wrap(param)))
                {
                    int i = 0;
                    do
                    {
                        ds.Tables.Add(ResultReader.ReadTable(reader, i == 0 ? "Table" : "Table" + i));
                        i++;
                    } while (reader.NextResult());
                }
                return ds;
            }, null);
        }

        public object GetValue(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("GetValue", sql, c => c.ExecuteScalar(sql, Wrap(param)), null);
        }

        public bool ExecuteCommand(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("ExecuteCommand", sql, c =>
            {
                c.Execute(sql, Wrap(param));
                return true;
            }, false);
        }

        public bool ExecuteCommand(string sql, object param, string blobParam, byte[] blob)
        {
            var p = new DynamicParameters(param);
            AddBinary(p, blobParam, blob);
            return ExecuteCommand(sql, p);
        }

        public int GetNumberOfRecords(string sql, object param)
        {
            sql = Q(sql);
            return Run("GetNumberOfRecords", sql, c =>
            {
                object o = c.ExecuteScalar(sql, Wrap(param));
                return (o == null || o is DBNull) ? 0 : Convert.ToInt32(o);
            }, 0);
        }

        public List<T> Query<T>(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("Query", sql, c => c.Query<T>(sql, Wrap(param)).ToList(), null);
        }

        public T QueryFirstOrDefault<T>(string sql, object param = null)
        {
            sql = Q(sql);
            return Run("QueryFirstOrDefault", sql, c => c.QueryFirstOrDefault<T>(sql, Wrap(param)), default(T));
        }

        public long InsertAndGetId(string sql, object param, string idColumn = "ID")
        {
            // idColumn được ghép chuỗi nên phải là tên định danh an toàn
            if (string.IsNullOrEmpty(idColumn) || !SafeIdentifier.IsMatch(idColumn))
                throw new ArgumentException("idColumn không hợp lệ: " + idColumn, "idColumn");

            string text = Q(ReturningRegex.IsMatch(sql) ? sql : sql.TrimEnd().TrimEnd(';') + " RETURNING " + idColumn);
            return Run("InsertAndGetId", text, c =>
            {
                object o = c.ExecuteScalar(text, Wrap(param));
                return (o == null || o is DBNull) ? -1L : Convert.ToInt64(o);
            }, -1L);
        }

        public bool ExecuteTransaction(IEnumerable<PgStatement> statements)
        {
            if (statements == null) throw new ArgumentNullException("statements");
            var list = statements.Select(s => new PgStatement(Q(s.Sql), s.Param)).ToList();
            if (list.Count == 0) return true;

            return Run("ExecuteTransaction", list[list.Count - 1].Sql, c =>
            {
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        foreach (var s in list)
                        {
                            LastSql = s.Sql; // khi lỗi, LastSql là câu gây lỗi
                            c.Execute(s.Sql, Wrap(s.Param), tx);
                        }
                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { /* kết nối đã hỏng */ }
                        throw;
                    }
                }
            }, false);
        }

        #region Hỗ trợ tham số

        /// <summary>Tham số dạng từ điển (IDictionary / IEnumerable KeyValuePair) được chuyển thành DynamicParameters để Dapper hiểu.</summary>
        private static object Wrap(object param)
        {
            if (param == null || param is DynamicParameters) return param;
            if (param is IEnumerable<KeyValuePair<string, object>>) return new DynamicParameters(param);
            return param;
        }

        private static void AddBinary(DynamicParameters p, string name, byte[] value)
        {
            if (string.IsNullOrEmpty(name)) return;
            p.Add(name.TrimStart('@'), value, DbType.Binary);
        }

        #endregion
    }
}
