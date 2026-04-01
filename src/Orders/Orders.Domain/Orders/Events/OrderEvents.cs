using Orders.Domain.Common;

namespace Orders.Domain.Orders.Events;

public record OrderItemSnapshot(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);

public record OrderConfirmedEvent(
    Guid OrderId,
    Guid CustomerId,
    IEnumerable<OrderItemSnapshot> Items,
    decimal TotalAmount,
    DateTime ConfirmedAt
) : IDomainEvent;

public record OrderCancelledEvent(
    Guid OrderId,
    Guid CustomerId,
    string Reason,
    string PreviousStatus,
    DateTime CancelledAt
) : IDomainEvent;

public record OrderShippedEvent(
    Guid OrderId,
    string TrackingCode,
    DateTime ShippedAt
) : IDomainEvent;

public record OrderDeliveredEvent(
    Guid OrderId,
    DateTime DeliveredAt
) : IDomainEvent;

public record OrderProcessingStartedEvent(
    Guid OrderId
) : IDomainEvent;
