using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[15];
        int i;
        int contador = 1;

        for (i = 0; i < 15; i++)
        {
            Console.Write("Digite o " + contador + "° numero: ");
            vetor[i] = int.Parse(Console.ReadLine());

            contador++;
        }

        for (i = 0; i < 15; i++)
        {
            if (vetor[i] > 0)
            {
                System.Console.Write(vetor[i] + " ");
            }
        }
    }
}