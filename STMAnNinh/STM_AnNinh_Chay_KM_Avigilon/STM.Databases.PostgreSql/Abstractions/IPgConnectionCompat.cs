namespace STM.Databases.PostgreSql
{
    /// <summary>
    /// Các hàm kiểu cũ (tương thích với SilverSea SqlServerConnection) để code cũ không phải đổi.
    /// Project mới nên dùng <see cref="IPgConnection"/> với tham số @ten thay cho các hàm này.
    /// </summary>
    public interface IPgConnectionCompat : IPgConnection
    {
        /// <summary>SELECT count(*) FROM tableName. Chỉ truyền tên bảng cố định (được ghép chuỗi).</summary>
        int GetNumberOfRecords(string tableName);

        /// <summary>SELECT count(*) FROM tableName WHERE conditionString. Điều kiện được ghép chuỗi: không đưa dữ liệu người dùng vào.</summary>
        int GetNumberOfRecords(string tableName, string conditionString);

        /// <summary>Lệnh với 1 tham số nhị phân. Thay bằng ExecuteCommand(sql, param, blobParam, blob).</summary>
        bool ExecuteCommand(string sql, string parameter, byte[] value);

        /// <summary>Lệnh với 2 tham số nhị phân.</summary>
        bool ExecuteCommand(string sql, string parameter1, byte[] value1, string parameter2, byte[] value2);

        /// <summary>Lệnh với 3 tham số nhị phân.</summary>
        bool ExecuteCommand(string sql, string parameter1, byte[] value1, string parameter2, byte[] value2, string parameter3, byte[] value3);
    }
}
