using System;
using System.Data;
using Dapper;

namespace Pg
{
    /// <summary>Cấu hình toàn cục của Dapper, chạy đúng một lần (Db tự gọi).</summary>
    static class PgSetup
    {
        static readonly object gate = new object();
        static bool done;

        public static void Init()
        {
            if (done) return;
            lock (gate)
            {
                if (done) return;
                DefaultTypeMap.MatchNamesWithUnderscores = true;   // cột full_name -> thuộc tính FullName
                SqlMapper.AddTypeHandler(new TimestampHandler());
                done = true;
            }
        }

        /// <summary>
        /// Cột timestamp không có múi giờ nên lưu đúng giờ địa phương: bỏ Kind khi ghi (Utc đổi sang Local),
        /// tránh Npgsql từ chối DateTime Local/Utc cho timestamp.
        /// </summary>
        sealed class TimestampHandler : SqlMapper.TypeHandler<DateTime>
        {
            public override void SetValue(IDbDataParameter parameter, DateTime value)
            {
                if (value.Kind == DateTimeKind.Utc) value = value.ToLocalTime();
                parameter.DbType = DbType.DateTime;
                parameter.Value = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
            }

            public override DateTime Parse(object value)
            {
                // Npgsql 10 trả PostgreSQL date dưới dạng DateOnly khi đọc object.
                return value is DateOnly date ? date.ToDateTime(TimeOnly.MinValue) : (DateTime)value;
            }
        }
    }
}
