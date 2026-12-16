using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class inputandoutput01
{
    public static void Executar()
    {
        Console.WriteLine("--------------------");

        Console.WriteLine("Digite seu nome : ");
        String name = Console.ReadLine();

        Console.WriteLine("Qual a sua idade nenem : ");
        int age = Convert.ToInt32(Console.ReadLine());


        Console.WriteLine("o nome dele(a) é " + name + " e ele(a) tem " + age + " anos de idade");


    }
}

