using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex7Pag15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Cpequenas, Cmedias, Cgrandes;
            double total;
            Console.Write("Quantidade de Camisas Pequenas: ");
            Cpequenas = int.Parse(Console.ReadLine());
            Console.Write("Quantidade de Camisas Medias: ");
            Cmedias = int.Parse(Console.ReadLine());
            Console.Write("Quantidade de Camisas Grandes: ");
            Cgrandes= int.Parse(Console.ReadLine());
            total = (Cpequenas * 12.0) + (Cmedias * 16.0) + (Cgrandes * 22.0);
            Console.WriteLine("o total da venda é R$" + total.ToString("0.00"));
            Console.ReadKey();
        }
    }
}
