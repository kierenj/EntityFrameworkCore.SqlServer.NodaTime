using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Xunit;

namespace SimplerSoftware.EntityFrameworkCore.SqlServer.NodaTime.Tests
{
    // Repro for https://github.com/StevenRasmussen/EntityFrameworkCore.SqlServer.NodaTime/issues/52
    // The plugin previously returned the first registered mapping for a store type when ClrType
    // was null, which caused EF Core 10 to coerce System.DateTime expressions through the
    // NodaTime.Instant mapping during query translation.
    [Collection(nameof(DatabaseTestCollection))]
    public class Issue52Tests : QueryTestBase
    {
        public Issue52Tests(DatabaseTestFixture databaseTestFixture)
            : base(databaseTestFixture) { }

        [Fact]
        public void Select_DateTimeUtcNow_DoesNotApplyInstantTypeMapping()
        {
            var queryString = this.Db.Race.Select(r => new { NowUtc = DateTime.UtcNow }).ToQueryString();

            Assert.Contains("GETUTCDATE()", queryString);
        }

        [Fact]
        public void Where_LocalDateTimeVariable_GreaterThanOrEqual_DateTimeUtcNow_Translates()
        {
            var dt = new DateTime(2019, 7, 1);

            var queryString = this.Db.Race.Where(r => dt >= DateTime.UtcNow).ToQueryString();

            Assert.Contains("GETUTCDATE()", queryString);
        }
    }
}
