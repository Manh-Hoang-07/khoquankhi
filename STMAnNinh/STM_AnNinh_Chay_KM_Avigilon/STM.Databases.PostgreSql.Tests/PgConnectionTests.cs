using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;
using Xunit;

namespace STM.Databases.PostgreSql.Tests
{
    /// <summary>Không cần PostgreSQL thật: dùng cổng không có server để kiểm tra xử lý lỗi và cấu hình.</summary>
    public class PgConnectionTests
    {
        private static PgConnection Unreachable()
        {
            var c = new PgConnection("127.0.0.1", "db", "u", "p", 59999);
            c.ConnectTimeoutSeconds = 2;
            return c;
        }

        [Fact]
        public void MacDinh_NemPgException()
        {
            var c = Unreachable();
            var ex = Assert.Throws<PgException>(() => c.GetTable("select 1"));
            Assert.Equal("GetTable", ex.Operation);
            Assert.Equal("select 1", ex.Sql);
            Assert.True(ex.IsConnectionError);
            Assert.NotNull(ex.InnerException);
            Assert.Same(ex, c.LastException);
            Assert.Equal(ConnectionState.Broken, c.State);
        }

        [Fact]
        public void TatThrowOnError_TraGiaTriLoi()
        {
            var c = Unreachable();
            c.ThrowOnError = false;
            Assert.Null(c.GetTable("select 1"));
            Assert.Null(c.GetValue("select 1"));
            Assert.Null(c.Query<int>("select 1"));
            Assert.False(c.ExecuteCommand("select 1"));
            Assert.Equal(-1L, c.InsertAndGetId("insert into t(a) values(1)", null));
            Assert.Equal(0, c.GetNumberOfRecords("t"));
            Assert.False(c.Open());
            Assert.NotNull(c.LastError);
        }

        [Fact]
        public void LastError_ChuaSql()
        {
            var c = Unreachable();
            c.ThrowOnError = false;
            c.GetTable("select 42");
            Assert.Contains("SQL: select 42", c.LastError);
            Assert.Equal("select 42", c.LastSql);
        }

        [Fact]
        public void BatSuKienLoi_CaHaiCheDo()
        {
            var c = Unreachable();
            var events = new List<string>();
            c.DatabaseConnectionErrorEvent += m => events.Add(m);
            Assert.Throws<PgException>(() => c.GetValue("select 1"));
            c.ThrowOnError = false;
            c.GetValue("select 2");
            Assert.Equal(2, events.Count);
        }

        [Fact]
        public void HandlerNemLoi_KhongLamHongLuongGoi()
        {
            var c = Unreachable();
            c.ThrowOnError = false;
            c.DatabaseConnectionErrorEvent += m => throw new InvalidOperationException();
            Assert.Null(c.GetTable("select 1"));
        }

        [Fact]
        public async Task Async_NemPgException()
        {
            var c = Unreachable();
            await Assert.ThrowsAsync<PgException>(() => c.GetTableAsync("select 1"));
            c.ThrowOnError = false;
            Assert.Null(await c.GetTableAsync("select 1"));
        }

        [Fact]
        public async Task Async_HuyThiNemOperationCanceled()
        {
            var c = Unreachable();
            var cts = new CancellationTokenSource();
            cts.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => c.GetTableAsync("select 1", null, cts.Token));
        }

        [Theory]
        [InlineData("id; drop table x")]
        [InlineData("")]
        [InlineData("a b")]
        public void InsertAndGetId_IdColumnKhongHopLe(string col)
        {
            var c = Unreachable();
            Assert.Throws<ArgumentException>(() => c.InsertAndGetId("insert into t(a) values(1)", null, col));
        }

        [Fact]
        public void ConnectionString_GhepTuThuocTinh()
        {
            var c = new PgConnection("db.local:6543", "mydb", "bob", "pw") { ApplicationName = "TestApp" };
            var b = new NpgsqlConnectionStringBuilder(c.ConnectionString);
            Assert.Equal("db.local", b.Host);
            Assert.Equal(6543, b.Port);
            Assert.Equal("mydb", b.Database);
            Assert.Equal("bob", b.Username);
            Assert.Equal("TestApp", b.ApplicationName);
        }

        [Fact]
        public void ConnectionString_DoiThuocTinhThiGhepLai()
        {
            var c = new PgConnection("h", "d1", "u", "p");
            c.DatabaseName = "d2";
            Assert.Equal("d2", new NpgsqlConnectionStringBuilder(c.ConnectionString).Database);
        }

        [Fact]
        public void ConnectionString_GanTrucTiepThiDungNguyenChuoi()
        {
            var c = new PgConnection("Host=x;Port=1;Database=y;Username=z;Password=w;SSL Mode=Disable");
            c.ServerName = "bo-qua"; // không ảnh hưởng khi đã gán chuỗi
            var b = new NpgsqlConnectionStringBuilder(c.ConnectionString);
            Assert.Equal("x", b.Host);
            Assert.Equal("y", b.Database);
        }

        [Fact]
        public void MacDinh_QuoterTat_ThrowOnErrorBat()
        {
            var c = new PgConnection();
            Assert.True(c.ThrowOnError);
            Assert.False(c.AutoQuoteIdentifiers);
        }

        [Fact]
        public void Dispose_KhongNem()
        {
            var c = Unreachable();
            c.Dispose();
            Assert.Equal(ConnectionState.Closed, c.State);
        }
    }
}
