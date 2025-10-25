using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace numeromaisum
{
	public class numeromaisum
	{
		public static void Main(string[] args)
		{
			Console.Write("Digite seu número: \n");
			int num1 = Convert.ToInt32(Console.ReadLine());
			
			int num2 = num1 + 1;
			
			Console.WriteLine("Seu número agora é: " + num2);
		}
	}
}