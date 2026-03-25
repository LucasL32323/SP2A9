using System;

public class Cliente
{
    public string Nome { get; set; }
    public decimal Compra { get; set; }

    public virtual decimal Pagar_Imposto()
    {
        return Compra * 0.10m;
    }

    public decimal TotalAPagar()
    {
        return Compra + Pagar_Imposto();
    }
}

public class Pessoa_Fisica : Cliente
{
}

public class Pessoa_Juridica : Cliente
{
    public override decimal Pagar_Imposto()
    {
        return Compra * 0.20m;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite o nome do cliente:");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite o tipo de cliente (F para Física, J para Jurídica):");
        string tipo = Console.ReadLine().ToUpper();

        Console.WriteLine("Digite o valor da compra:");
        decimal valor;
        while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < 0)
        {
            Console.WriteLine("Valor inválido. Digite um número positivo:");
        }

        Cliente cliente;
        if (tipo == "F")
            cliente = new Pessoa_Fisica { Nome = nome, Compra = valor };
        else
            cliente = new Pessoa_Juridica { Nome = nome, Compra = valor };

        decimal imposto = cliente.Pagar_Imposto();
        decimal total = cliente.TotalAPagar();

        Console.WriteLine($"\nCliente: {cliente.Nome}");
        Console.WriteLine($"Compra: R$ {cliente.Compra:F2}");
        Console.WriteLine($"Imposto: R$ {imposto:F2}");
        Console.WriteLine($"Total a pagar: R$ {total:F2}");
    }
}