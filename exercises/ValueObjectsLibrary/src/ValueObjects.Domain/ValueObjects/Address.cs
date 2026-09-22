using System.Text.RegularExpressions;

namespace ValueObjects.Domain.ValueObjects;

public sealed partial class Address : ValueObject
{
    private const int ZipCodeLength = 8;

    private static readonly HashSet<string> ValidBrazilianStates = new(StringComparer.OrdinalIgnoreCase)
    {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
        "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
        "RS", "RO", "RR", "SC", "SP", "SE", "TO"
    };

    [GeneratedRegex(@"^\d{8}$")]
    private static partial Regex ZipCodeRegex();

    public string Street { get; }
    public string Number { get; }
    public string? Complement { get; }
    public string Neighborhood { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }

    private Address(
        string street,
        string number,
        string? complement,
        string neighborhood,
        string city,
        string state,
        string zipCode)
    {
        Street = street;
        Number = number;
        Complement = complement;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode;
    }

    public static Address Create(
        string street,
        string number,
        string? complement,
        string neighborhood,
        string city,
        string state,
        string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be null or empty.", nameof(street));

        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Number cannot be null or empty.", nameof(number));

        if (string.IsNullOrWhiteSpace(neighborhood))
            throw new ArgumentException("Neighborhood cannot be null or empty.", nameof(neighborhood));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty.", nameof(city));

        var cleanState = state?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(cleanState) || !ValidBrazilianStates.Contains(cleanState))
            throw new ArgumentException($"Invalid Brazilian state (UF): {state}", nameof(state));

        var cleanZipCode = CleanZipCode(zipCode);
        if (!ZipCodeRegex().IsMatch(cleanZipCode))
            throw new ArgumentException("Invalid ZipCode format.", nameof(zipCode));

        return new Address(
            street.Trim(),
            number.Trim(),
            complement?.Trim(),
            neighborhood.Trim(),
            city.Trim(),
            cleanState,
            cleanZipCode);
    }

    private static string CleanZipCode(string rawZipCode)
    {
        if (string.IsNullOrWhiteSpace(rawZipCode))
            return string.Empty;

        return rawZipCode.Trim().Replace("-", "").Replace(" ", "");
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Street;
        yield return Number;
        yield return Complement ?? string.Empty;
        yield return Neighborhood;
        yield return City;
        yield return State;
        yield return ZipCode;
    }
}
