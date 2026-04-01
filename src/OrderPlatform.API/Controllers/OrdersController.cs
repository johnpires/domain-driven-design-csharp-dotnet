using Microsoft.AspNetCore.Mvc;
using Orders.Application.Orders.Commands.PlaceOrder;
using Orders.Application.Orders.Queries.GetOrderById;
using Orders.Domain.Orders;

namespace OrderPlatform.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly PlaceOrderCommandHandler _placeOrderHandler;
    private readonly IOrderRepository _orderRepository;

    public OrdersController(PlaceOrderCommandHandler placeOrderHandler, IOrderRepository orderRepository)
    {
        _placeOrderHandler = placeOrderHandler;
        _orderRepository = orderRepository;
    }

    /// <summary>Criar e confirmar um novo pedido</summary>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderCommand command, CancellationToken ct)
    {
        var orderId = await _placeOrderHandler.HandleAsync(command, ct);
        return CreatedAtAction(nameof(GetOrder), new { id = orderId }, new { id = orderId });
    }

    /// <summary>Buscar pedido por ID</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(id, ct);
        if (order is null) return NotFound();

        var dto = new OrderDetailDto(
            Id: order.Id,
            CustomerId: order.CustomerId,
            Status: order.Status.ToString(),
            TotalAmount: order.Total.Amount,
            Currency: order.Total.Currency,
            Items: order.Items.Select(i => new OrderItemDto(
                i.ProductId, i.ProductName, i.UnitPrice.Amount, i.Quantity,
                i.UnitPrice.Amount * i.Quantity
            )),
            ShippingAddress: order.ShippingAddress is null ? null : new AddressDto(
                order.ShippingAddress.Street, order.ShippingAddress.Number,
                order.ShippingAddress.City, order.ShippingAddress.State, order.ShippingAddress.ZipCode
            ),
            CancellationReason: order.CancellationReason,
            CreatedAt: order.CreatedAt,
            ConfirmedAt: order.ConfirmedAt,
            ShippedAt: order.ShippedAt,
            DeliveredAt: order.DeliveredAt,
            CancelledAt: order.CancelledAt
        );

        return Ok(dto);
    }

    /// <summary>Listar pedidos de um cliente</summary>
    [HttpGet("customer/{customerId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomerOrders(Guid customerId, CancellationToken ct)
    {
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId, ct);
        return Ok(orders.Select(o => new
        {
            o.Id,
            o.CustomerId,
            Status = o.Status.ToString(),
            TotalAmount = o.Total.Amount,
            ItemCount = o.Items.Count,
            o.CreatedAt
        }));
    }

    /// <summary>Cancelar um pedido</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(Guid id, [FromBody] CancelOrderRequest request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(id, ct);
        if (order is null) return NotFound();
        order.Cancel(request.Reason);
        await _orderRepository.UpdateAsync(order, ct);
        return NoContent();
    }
}

public record CancelOrderRequest(string Reason);
