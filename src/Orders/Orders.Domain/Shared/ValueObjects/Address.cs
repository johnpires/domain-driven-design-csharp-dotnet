using Orders.Domain.Common;

namespace Orders.Domain.Shared.ValueObjects;

public class Address : ValueObject
{
    public string Street { get; }
    public string Number { get; }
    public string Complement { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }

    private Address() { Street = Number = Complement = City = State = ZipCode = string.Empty; }

    public Address(string street, string number, string city, string state, string zipCode, string complement = "")
    {
        if (string.IsNullOrWhiteSpace(street)) throw new DomainException("Rua é obrigatória.");
        if (string.IsNullOrWhiteSpace(city)) throw new DomainException("Cidade é obrigatória.");
        if (string.IsNullOrWhiteSpace(state) || state.Length != 2) throw new DomainException("Estado inválido (use a sigla com 2 letras).");
        if (string.IsNullOrWhiteSpace(zipCode)) throw new DomainException("CEP é obrigatório.");

        Street = street;
        Number = number ?? "S/N";
        Complement = complement ?? string.Empty;
        City = city;
        State = state.ToUpper();
        ZipCode = zipCode.Replace("-", "").Replace(" ", "");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return Number;
        yield return City;
        yield return State;
        yield return ZipCode;
    }

    public override string ToString() =>
        $"{Street}, {Number}{(string.IsNullOrEmpty(Complement) ? "" : $" - {Complement}")}, {City}/{State} - {ZipCode}";
}
