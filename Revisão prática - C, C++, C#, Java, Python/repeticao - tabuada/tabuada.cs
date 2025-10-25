using System;

namespace Tabuada
{
    class Program
    {
        static void Main(string[] args)
        {
            // Solicita ao usuário o número da tabuada
            Console.Write("Digite o número da tabuada desejada: \n");
            
            // Lê a entrada e converte para um número inteiro
            int numero = int.Parse(Console.ReadLine());
            
            // Loop para multiplicar o número de 1 a 10
            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                
                // Exibe o resultado na tela
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }
        }
    }
}