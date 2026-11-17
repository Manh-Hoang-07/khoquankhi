using System;
using System.Data;
using Dapper;

namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Bỏ Kind của DateTime khi ghi: cột timestamp không có múi giờ nên lưu đúng giờ địa phương
    /// (Utc được đổi sang Local). Dùng cho tham số Dapper và bulk copy.
    /// </summary>
    internal sealed class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
    {
        public static DateTime Normalize(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc) value = value.ToLocalTime();
            return DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
        }

        public override void SetValue(IDbDataParameter parameter, DateTime value)
        {
            parameter.DbType = DbType.DateTime;
            parameter.Value = Normalize(value);
        }

        public override DateTime Parse(object value)
        {
            return (DateTime)value;
        }
    }
}
