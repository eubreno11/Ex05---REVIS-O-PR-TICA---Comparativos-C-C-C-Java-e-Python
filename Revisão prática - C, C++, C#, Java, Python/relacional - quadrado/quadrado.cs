using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

	class quadrado
	{
		static void Main()
		{
			Console.Write("Digite um número inteiro: ");
			int numero = Convert.ToInt32(Console.ReadLine());
			
			int quadrado = numero * numero;
			
			Console.WriteLine("\nO quadrado do seu número é " + quadrado);
		}
	}