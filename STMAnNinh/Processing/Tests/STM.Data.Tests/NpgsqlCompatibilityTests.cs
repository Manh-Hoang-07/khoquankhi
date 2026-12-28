using System;
using Xunit;

namespace STM.Data.Tests
{
    [Collection("db")]
    public class NpgsqlCompatibilityTests
    {
        readonly DbFixture fx;
        public NpgsqlCompatibilityTests(DbFixture fx) { this.fx = fx; }

        public class DateRow
        {
            public DateTime Day { get; set; }
        }

        [SkippableFact]
        public void MapsPostgresDateToDateTimeProperty()
        {
            fx.RequireDb();
            var row = fx.Strict.QueryFirstOrDefault<DateRow>("select date '2026-01-02' as day");
            Assert.Equal(new DateTime(2026, 1, 2), row.Day);
        }

        [SkippableFact]
        public void ReadsPostgresTimeAsTimeOnly()
        {
            fx.RequireDb();
            Assert.Equal(new TimeOnly(12, 34, 56), fx.Strict.Scalar<object>("select time '12:34:56'"));
        }
    }
}
