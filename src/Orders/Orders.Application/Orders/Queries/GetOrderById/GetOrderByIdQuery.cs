namespace Orders.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid OrderId);

public record OrderDetailDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string Currency,
    IEnumerable<OrderItemDto> Items,
    AddressDto? ShippingAddress,
    string? CancellationReason,
    DateTime CreatedAt,
    DateTime? ConfirmedAt,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    DateTime? CancelledAt
);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal
);

public record AddressDto(
    string Street,
    string Number,
    string City,
    string State,
    string ZipCode
);
