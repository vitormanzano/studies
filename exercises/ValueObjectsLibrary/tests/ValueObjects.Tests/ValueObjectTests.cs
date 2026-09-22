using FluentAssertions;
using ValueObjects.Domain;
using Xunit;

namespace ValueObjects.Tests;

public class ValueObjectTests
{
    private class FakeValueObject : ValueObject
    {
        public int Value { get; init; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }

    private class AnotherFakeValueObject : ValueObject
    {
        public int Value { get; init; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }

    // --- Valid Cases / Success --- 

    [Fact]
    public void Equals_DifferentReferenceSameValue_ReturnsTrue()
    {
        var vo1 = new FakeValueObject() { Value = 1 };
        var vo2 = new FakeValueObject() { Value = 1 };

        vo1.Equals(vo2).Should().BeTrue();
    }

    [Fact]
    public void EqualityOperator_BothNull_ReturnsTrue()
    {
        var vo1 = new FakeValueObject() { Value = 1 };
        var vo2 = new FakeValueObject() { Value = 1 };

        (vo1 == vo2).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_SameValue_ReturnsSameHashCode()
    {
        var vo1 = new FakeValueObject { Value = 1 };
        var vo2 = new FakeValueObject { Value = 1 };

        vo1.GetHashCode().Should().Be(vo2.GetHashCode());
    }

    [Fact]
    public void GetAtomicValues_ValidValue_ReturnsEnumerableWithValue()
    {
        var vo1 = new FakeValueObject { Value = 1 };
        var vo2 = new FakeValueObject { Value = 1 };

        vo1.GetAtomicValues().Should().ContainSingle().Which.Should().Be(1);
    }

    // --- Invalid Cases / Failures ---

    [Fact]
    public void Equals_DifferentValue_ReturnsFalse()
    {
        var vo1 = new FakeValueObject { Value = 1 };
        var vo2 = new FakeValueObject { Value = 2 };

        vo1.Equals(vo2).Should().BeFalse();
    }

    [Fact]
    public void Equals_ComparedToNull_ReturnsFalse()
    {
        var vo = new FakeValueObject { Value = 1 };

        vo.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void Equals_DifferentTypeSameValue_ReturnsFalse()
    {

        var vo1 = new FakeValueObject { Value = 1 };
        var vo2 = new AnotherFakeValueObject { Value = 1 };

        vo1.Equals(vo2).Should().BeFalse();
    }
}
