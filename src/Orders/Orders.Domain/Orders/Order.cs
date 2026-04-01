using Orders.Domain.Common;
using Orders.Domain.Orders.Events;
using Orders.Domain.Shared.ValueObjects;

namespace Orders.Domain.Orders;

public class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money Total { get; private set; }
    public Address? ShippingAddress { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { Total = Money.Zero; }

    public static Order Create(Guid customerId)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("CustomerId é obrigatório.");

        return new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Draft,
            Total = Money.Zero,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddItem(Guid productId, string productName, Money unitPrice, int quantity)
    {
        EnsureEditable();
        if (quantity <= 0) throw new DomainException("Quantidade deve ser maior que zero.");
        if (unitPrice.Amount <= 0) throw new DomainException("Preço unitário deve ser positivo.");
        if (string.IsNullOrWhiteSpace(productName)) throw new DomainException("Nome do produto é obrigatório.");

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
            existing.IncreaseQuantity(quantity);
        else
            _items.Add(new OrderItem(productId, productName, unitPrice, quantity));

        Recalculate();
    }

    public void RemoveItem(Guid productId)
    {
        EnsureEditable();
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new DomainException($"Produto {productId} não encontrado no pedido.");
        _items.Remove(item);
        Recalculate();
    }

    public void SetShippingAddress(Address address)
    {
        EnsureEditable();
        ShippingAddress = address ?? throw new DomainException("Endereço de entrega é obrigatório.");
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException("Apenas pedidos em rascunho podem ser confirmados.");
        if (!_items.Any())
            throw new DomainException("Pedido sem itens não pode ser confirmado.");
        if (ShippingAddress is null)
            throw new DomainException("Endereço de entrega é obrigatório para confirmar o pedido.");

        Status = OrderStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;

        Raise(new OrderConfirmedEvent(
            OrderId: Id,
            CustomerId: CustomerId,
            Items: _items.Select(i => new OrderItemSnapshot(i.ProductId, i.ProductName, i.UnitPrice.Amount, i.Quantity)),
            TotalAmount: Total.Amount,
            ConfirmedAt: ConfirmedAt.Value
        ));
    }

    public void StartProcessing()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Apenas pedidos confirmados podem ser processados.");
        Status = OrderStatus.Processing;
        Raise(new OrderProcessingStartedEvent(Id));
    }

    public void Ship(string trackingCode)
    {
        if (Status != OrderStatus.Processing)
            throw new DomainException("Apenas pedidos em processamento podem ser enviados.");
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new DomainException("Código de rastreio é obrigatório.");

        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
        Raise(new OrderShippedEvent(Id, trackingCode, ShippedAt.Value));
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new DomainException("Apenas pedidos enviados podem ser marcados como entregues.");
        Status = OrderStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        Raise(new OrderDeliveredEvent(Id, DeliveredAt.Value));
    }

    public void Cancel(string reason)
    {
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new DomainException($"Pedido com status '{Status}' não pode ser cancelado.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Motivo do cancelamento é obrigatório.");

        var previousStatus = Status;
        Status = OrderStatus.Cancelled;
        CancellationReason = reason;
        CancelledAt = DateTime.UtcNow;

        Raise(new OrderCancelledEvent(Id, CustomerId, reason, previousStatus.ToString(), CancelledAt.Value));
    }

    private void EnsureEditable()
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException($"Pedido no status '{Status}' não pode ser modificado.");
    }

    private void Recalculate()
    {
        Total = _items.Aggregate(Money.Zero,
            (sum, item) => new Money(sum.Amount + item.UnitPrice.Amount * item.Quantity));
    }
}
