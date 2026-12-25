namespace Shop.Data;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime PlacedOn { get; set; }

    public OrderStatus Status { get; set; }

    public decimal Total { get; set; }
}

public enum OrderStatus
{
    New,
    Completed,
    Cancelled
}
