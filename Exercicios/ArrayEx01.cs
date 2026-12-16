using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class ArrayEx01
{

    public static void executar()
    {

        string separador = "------------";

        string[] fruits = { "Maça", "Banana", "Caju", "Manga" };

      


        Console.WriteLine(fruits[1]);

        Console.WriteLine(separador);

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }


        Console.WriteLine(separador);

        Console.WriteLine("quantidade de indice: " + fruits.Length);

        Console.WriteLine("valor antes da alteração indice 1 : " + fruits[1]);


        fruits[1] = "Abacaxi";

        Console.WriteLine("valor depois da alteração  indice 1: " + fruits[1]);


        int[] numbers = new int[4];

        numbers[0] = 15;
        numbers[1] = 17;
        numbers[2] = 18;
        numbers[3] = 20;

        foreach(int number in numbers)
        {
            Console.WriteLine(number);
        }


    }

}
  