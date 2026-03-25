using Xunit;

public class ClienteTests
{
    [Fact]
    public void PessoaFisica_CalculoImpostoPadrao()
    {
        var cliente = new Pessoa_Fisica { Compra = 2500m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(250m, imposto);
        Assert.Equal(2750m, total);
    }

    [Fact]
    public void PessoaJuridica_CalculoImpostoPadrao()
    {
        var cliente = new Pessoa_Juridica { Compra = 35000m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(7000m, imposto);
        Assert.Equal(42000m, total);
    }

    [Fact]
    public void PessoaFisica_CompraZero()
    {
        var cliente = new Pessoa_Fisica { Compra = 0m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(0m, imposto);
        Assert.Equal(0m, total);
    }

    [Fact]
    public void PessoaJuridica_CompraZero()
    {
        var cliente = new Pessoa_Juridica { Compra = 0m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(0m, imposto);
        Assert.Equal(0m, total);
    }

    [Fact]
    public void PessoaFisica_ValoresFracionados()
    {
        var cliente = new Pessoa_Fisica { Compra = 100.50m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(10.05m, imposto);
        Assert.Equal(110.55m, total);
    }

    [Fact]
    public void PessoaJuridica_ValoresFracionados()
    {
        var cliente = new Pessoa_Juridica { Compra = 100.50m };
        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Assert.Equal(20.10m, imposto);
        Assert.Equal(120.60m, total);
    }
}