namespace Domain.ValueObjects.Products;

public readonly record struct Money  //struct para evitar nulls y record para igualdad por valor, estructura por 2 elementos su valor y el tipo moneda
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (string.IsNullOrWhiteSpace(currency) || currency.Length is < 3 or > 3)
            throw new ArgumentException("Currency debe ser un código ISO de 3 letras", nameof(currency));
        Amount = decimal.Round(amount, 2);
        Currency = currency.ToUpperInvariant();
    }
    public static Money Zero(string currency) => new Money(0, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency) throw new InvalidOperationException("Currency debe ser igual");
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Multiply(int qty)
    {
        if (qty < 0) throw new ArgumentOutOfRangeException(nameof(qty));
        return new Money(Amount * qty, Currency);
    }

    public override string ToString() => $"{Currency} {Amount:N2}";
}