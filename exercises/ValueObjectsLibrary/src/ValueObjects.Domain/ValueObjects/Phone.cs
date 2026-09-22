using System.Text.RegularExpressions;

namespace ValueObjects.Domain.ValueObjects;

public sealed partial class Phone : ValueObject
{
    private const int MinLength = 10;
    private const int MaxLength = 11;

    [GeneratedRegex(@"^[1-9]{2}(?:[2-5]\d{7}|9\d{8})$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"[^\d]")]
    private static partial Regex NonDigitsRegex();

    public string Value { get; }

    private Phone(string value)
    {
        Value = value;
    }

    public static Phone Create(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone number cannot be null or empty.", nameof(phone));

        var cleanPhone = CleanInput(phone);

        if (!Validate(cleanPhone))
            throw new ArgumentException("Invalid phone number format.", nameof(phone));

        return new Phone(cleanPhone);
    }

    private static bool Validate(string phone)
    {
        if (phone.Length < MinLength || phone.Length > MaxLength)
            return false;

        return PhoneRegex().IsMatch(phone);
    }

    private static string CleanInput(string rawPhone)
    {
        var digitsOnly = NonDigitsRegex().Replace(rawPhone, "");

        if ((digitsOnly.Length == 12 || digitsOnly.Length == 13) && digitsOnly.StartsWith("55"))
            return digitsOnly[2..];

        return digitsOnly;
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }
}
