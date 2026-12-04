using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

public static class TestDb
{
    /// <summary>An open in-memory SQLite connection keeps the schema alive for the context's lifetime.</summary>
    public static (TharaaDbContext db, SqliteConnection keepAlive) Create()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<TharaaDbContext>().UseSqlite(connection).Options;
        var db = new TharaaDbContext(options);
        db.Database.EnsureCreated();
        return (db, connection);
    }

    public static IConfiguration JwtConfig() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string>
        {
            ["Jwt:Secret"] = "test-only-secret-0123456789-0123456789",
            ["Jwt:Issuer"] = "Tharaa.Tests",
            ["Jwt:Audience"] = "Tharaa.Tests"
        })
        .Build();
}
