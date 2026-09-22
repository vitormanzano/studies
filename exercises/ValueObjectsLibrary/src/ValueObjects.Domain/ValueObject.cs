namespace ValueObjects.Domain;

public abstract class ValueObject : IEquatable<ValueObject>
{
    public abstract IEnumerable<object> GetAtomicValues();

    public bool Equals(ValueObject? other)
    {
        return other is not null
            && other.GetType() == GetType()
            && ValuesAreEqual(other);
    }

    public override bool Equals(object? obj)
    {
        return obj is ValueObject other
            && obj.GetType() == GetType()
            && ValuesAreEqual(other);
    }

    public static bool operator ==(ValueObject? l, ValueObject? r) => l?.Equals(r) ?? r is null;
    public static bool operator !=(ValueObject? l, ValueObject? r) => !(l == r);

    public override int GetHashCode()
    {
        return GetAtomicValues()
            .Aggregate(
                    default(int),
                    HashCode.Combine);
    }

    private bool ValuesAreEqual(ValueObject other)
    {
        return GetAtomicValues().SequenceEqual(other.GetAtomicValues());
    }
}


