using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex8Pag15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m1, m5, m10, m25, m50, r1;
            double total;
            Console.Write("Digite a quantidade de Moedas de 1 centavo: ");
            m1 = int.Parse(Console.ReadLine());
            Console.Write("Digite a quantidade de Moedas de 5 centavos: ");
            m5 = int.Parse(Console.ReadLine());
            Console.Write("Digite a quantidade de Moedas de 10 centavos: ");
            m10 = int.Parse(Console.ReadLine());
            Console.Write("Digite a quantidade de Moedas de 25 centavos: ");
            m25 = int.Parse(Console.ReadLine());
            Console.Write("Digite a quantidade de Moedas de 50 centavos: ");
            m50 = int.Parse(Console.ReadLine());
            Console.Write("Digite a quantidade de Moedas de 1 Real: ");
            r1 = int.Parse(Console.ReadLine());
            total = (m1 * 0.01) + (m5 * 0.05) + (m10 * 0.1) + (m25 * 0.25) + (m50 * 0.5) + (r1 * 1);

            Console.WriteLine("A Quantidade de Moedas de 1 centavo é " + m1) ;
            Console.WriteLine("A Quantidade de Moedas de 5 centavos é " + m5);
            Console.WriteLine("A Quantidade de Moedas de 10 centavos é " + m10);
            Console.WriteLine("A Quantidade de Moedas de 25 centavos é " + m25);
            Console.WriteLine("A Quantidade de Moedas de 50 centavos é " + m50);
            Console.WriteLine("A Quantidade de Moedas de 1 Real é " + r1);
            Console.WriteLine("A O total é R$" + total.ToString("0.00"));
            Console.ReadKey();

        }
    }
}
