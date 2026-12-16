using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Exercicios;

public class JogodeDados
{

    public static void Executar() 
    {

        Random dice = new Random();
        


        int roll1 = dice.Next(1, 7);

        int roll2 = dice.Next(1, 7);

        int roll3 = dice.Next(1, 7);

        int total = roll1 + roll2 + roll3;

        Console.WriteLine("total das somas dos dados é " + total);

    }

}
