using Orders.Domain.Common;
using Orders.Domain.Shared.ValueObjects;

namespace Orders.Domain.Orders;

public class OrderItem : Entity
{
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public Money UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private OrderItem() { ProductName = string.Empty; UnitPrice = Money.Zero; }

    internal OrderItem(Guid productId, string productName, Money unitPrice, int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(int amount)
    {
        if (amount <= 0) throw new DomainException("Quantidade deve ser positiva.");
        Quantity += amount;
    }
}
