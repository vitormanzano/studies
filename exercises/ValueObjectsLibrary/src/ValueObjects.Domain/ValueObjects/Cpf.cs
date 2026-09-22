namespace ValueObjects.Domain.ValueObjects;

public sealed class Cpf : ValueObject
{
    private const int DefaultLength = 11;
    public string Value { get; }

    private Cpf(string value)
    {
        Value = value;
    }

    public static Cpf Create(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("Cpf Cannot be null.", nameof(cpf));

        var cleanCpf = cpf.Trim().Replace(".", "").Replace("-", "");

        if (!Validate(cleanCpf))
            throw new ArgumentException("Invalid Cpf.", nameof(cpf));

        return new Cpf(cleanCpf);
    }

    private static bool Validate(string cpf)
    {
        if (cpf.Length != DefaultLength)
            return false;

        return IsCpf(cpf);
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }

    private static bool IsCpf(string cpf)
    {
        if (cpf.Distinct().Count() == 1) return false;

        int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        cpf = cpf.Trim().Replace(".", "").Replace("-", "");
        if (cpf.Length != 11)
            return false;

        for (int j = 0; j < 10; j++)
            if (j.ToString().PadLeft(11, char.Parse(j.ToString())) == cpf)
                return false;

        string tempCpf = cpf.Substring(0, 9);
        int soma = 0;

        for (int i = 0; i < 9; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

        int resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        string digito = resto.ToString();
        tempCpf = tempCpf + digito;
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

        resto = soma % 11;
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = digito + resto.ToString();

        return cpf.EndsWith(digito);
    }
}
