using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class ForEx01
{
    public static void Executar()
    {
        
            //Ex1:
            for (int i = 1; i <= 10; i++)
            {

                Console.WriteLine(i);

            }
            
        //Ex2:
        
        Console.WriteLine("======Tabuada====");
        Console.WriteLine("qual numero deseja saber a tabuada ?");
        int number = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= 10; i++)
        {
            int result = number * i;
            Console.WriteLine($"{number} * {i} é  = {result}");
        }
        
        //Ex3 :
        Console.WriteLine("=====Tabela de Multiplicação");

        for (int i = 1; i <= 10; i++) 
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.Write($"{i * j,6}");
            }
            Console.WriteLine();
        }
    }
}
