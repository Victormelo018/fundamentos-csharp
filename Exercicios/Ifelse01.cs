using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class Ifelse01
{

    public static void Executar()
    {


        Console.WriteLine("Digite um numero");
        
        int number1 = Convert.ToInt32(Console.ReadLine());

        int result = number1 % 2;

        if (result == 0)
        {
            Console.WriteLine("O numero é par ");
        }
        else
        {
            Console.WriteLine("o numero é impar");
        }

    }
}
