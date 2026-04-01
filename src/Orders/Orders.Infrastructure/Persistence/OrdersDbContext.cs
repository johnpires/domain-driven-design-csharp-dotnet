using Microsoft.EntityFrameworkCore;
using Orders.Domain.Common;
using Orders.Domain.Orders;
using Orders.Application.Orders.Commands.PlaceOrder;
using System.Text.Json;

namespace Orders.Infrastructure.Persistence;

public class OrdersDbContext : DbContext, IUnitOfWork
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public async Task<int> CommitAsync(CancellationToken ct = default)
    {
        ConvertDomainEventsToOutboxMessages();
        return await base.SaveChangesAsync(ct);
    }

    private void ConvertDomainEventsToOutboxMessages()
    {
        var outboxMessages = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(e => e.Entity.DomainEvents.Select(domainEvent => new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = domainEvent.GetType().AssemblyQualifiedName!,
                Payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                CreatedAt = DateTime.UtcNow
            }))
            .ToList();

        ChangeTracker.Entries<AggregateRoot>()
            .ToList()
            .ForEach(e => e.Entity.ClearDomainEvents());

        if (outboxMessages.Any())
            OutboxMessages.AddRange(outboxMessages);
    }
}

public class OutboxMessage
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? Error { get; set; }
    public int RetryCount { get; set; }
}
