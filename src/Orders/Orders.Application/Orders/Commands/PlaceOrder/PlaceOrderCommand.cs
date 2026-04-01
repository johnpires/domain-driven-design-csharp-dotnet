namespace Orders.Application.Orders.Commands.PlaceOrder;

public record PlaceOrderCommand(
    Guid CustomerId,
    List<PlaceOrderItemDto> Items,
    PlaceOrderAddressDto ShippingAddress
);

public record PlaceOrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity
);

public record PlaceOrderAddressDto(
    string Street,
    string Number,
    string City,
    string State,
    string ZipCode,
    string Complement = ""
);
