using HelloWorld.Teste;
using System.Diagnostics;

namespace HelloWorld;

class Program {
    static void Main() {
        Nome();
        Contas();
        ContadorCaracteres();
        VerificaPlaca();
    }

    private static void Nome()
    {
        Console.WriteLine("Digite seu nome:");
        string? nome = Console.ReadLine();
        Console.WriteLine($"Olá, {nome}");
        Console.WriteLine();


        Console.WriteLine("Digite o seu sobrenome");
        string? sobrenome = Console.ReadLine();
        Console.WriteLine($"{nome} {sobrenome}");
        Console.WriteLine();
    }

    private static void Contas()
    {
        double valor1 = 2;
        double valor2 = 3;

        var soma = valor1 + valor2;

        var subtracao = valor1 - valor2;

        var multiplicacao = valor1 * valor2;

        var divisao = valor1 / valor2;

        var media = (valor1 + valor2) / 2;

        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Subtração: {subtracao}");
        Console.WriteLine($"Multiplicação: {multiplicacao}");
        Console.WriteLine($"Divisão: {divisao}");
        Console.WriteLine($"Média: {media}");

        Console.ReadKey();
    }

    private static void ContadorCaracteres()
    {
        string? frase;
        do
        {
            Console.WriteLine("Digite uma frase");
            frase = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(frase));

        int quantidadeCaracteres = frase.ToString().Trim().Length;

        Console.WriteLine($"A frase tem {quantidadeCaracteres} caracteres");

        Console.ReadKey();
    }

    private static void VerificaPlaca()
    {
        bool placaValida = true;

        Console.WriteLine("Digite a placa do veículo");
        string? placa = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(placa) || placa.Length != 7)
        {
            placaValida = false;
            return;
        }

        if (placa.Length == 7)
        {
            for (int i = 0; i < 3; i++)
            {
                if (!char.IsLetter(placa[i]))
                {
                    placaValida = false;
                    break;
                }
            }

            for (int i = 3; i < 7; i++)
            {
                if (!char.IsDigit(placa[i]))
                {
                    placaValida = false;
                    break;
                }
            }
        }

        Console.WriteLine(placaValida ? "Verdadeiro" : "Falso");
        Console.ReadKey();
    }
}