using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculo_Area
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int lado, area;
            Console.WriteLine("Qual o Valor do lado d o Quadrado: ");
            lado = int.Parse(Console.ReadLine());
            area = lado * lado;
            Console.WriteLine("A Area Do Quadrado é "+area);
            Console.ReadKey();
        }
    }
}
