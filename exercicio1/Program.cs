using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[10];
        int soma = 0;
        int contador = 1;
        int i;

        for(i = 0; i <10; i++)
        {
            Console.Write("Digite o " + contador + "° numero: ");
            vetor[i] = int.Parse(Console.ReadLine());

            soma += vetor[i];
            contador++;
        }

        System.Console.WriteLine("A soma dos 10 numeros é: " +soma);
    }
}