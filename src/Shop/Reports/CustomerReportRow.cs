namespace Shop.Reports;

public record CustomerReportRow
{
    public int CustomerId { get; init; }

    public required string Name { get; init; }

    public int CompletedOrders { get; init; }

    public decimal Revenue { get; init; }

    public DateTime? LastOrderOn { get; init; }
}
