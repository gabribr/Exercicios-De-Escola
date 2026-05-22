using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nota1, nota2, nota3, nota4, total, maior;
            double media;
            maior = 0;
            Console.Write("Digite a Primeira Nota: ");
            nota1 = int.Parse(Console.ReadLine());
            Console.Write("Digite a Segunda Nota: ");
            nota2 = int.Parse(Console.ReadLine());
            Console.Write("Digite a Terceira Nota: ");
            nota3 = int.Parse(Console.ReadLine());
            Console.Write("Digite a Quarta Nota: ");
            nota4 = int.Parse(Console.ReadLine());

            total = nota1 + nota2 + nota3 + nota4;
            media = total / 4.0;
            if(nota1 > maior)
            {
                maior = nota1;
            }
            if (nota2 > maior)
                {
                    maior = nota2;
                }
                
                
            if (nota3 > maior)
                    {
                        maior = nota3;
                    }
                   
            if (nota4 > maior)
              {
                            maior = nota4;
                        }
                    
               

            Console.WriteLine("O total é "+total + "\n" +"A media é "+ media+ "\n"+"A maior Nota é "+maior);
            Console.ReadKey();
        }
    }
}
