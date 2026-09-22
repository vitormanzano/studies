using System.Text.RegularExpressions;

namespace ValueObjects.Domain.ValueObjects;

public sealed partial class Email : ValueObject
{
    private const int MaxLength = 254;
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null!", nameof(email));

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (!Validate(normalizedEmail))
            throw new ArgumentException("Invalid email!");

        return new Email(normalizedEmail);
    }

    private static bool Validate(string email)
    {

        if (email.Length > MaxLength)
            return false;

        return EmailRegex().IsMatch(email);
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }
}


