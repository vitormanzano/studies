namespace ValueObjects.Domain.ValueObjects;

public sealed class Money : ValueObject
{
    private const decimal MinimalAmount = 0m;
    private static readonly HashSet<string> AllowedCurrencies = new(StringComparer.OrdinalIgnoreCase)
    {
        "USD",
        "ARS"
    };

    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Create(decimal amount)
    {
        if (!Validate(amount))
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        return new Money(amount);
    }

    public Money Add(decimal amount)
    {
        if (!Validate(amount))
            throw new ArgumentException("Amount to add must be greater than zero", nameof(amount));

        return new Money(Amount + amount);
    }

    public decimal Convert(string targetCurrency, decimal exchangeRate)
    {
        if (exchangeRate <= 0)
            throw new ArgumentException("ExchangeRate must be greater than zero", nameof(exchangeRate));

        if (string.IsNullOrWhiteSpace(targetCurrency) || !AllowedCurrencies.Contains(targetCurrency))
            throw new ArgumentException($"Unsupported currency: {targetCurrency}", nameof(targetCurrency));

        return Amount / exchangeRate;
    }

    private static bool Validate(decimal amount)
    {
        return amount > MinimalAmount;
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Amount;
    }
}
