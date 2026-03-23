using System;

class Program
{
    static void Main()
    {
        int[] vet = new int[20];
        int i;
        int contador = 1;
        int contadorPar = 0;
        int contadorImpar = 0;
        int contadorM50 = 1;
        int contadorM7 = 1;


        for (i = 0; i < 20; i++)
        {
            Console.Write("Digite o " + contador + "° numero: ");
            vet[i] = int.Parse(Console.ReadLine()!);

            contador++;
        }

        System.Console.WriteLine("================================================");
        
        for (i = 0; i < 20; i++)
        {
            if(vet[i] % 2 == 0)
            {
                contadorPar++;
            }

            else
            {
                contadorImpar++;
            }
            
            if (vet[i] > 50)
            {
                contadorM50++;
            }

            else if (vet[i] < 7)
            {
                contadorM7++;
            }
        }
                System.Console.WriteLine("A quantidade de numeros Pares são: " + contadorPar);
                System.Console.WriteLine("A quantidade de numeros Impares são: " + contadorImpar);
                System.Console.WriteLine("Os numero maiores que 50 são: " +contadorM50);
                System.Console.WriteLine("Os numero menores que 7 são: " +contadorM7);
    }
}
