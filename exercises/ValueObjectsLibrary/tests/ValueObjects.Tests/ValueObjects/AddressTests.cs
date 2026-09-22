using FluentAssertions;
using ValueObjects.Domain.ValueObjects;
using Xunit;

namespace ValueObjects.Tests.ValueObjects;

public class AddressTests
{
    [Theory]
    [InlineData("Rua Augusta", "100", "Apto 12", "Consolação", "São Paulo", "SP", "01305-000")]
    [InlineData("Av. Paulista", "1000", null, "Bela Vista", "São Paulo", "sp", "01310100")]
    [InlineData("Rua das Flores", "S/N", "Casa 1", "Centro", "Campinas", "SP", "13010-000")]
    public void Create_ValidAddress_ShouldCreateInstanceAndSanitizeValues(
        string street,
        string number,
        string? complement,
        string neighborhood,
        string city,
        string state,
        string zipCode)
    {
        var address = Address.Create(street, number, complement, neighborhood, city, state, zipCode);

        address.Should().NotBeNull();
        address.Street.Should().Be(street.Trim());
        address.Number.Should().Be(number.Trim());
        address.Neighborhood.Should().Be(neighborhood.Trim());
        address.City.Should().Be(city.Trim());
        address.State.Should().Be(state.Trim().ToUpperInvariant());
        address.ZipCode.Should().NotContain("-").And.NotContain(" ");
        address.ZipCode.Length.Should().Be(8);
    }

    [Theory]
    [InlineData("", "100", "Centro", "São Paulo", "SP", "01310000", "*Street*")]
    [InlineData("   ", "100", "Centro", "São Paulo", "SP", "01310000", "*Street*")]
    [InlineData(null, "100", "Centro", "São Paulo", "SP", "01310000", "*Street*")]
    [InlineData("Rua A", "", "Centro", "São Paulo", "SP", "01310000", "*Number*")]
    [InlineData("Rua A", "100", "", "São Paulo", "SP", "01310000", "*Neighborhood*")]
    [InlineData("Rua A", "100", "Centro", "", "SP", "01310000", "*City*")]
    public void Create_NullOrEmptyRequiredFields_ThrowsArgumentException(
        string? street,
        string? number,
        string? neighborhood,
        string? city,
        string state,
        string zipCode,
        string expectedErrorField)
    {
        Action act = () => Address.Create(street!, number!, null, neighborhood!, city!, state, zipCode);

        act.Should().Throw<ArgumentException>()
           .WithMessage(expectedErrorField);
    }

    [Theory]
    [InlineData("ZZ")]
    [InlineData("XX")]
    [InlineData("SPO")]
    [InlineData("")]
    [InlineData(null)]
    public void Create_InvalidState_ThrowsArgumentException(string? invalidState)
    {
        Action act = () => Address.Create("Rua A", "100", null, "Centro", "São Paulo", invalidState!, "01310000");

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Invalid Brazilian state*");
    }

    [Theory]
    [InlineData("1234567")]      // 7 dígitos
    [InlineData("123456789")]    // 9 dígitos
    [InlineData("01310-00A")]    // Com letra
    [InlineData("")]             // Vazio
    public void Create_InvalidZipCodeFormat_ThrowsArgumentException(string invalidZipCode)
    {
        Action act = () => Address.Create("Rua A", "100", null, "Centro", "São Paulo", "SP", invalidZipCode);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Invalid ZipCode format*");
    }

    [Fact]
    public void Equals_SameAddressDifferentFormatting_ShouldBeEqual()
    {
        var address1 = Address.Create("Rua A ", " 100", "Apto 1", "Centro ", "São Paulo", "sp", "01310-000");
        var address2 = Address.Create("Rua A", "100", "Apto 1", "Centro", "São Paulo", "SP", "01310000");

        address1.Should().Be(address2);
        (address1 == address2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentAddresses_ShouldNotBeEqual()
    {
        var address1 = Address.Create("Rua A", "100", null, "Centro", "São Paulo", "SP", "01310000");
        var address2 = Address.Create("Rua B", "100", null, "Centro", "São Paulo", "SP", "01310000");

        address1.Should().NotBe(address2);
        (address1 != address2).Should().BeTrue();
    }
}
