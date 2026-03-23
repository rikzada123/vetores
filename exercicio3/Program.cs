using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[8];
        int i, outroValor;
        int contador = 1;
        int posicao = -1;

        for (i = 0; i < 8; i++)
        {
            Console.Write("Digite o " + contador + "° numero: ");
            vetor[i] = int.Parse(Console.ReadLine());

            contador++;


        }

        Console.Write("Digite um valor para descobrir se ele está entre os 8: ");
        outroValor = int.Parse(Console.ReadLine());

        for (i = 0; i < 8; i++)
        {
            if (outroValor == vetor[i])
            {
                posicao = i;
                break;
            }
        }

        if (posicao != -1)
        {
            System.Console.WriteLine("Valor encontrado na posição: " + (posicao +1));
        }

        else
        {
            System.Console.WriteLine("Valor não encontrado!");
        }
    }
}