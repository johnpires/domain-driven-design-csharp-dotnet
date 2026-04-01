using Orders.Domain.Common;

namespace Orders.Domain.Shared.ValueObjects;

public class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    public static Money Zero => new(0, "BRL");

    private Money() { Amount = 0; Currency = "BRL"; }

    public Money(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
            throw new DomainException("Valor monetário não pode ser negativo.");
        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Moeda é obrigatória.");

        Amount = Math.Round(amount, 2);
        Currency = currency.ToUpper();
    }

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException($"Não é possível somar valores em moedas diferentes: {Currency} e {other.Currency}.");
        return new Money(Amount + other.Amount, Currency);
    }

    public static Money operator +(Money left, Money right) => left.Add(right);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Currency} {Amount:F2}";
}
