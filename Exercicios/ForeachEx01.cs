using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class ForeachEx01
{

    public static void executar()
    {
        // coleção listas
        List<int> numberList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, };

        foreach (int number in numberList) 
        {

            Console.WriteLine(number);

        }

    }

}
