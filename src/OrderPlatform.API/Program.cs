using Microsoft.EntityFrameworkCore;
using OrderPlatform.API.Middleware;
using Orders.Application.Orders.Commands.PlaceOrder;
using Orders.Domain.Orders;
using Orders.Infrastructure.Persistence;
using Orders.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Order Platform API (DDD)", Version = "v1" });
});

// DbContext — usa SQLite por padrão para facilitar o desenvolvimento
builder.Services.AddDbContext<OrdersDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Orders")
        ?? "Data Source=orders.db";

    if (connectionString.Contains("DataSource") || connectionString.Contains("Data Source"))
        options.UseSqlite(connectionString);
    else
        options.UseSqlServer(connectionString);
});

// Repositories e Unit of Work
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<OrdersDbContext>());

// Application Handlers
builder.Services.AddScoped<PlaceOrderCommandHandler>();

var app = builder.Build();

// Criar tabelas automaticamente em desenvolvimento
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    dbContext.Database.EnsureCreated();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program { }
