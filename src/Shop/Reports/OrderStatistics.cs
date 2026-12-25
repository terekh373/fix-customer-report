using Microsoft.EntityFrameworkCore;
using Shop.Data;

namespace Shop.Reports;

public class OrderStatistics(ShopContext db)
{
    public async Task<CustomerTotals> GetTotalsAsync(int customerId, CancellationToken cancellationToken = default)
    {
        var completed = db.Orders
            .Where(o => o.CustomerId == customerId && o.Status == OrderStatus.Completed);

        var count = await completed.CountAsync(cancellationToken);
        var revenue = await completed.SumAsync(o => o.Total, cancellationToken);
        var lastOrderOn = await completed.MaxAsync(o => (DateTime?)o.PlacedOn, cancellationToken);

        return new CustomerTotals(count, revenue, lastOrderOn);
    }
}

public record CustomerTotals(int CompletedOrders, decimal Revenue, DateTime? LastOrderOn);
