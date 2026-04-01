namespace Orders.Domain.Orders;

public enum OrderStatus
{
    Draft,
    Confirmed,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
