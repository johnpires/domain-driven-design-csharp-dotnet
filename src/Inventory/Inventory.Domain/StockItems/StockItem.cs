namespace Inventory.Domain.StockItems;

public class StockItem
{
    private readonly List<StockReservation> _reservations = new();

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int ReservedQuantity => _reservations.Sum(r => r.Quantity);
    public IReadOnlyCollection<StockReservation> Reservations => _reservations.AsReadOnly();

    private StockItem() { }

    public static StockItem Create(Guid productId, int initialQuantity)
    {
        if (initialQuantity < 0) throw new InvalidOperationException("Quantidade inicial não pode ser negativa.");
        return new StockItem { Id = Guid.NewGuid(), ProductId = productId, AvailableQuantity = initialQuantity };
    }

    public void Reserve(int quantity, Guid orderId)
    {
        if (quantity <= 0) throw new InvalidOperationException("Quantidade deve ser positiva.");
        if (AvailableQuantity < quantity)
            throw new InsufficientStockException(ProductId, AvailableQuantity, quantity);
        if (_reservations.Any(r => r.OrderId == orderId))
            throw new InvalidOperationException($"Pedido {orderId} já possui reserva.");

        AvailableQuantity -= quantity;
        _reservations.Add(new StockReservation(Guid.NewGuid(), orderId, quantity));
    }

    public void ReleaseReservation(Guid orderId)
    {
        var reservation = _reservations.FirstOrDefault(r => r.OrderId == orderId);
        if (reservation is null) return;
        _reservations.Remove(reservation);
        AvailableQuantity += reservation.Quantity;
    }

    public void Replenish(int quantity)
    {
        if (quantity <= 0) throw new InvalidOperationException("Quantidade deve ser positiva.");
        AvailableQuantity += quantity;
    }
}

public record StockReservation(Guid Id, Guid OrderId, int Quantity);

public class InsufficientStockException : Exception
{
    public InsufficientStockException(Guid productId, int available, int requested)
        : base($"Estoque insuficiente para produto {productId}. Disponível: {available}, Solicitado: {requested}") { }
}
