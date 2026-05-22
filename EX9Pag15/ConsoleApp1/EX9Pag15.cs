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
            int ano_nasc, ano_atual,idade_aprox;
            Console.Write("Digite Seu Ano de Nascimento: ");
            ano_nasc = int.Parse(Console.ReadLine());
            Console.Write("Digite Seu Ano Atual: ");
            ano_atual = int.Parse(Console.ReadLine());
            idade_aprox = ano_atual - ano_nasc;
            Console.WriteLine("Sua Idade Aproximada é "+idade_aprox);
            Console.ReadKey();

        }
    }
}
