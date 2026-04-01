using Orders.Domain.Common;
using Orders.Domain.Orders;
using Orders.Domain.Orders.Events;
using Orders.Domain.Shared.ValueObjects;

namespace Orders.Domain.Tests;

public class OrderTests
{
    private static Guid ACustomerId() => Guid.NewGuid();
    private static Guid AProductId() => Guid.NewGuid();
    private static Money APrice(decimal amount = 50m) => new(amount);
    private static Address AnAddress() => new("Rua das Flores", "100", "São Paulo", "SP", "01310100");

    // ============================================================
    // CRIAÇÃO
    // ============================================================

    [Fact]
    public void Create_WithValidCustomerId_ShouldCreateDraftOrder()
    {
        var customerId = ACustomerId();
        var order = Order.Create(customerId);

        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total.Amount);
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => Order.Create(Guid.Empty));
    }

    // ============================================================
    // ADICIONAR ITENS
    // ============================================================

    [Fact]
    public void AddItem_ToDraftOrder_ShouldAddItemAndRecalculateTotal()
    {
        var order = Order.Create(ACustomerId());

        order.AddItem(AProductId(), "Produto A", APrice(100m), 2);

        Assert.Single(order.Items);
        Assert.Equal(200m, order.Total.Amount);
    }

    [Fact]
    public void AddItem_SameProduct_ShouldIncreaseQuantity()
    {
        var order = Order.Create(ACustomerId());
        var productId = AProductId();

        order.AddItem(productId, "Produto A", APrice(50m), 2);
        order.AddItem(productId, "Produto A", APrice(50m), 3);

        Assert.Single(order.Items);
        Assert.Equal(5, order.Items.Single().Quantity);
        Assert.Equal(250m, order.Total.Amount);
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ShouldThrowDomainException()
    {
        var order = Order.Create(ACustomerId());
        Assert.Throws<DomainException>(() => order.AddItem(AProductId(), "Produto", APrice(10m), 0));
    }

    [Fact]
    public void AddItem_ToConfirmedOrder_ShouldThrowDomainException()
    {
        var order = CreateConfirmedOrder();
        Assert.Throws<DomainException>(() => order.AddItem(AProductId(), "Produto", APrice(10m), 1));
    }

    // ============================================================
    // CONFIRMAR
    // ============================================================

    [Fact]
    public void Confirm_OrderWithItemsAndAddress_ShouldConfirmAndRaiseDomainEvent()
    {
        var order = CreateConfirmedOrder();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.NotNull(order.ConfirmedAt);
        Assert.Single(order.DomainEvents.OfType<OrderConfirmedEvent>());
    }

    [Fact]
    public void Confirm_EmptyOrder_ShouldThrowDomainException()
    {
        var order = Order.Create(ACustomerId());
        order.SetShippingAddress(AnAddress());

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_WithoutAddress_ShouldThrowDomainException()
    {
        var order = Order.Create(ACustomerId());
        order.AddItem(AProductId(), "Produto", APrice(10m), 1);

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    // ============================================================
    // CANCELAR
    // ============================================================

    [Fact]
    public void Cancel_DraftOrder_ShouldCancelAndRaiseEvent()
    {
        var order = Order.Create(ACustomerId());
        order.Cancel("Mudei de ideia");

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal("Mudei de ideia", order.CancellationReason);
        Assert.Single(order.DomainEvents.OfType<OrderCancelledEvent>());
    }

    [Fact]
    public void Cancel_DeliveredOrder_ShouldThrowDomainException()
    {
        var order = CreateOrderInStatus(OrderStatus.Delivered);
        Assert.Throws<DomainException>(() => order.Cancel("tentativa"));
    }

    [Fact]
    public void Cancel_AlreadyCancelledOrder_ShouldThrowDomainException()
    {
        var order = Order.Create(ACustomerId());
        order.Cancel("primeiro cancelamento");

        Assert.Throws<DomainException>(() => order.Cancel("segundo cancelamento"));
    }

    // ============================================================
    // CICLO DE VIDA COMPLETO
    // ============================================================

    [Fact]
    public void FullCycle_DraftToDelivered_ShouldPassAllStates()
    {
        var order = CreateConfirmedOrder();
        order.StartProcessing();
        order.Ship("BR123456789");
        order.Deliver();

        Assert.Equal(OrderStatus.Delivered, order.Status);
        Assert.NotNull(order.ShippedAt);
        Assert.NotNull(order.DeliveredAt);
    }

    // ============================================================
    // HELPERS
    // ============================================================

    private static Order CreateConfirmedOrder()
    {
        var order = Order.Create(ACustomerId());
        order.AddItem(AProductId(), "Produto A", APrice(100m), 1);
        order.SetShippingAddress(AnAddress());
        order.Confirm();
        return order;
    }

    private static Order CreateOrderInStatus(OrderStatus status)
    {
        var order = Order.Create(ACustomerId());
        order.AddItem(AProductId(), "Produto", APrice(10m), 1);
        order.SetShippingAddress(AnAddress());

        if (status >= OrderStatus.Confirmed) order.Confirm();
        if (status >= OrderStatus.Processing) order.StartProcessing();
        if (status >= OrderStatus.Shipped) order.Ship("TRACK123");
        if (status == OrderStatus.Delivered) order.Deliver();
        if (status == OrderStatus.Cancelled) order.Cancel("teste");

        return order;
    }
}
