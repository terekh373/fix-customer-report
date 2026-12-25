using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shop.Data;
using Shop.Reports;
using SQLitePCL;

namespace Shop.Tests;

/// <summary>
/// A real SQLite database in memory. Runs the report and records what the database had to do for it.
/// </summary>
public sealed class TestShop : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public TestShop(params Customer[] customers)
    {
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
        db.Customers.AddRange(customers);
        db.SaveChanges();
    }

    public async Task<ReportRun> RunReportAsync()
    {
        var statements = 0;
        var rowCounter = new RowCounter();

        // Listens to SQLite itself, so it sees every statement, however it was sent.
        strdelegate_trace onStatement = (_, _) => Interlocked.Increment(ref statements);
        raw.sqlite3_trace(_connection.Handle!, onStatement, null);

        try
        {
            await using var db = CreateContext(rowCounter);
            var rows = await new CustomerReport(db).BuildAsync();

            return new ReportRun(rows, statements, rowCounter.Rows);
        }
        finally
        {
            raw.sqlite3_trace(_connection.Handle!, (strdelegate_trace?)null, null);
        }
    }

    public void Dispose() => _connection.Dispose();

    private ShopContext CreateContext(params IInterceptor[] interceptors) =>
        new(new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(_connection)
            .AddInterceptors(interceptors)
            .Options);
}

public record ReportRun(IReadOnlyList<CustomerReportRow> Rows, int Queries, int RowsRead);
