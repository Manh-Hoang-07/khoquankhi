using Xunit;

namespace STM.Databases.PostgreSql.Tests
{
    public class IdentifierQuoterTests
    {
        private static IdentifierQuoter Make()
        {
            return new IdentifierQuoter(new[] { "tblEvent" }, new[] { "ID", "EventDateTime", "Order", "Count" });
        }

        [Fact]
        public void QuoteTenBangVaCot_DungHoaThuong()
        {
            Assert.Equal("select \"ID\", \"EventDateTime\" from \"tblEvent\" where \"ID\"=@id",
                Make().Quote("select id, eventdatetime from tblevent where id=@id"));
        }

        [Fact]
        public void KhongDungVaoChuoiChuThichThamSo()
        {
            Assert.Equal("select 'id tblevent' -- id\n from \"tblEvent\" where x = @id",
                Make().Quote("select 'id tblevent' -- id\n from tblevent where x = @id"));
        }

        [Fact]
        public void TenDaCoNgoacKep_GiuNguyen()
        {
            Assert.Equal("select \"id\" from \"tblEvent\"", Make().Quote("select \"id\" from tblevent"));
        }

        [Fact]
        public void LoiGoiHamTrungTenCot_GiuNguyen()
        {
            Assert.Equal("select count(*) from \"tblEvent\"", Make().Quote("select count(*) from tblevent"));
        }

        [Fact]
        public void TuKhoaSqlTrungTenCot_KhongBiQuote()
        {
            Assert.Equal("select \"ID\" from \"tblEvent\" order by \"ID\"", Make().Quote("select id from tblevent order by id"));
        }

        [Fact]
        public void TuKhoaSauDauCham_DuocQuote()
        {
            Assert.Equal("select e.\"Order\" from \"tblEvent\" e", Make().Quote("select e.order from tblevent e"));
        }

        [Fact]
        public void ExactTableVaColumn()
        {
            var q = Make();
            Assert.Equal("tblEvent", q.ExactTable("TBLEVENT"));
            Assert.Equal("EventDateTime", q.ExactColumn("eventdatetime"));
            Assert.Null(q.ExactTable("khongco"));
        }

        [Fact]
        public void DanhSachRong_KhongDoiSql()
        {
            var q = new IdentifierQuoter(new string[0], new string[0]);
            Assert.True(q.IsEmpty);
            Assert.Equal("select id from t", q.Quote("select id from t"));
        }
    }
}
