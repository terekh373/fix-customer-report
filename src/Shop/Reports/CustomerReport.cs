using Microsoft.EntityFrameworkCore;
using Shop.Data;

namespace Shop.Reports;

/// <summary>One line per customer, best customers first.</summary>
public class CustomerReport(ShopContext db)
{
    private readonly OrderStatistics _statistics = new(db);

    public async Task<IReadOnlyList<CustomerReportRow>> BuildAsync(CancellationToken cancellationToken = default)
    {
        var customers = await db.Customers
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var rows = new List<CustomerReportRow>(customers.Count);

        foreach (var customer in customers)
        {
            var totals = await _statistics.GetTotalsAsync(customer.Id, cancellationToken);

            rows.Add(new CustomerReportRow
            {
                CustomerId = customer.Id,
                Name = customer.Name,
                CompletedOrders = totals.CompletedOrders,
                Revenue = totals.Revenue,
                LastOrderOn = totals.LastOrderOn
            });
        }

        return rows
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.Name)
            .ToList();
    }
}
