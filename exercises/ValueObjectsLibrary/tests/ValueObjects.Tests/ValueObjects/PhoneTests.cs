using FluentAssertions;
using ValueObjects.Domain.ValueObjects;
using Xunit;

namespace ValueObjects.Tests.ValueObjects;

public class PhoneTests
{

    [Theory]
    [InlineData("11987654321")]          // Celular sem formatação
    [InlineData("(11) 98765-4321")]      // Celular com formatação
    [InlineData("+55 (11) 98765-4321")]  // Celular com código internacional +55
    [InlineData("1938001122")]           // Fixo sem formatação
    [InlineData("(19) 3800-1122")]       // Fixo com formatação
    public void Create_ValidPhone_ShouldCreateInstanceAndSanitizeValue(string validPhone)
    {
        var phone = Phone.Create(validPhone);

        phone.Should().NotBeNull();
        phone.Value.Should().NotContain("(").And.NotContain(")").And.NotContain("-").And.NotContain(" ");
        phone.Value.Length.Should().BeOneOf(10, 11);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_NullOrEmptyPhone_ShouldThrowArgumentException(string? invalidPhone)
    {
        Action act = () => Phone.Create(invalidPhone!);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*cannot be null or empty*");
    }

    [Theory]
    [InlineData("123456")]               // Número muito curto
    [InlineData("1198765432100")]        // Número muito longo
    [InlineData("00987654321")]          // DDD inválido (iniciado em 00)
    [InlineData("11187654321")]          // Celular de 9 dígitos que não começa com 9
    [InlineData("11abcde1234")]          // Contém letras
    public void Create_InvalidPhoneFormat_ShouldThrowArgumentException(string invalidPhone)
    {
        Action act = () => Phone.Create(invalidPhone);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Invalid phone number format*");
    }

    [Fact]
    public void Equals_SamePhoneDifferentFormatting_ShouldBeEqual()
    {
        var phone1 = Phone.Create("(11) 98765-4321");
        var phone2 = Phone.Create("11987654321");

        phone1.Should().Be(phone2);
        (phone1 == phone2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentPhones_ShouldNotBeEqual()
    {
        var phone1 = Phone.Create("11987654321");
        var phone2 = Phone.Create("11987654322");

        phone1.Should().NotBe(phone2);
        (phone1 != phone2).Should().BeTrue();
    }
}
