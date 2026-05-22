using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex3Pag15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double peso, total;
            Console.Write("Qual o Peso da Sua refeição em Quilos: ");
            peso = double.Parse(Console.ReadLine());
            total = peso * 58.00;
            Console.Write("Total a Pagar é R$"+total.ToString("0.00"));
            Console.ReadKey();
        }
    }
}
