using FluentAssertions;
using ValueObjects.Domain.ValueObjects;
using Xunit;

namespace ValueObjects.Tests.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("usuario@dominio.com")]
    [InlineData("teste.sobrenome@empresa.com.br")]
    [InlineData("USER@DOMAIN.COM")]
    public void Create_ValidEmail_ReturnsEmailInstance(string validEmail)
    {
        var email = Email.Create(validEmail);

        email.Should().NotBeNull();
        email.Value.Should().Be(validEmail.Trim().ToLowerInvariant());
    }

    // --- Invalid Cases ---

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_NullOrEmptyEmail_ThrowsArgumentException(string? invalidEmail)
    {
        Action act = () => Email.Create(invalidEmail!);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*cannot be null*");
    }

    [Theory]
    [InlineData("email-invalido")]
    [InlineData("@dominio.com")]
    [InlineData("usuario@.com")]
    [InlineData("usuario@dominio")]
    public void Create_InvalidFormat_ThrowsArgumentException(string invalidEmail)
    {
        Action act = () => Email.Create(invalidEmail);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*invalid*");
    }
}
