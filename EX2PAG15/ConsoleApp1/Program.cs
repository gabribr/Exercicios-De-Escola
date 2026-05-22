using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valorcliente, total,Plitro;
            Console.Write("Digite o Preço do Litro: ");
            Plitro = double.Parse(Console.ReadLine());
            Console.Write("Digite o Preço que o Cliente quer Colocar: ");
            valorcliente = double.Parse(Console.ReadLine());
            total = valorcliente / Plitro;
            Console.Write("O Preço Total é: "+total.ToString("0.00"));
            Console.ReadKey();
        }
    }
}
