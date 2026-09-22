using FluentAssertions;
using ValueObjects.Domain.ValueObjects;
using Xunit;

namespace ValueObjects.Tests.ValueObjects;

public class CpfTests
{
    [Theory]
    [InlineData("11144477735")]
    [InlineData("111.444.777-35")]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    public void Create_ValidCpf_ShouldCreateInstance(string validCpf)
    {
        var cpf = Cpf.Create(validCpf);
        cpf.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null!)]
    public void Create_NullCpf_ThrowsException(string? nullCpf)
    {
        Action act = () => Cpf.Create(nullCpf!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Cannot be null*");
    }

    [Theory]
    // Dígitos repetidos
    [InlineData("00000000000")]
    [InlineData("111.111.111-11")]
    // Dígitos verificadores incorretos
    [InlineData("11144477700")]
    [InlineData("12345678900")]
    // Tamanho e caracteres inválidos
    [InlineData("123456789")]
    public void Create_InvalidCpf_ShouldThrowException(string? invalidCpf)
    {
        Action act = () => Cpf.Create(invalidCpf);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid*");
    }
}


