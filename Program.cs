// Program.cs
using System;

// PARTE 1: DEFINIÇÃO DA CLASSE QUE REPRESENTA UMA CONTA BANCÁRIA
public class ContaBancaria
{
    // Propriedades da classe
    public string Titular { get; private set; }
    public decimal Saldo { get; private set; }

    // Construtor: é chamado quando um novo objeto ContaBancaria é criado
    public ContaBancaria(string titular, decimal saldoInicial)
    {
        Titular = titular;
        Saldo = saldoInicial;
    }

    // Método para depositar dinheiro
    public void Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
            Console.WriteLine($"Depósito de R${valor:F2} realizado com sucesso.");
        }
        else
        {
            Console.WriteLine("O valor do depósito deve ser positivo.");
        }
    }

    // Método para sacar dinheiro
    public void Sacar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("O valor do saque deve ser positivo.");
        }
        else if (valor > Saldo)
        {
            Console.WriteLine("Saldo insuficiente para este saque.");
        }
        else
        {
            Saldo -= valor;
            Console.WriteLine($"Saque de R${valor:F2} realizado com sucesso.");
        }
    }

    // Método para exibir o saldo
    public void ExibirSaldo()
    {
        // :F2 formata o decimal para ter 2 casas decimais (ex: 123.45)
        Console.WriteLine($"Saldo atual de {Titular}: R${Saldo:F2}");
    }
}

// PARTE 2: LÓGICA PRINCIPAL DA APLICAÇÃO
class Program
{
    static void Main(string[] args)
    {
        // Cria um novo objeto (instância) da classe ContaBancaria
        ContaBancaria minhaConta = new ContaBancaria("Guilherme", 1000.50m); // 'm' indica que é um valor decimal

        bool sair = false;
        while (!sair)
        {
            Console.WriteLine("\n--- Simulador de Caixa Eletrônico ---");
            Console.WriteLine("1. Verificar Saldo");
            Console.WriteLine("2. Depositar");
            Console.WriteLine("3. Sacar");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    minhaConta.ExibirSaldo();
                    break;
                case "2":
                    Console.Write("Digite o valor para depositar: ");
                    try
                    {
                        decimal valorDeposito = decimal.Parse(Console.ReadLine());
                        minhaConta.Depositar(valorDeposito);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Erro: Por favor, digite um número válido.");
                    }
                    break;
                case "3":
                    Console.Write("Digite o valor para sacar: ");
                     try
                    {
                        decimal valorSaque = decimal.Parse(Console.ReadLine());
                        minhaConta.Sacar(valorSaque);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Erro: Por favor, digite um número válido.");
                    }
                    break;
                case "4":
                    sair = true;
                    Console.WriteLine("Obrigado por usar nosso caixa eletrônico. Até logo!");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Por favor, tente novamente.");
                    break;
            }
        }
    }
}