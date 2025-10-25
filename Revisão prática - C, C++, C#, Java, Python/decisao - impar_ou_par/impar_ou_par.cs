using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace impar_ou_par
{
	public class impar_ou_par
	{
		public static void Main(string[] args)
		{
			Console.Write("Digite um número inteiro: ");
			int numero = Convert.ToInt32(Console.ReadLine());
			
			if (numero % 2 == 0) {
			  Console.WriteLine("\nSeu número é par.");
			}
			
			else if (numero % 2 == 1){
			  Console.WriteLine("\nSeu número é ímpar.");
			}
		}
	}
}