using Orders.Domain.Common;
using Orders.Domain.Orders;
using Orders.Domain.Shared.ValueObjects;

namespace Orders.Application.Orders.Commands.PlaceOrder;

public class PlaceOrderCommandHandler
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlaceOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(PlaceOrderCommand command, CancellationToken ct = default)
    {
        var order = Order.Create(command.CustomerId);

        foreach (var item in command.Items)
        {
            order.AddItem(
                productId: item.ProductId,
                productName: item.ProductName,
                unitPrice: new Money(item.UnitPrice),
                quantity: item.Quantity
            );
        }

        var addr = command.ShippingAddress;
        order.SetShippingAddress(new Address(
            addr.Street, addr.Number, addr.City, addr.State, addr.ZipCode, addr.Complement
        ));

        order.Confirm();

        await _orderRepository.AddAsync(order, ct);
        await _unitOfWork.CommitAsync(ct);

        return order.Id;
    }
}

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken ct = default);
}
