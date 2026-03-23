using System;

class Program
{
    static void Main()
    {
        int[] vet = new int[10];
        int i;
        int contador = 1;

        for (i = 0; i < 10; i++)
        {
            Console.Write("Digite o " + contador + "° número: ");
            vet[i] = int.Parse(Console.ReadLine()!);
            contador++;
        }

        Console.WriteLine("Vetor original: ");
        for (i = 0; i < 10; i++)
        {
            Console.Write(vet[i] + " ");
        }

        for (i = 0; i < 5; i++)
        {
            int temp = vet[i];
            vet[i] = vet[9 - i];
            vet[9 - i] = temp;
        }

        Console.WriteLine(" ");
        Console.WriteLine("Vetor invertido: ");
        for (i = 0; i < 10; i++)
        {
            Console.Write(vet[i] + " ");
        }
    }
}