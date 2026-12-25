using Shop.Data;
using Shop.Reports;

namespace Shop.Tests;

public class CustomerReportTests
{
    [Fact]
    public async Task Counts_only_completed_orders()
    {
        using var shop = new TestShop(
            NewCustomer("Ada",
                NewOrder(OrderStatus.Completed, 10.10m, day: 1),
                NewOrder(OrderStatus.Completed, 20.20m, day: 5),
                NewOrder(OrderStatus.New, 500m, day: 8),
                NewOrder(OrderStatus.Cancelled, 900m, day: 9)));

        var row = Assert.Single((await shop.RunReportAsync()).Rows);

        Assert.Equal("Ada", row.Name);
        Assert.Equal(2, row.CompletedOrders);
        Assert.Equal(30.30m, row.Revenue);
        Assert.Equal(new DateTime(2026, 1, 5), row.LastOrderOn);
    }

    [Fact]
    public async Task Keeps_customers_without_completed_orders()
    {
        using var shop = new TestShop(
            NewCustomer("Ada", NewOrder(OrderStatus.Completed, 10m, day: 1)),
            NewCustomer("Bob"),
            NewCustomer("Cleo", NewOrder(OrderStatus.Cancelled, 99m, day: 2)));

        var rows = (await shop.RunReportAsync()).Rows;

        Assert.Equal(["Ada", "Bob", "Cleo"], rows.Select(r => r.Name));
        Assert.All(rows.Skip(1), r =>
        {
            Assert.Equal(0, r.CompletedOrders);
            Assert.Equal(0m, r.Revenue);
            Assert.Null(r.LastOrderOn);
        });
    }

    [Fact]
    public async Task Sorts_by_revenue_then_by_name()
    {
        using var shop = new TestShop(
            NewCustomer("Cleo", NewOrder(OrderStatus.Completed, 50m, day: 1)),
            NewCustomer("Bob", NewOrder(OrderStatus.Completed, 50m, day: 2)),
            NewCustomer("Ada", NewOrder(OrderStatus.Completed, 9m, day: 3)),
            NewCustomer("Dan", NewOrder(OrderStatus.Completed, 100m, day: 4)));

        var rows = (await shop.RunReportAsync()).Rows;

        Assert.Equal(["Dan", "Bob", "Cleo", "Ada"], rows.Select(r => r.Name));
    }

    [Fact]
    public async Task Handles_a_growing_customer_base()
    {
        const int few = 5;
        const int many = 50;

        var small = await RunForAsync(customers: few, ordersPerCustomer: 4);
        var large = await RunForAsync(customers: many, ordersPerCustomer: 4);

        Assert.True(
            large.Queries <= small.Queries,
            $"The report sent {small.Queries} queries to the database for {few} customers " +
            $"and {large.Queries} queries for {many} customers. " +
            "Expected: the number of queries does not grow with the number of customers.");
    }

    [Fact]
    public async Task Handles_a_long_order_history()
    {
        const int customers = 50;
        const int ordersPerCustomer = 40;
        const int limit = customers * 10;

        var run = await RunForAsync(customers, ordersPerCustomer);

        Assert.True(
            run.RowsRead <= limit,
            $"The report read {run.RowsRead} rows from the database to print {customers} lines " +
            $"({customers} customers, {ordersPerCustomer} orders each). " +
            $"Expected: no more than {limit} rows.");
    }

    /// <summary>Runs the report on generated data and checks that every line is correct.</summary>
    private static async Task<ReportRun> RunForAsync(int customers, int ordersPerCustomer)
    {
        var data = Enumerable.Range(1, customers)
            .Select(c => NewCustomer(
                $"Customer {c:000}",
                Enumerable.Range(1, ordersPerCustomer)
                    .Select(o => NewOrder(
                        o % 4 == 0 ? OrderStatus.Cancelled : OrderStatus.Completed,
                        c * 10 + o + 0.10m,
                        day: o))
                    .ToArray()))
            .ToArray();

        using var shop = new TestShop(data);
        var run = await shop.RunReportAsync();

        var expected = data
            .Select(c =>
            {
                var completed = c.Orders.Where(o => o.Status == OrderStatus.Completed).ToList();

                return new CustomerReportRow
                {
                    CustomerId = c.Id,
                    Name = c.Name,
                    CompletedOrders = completed.Count,
                    Revenue = completed.Sum(o => o.Total),
                    LastOrderOn = completed.Max(o => o.PlacedOn)
                };
            })
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.Name);

        Assert.Equal(expected, run.Rows);

        return run;
    }

    private static Customer NewCustomer(string name, params Order[] orders) =>
        new() { Name = name, Orders = [.. orders] };

    private static Order NewOrder(OrderStatus status, decimal total, int day) =>
        new() { Status = status, Total = total, PlacedOn = new DateTime(2026, 1, 1).AddDays(day - 1) };
}
