using System;

class Program
{
    static void Main()
    {
        int[] vetor1 = new int [10];
        int[] vetor2 = new int[10];
        int[] vetor3 = new int[10];

        int i;
        int contador1 = 1;
        int contador2 = 1;

        System.Console.WriteLine("          SOMA DE VETORES");
        System.Console.WriteLine("===================================");
        System.Console.WriteLine("          VETOR 1");
        for(i = 0; i < 10; i++)
        {
            Console.Write("Digite o " + contador1 + "° valor do 1° vetor: ");
            vetor1[i] = int.Parse(Console.ReadLine());

            contador1++;
        }

        System.Console.WriteLine("=================================================");
        System.Console.WriteLine("          VETOR 2");

        for(i = 0; i < 10; i++)
        {
            Console.Write("Digite o " + contador2 + "° valor do 2° vetor: ");
            vetor2[i] = int.Parse(Console.ReadLine());

            contador2++;
        }

        System.Console.WriteLine("================================================");

        for(i = 0; i < 10; i++)
        {
            vetor3[i] = vetor1[i] + vetor2[i];
        }

        System.Console.WriteLine("          Soma dos vetor");
        System.Console.WriteLine("=========================================");
        for(i = 0; i < 10; i++)
        {
            Console.WriteLine(vetor3[i]);
        }

    }
}