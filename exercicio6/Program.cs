using System;

class Program
{
    static void Main()
    {
        double [] vet= new double[10];
        int i;
        int contador = 1;
        int contador1 = 1;
        double reajuste;

        for(i = 0; i < 10; i++)
        {
            Console.Write("Digite o valor do salario do " + contador + "° funcionario: ");
            vet[i] = double.Parse(Console.ReadLine()!);

            contador++;

        }
        
        for(i = 0; i < 10; i++)
        {
            reajuste = (vet[i] * 0.05) + vet[i];
            System.Console.WriteLine("O reajuste do salario do " + contador1 + "° funcionario é: " + reajuste);
            contador1++;
        }
    }
}