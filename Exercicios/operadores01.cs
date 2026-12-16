using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class operadores01
{
    public static void Executar() 
    
    {

        Console.WriteLine("Digite um valor para as operaçoes aritmeticas: ");


        int number1 = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine("Digite outro valor para as operaçoes aritmeticas: ");

        int number2 = Convert.ToInt16(Console.ReadLine());

        int soma = number1 + number2;

        int subtracao = number1 - number2;

        int multiplicacao = number1 + number2;

        int divisao = number1 + number2;

        int module = number1 % number2;

        Console.WriteLine("o valor da soma é : " + soma);
        Console.WriteLine("o valor da subtracao é : " + subtracao);
        Console.WriteLine("o valor da multiplicacao é : " + multiplicacao);
        Console.WriteLine("o valor da divisao é : " + divisao);
        Console.WriteLine("o resto da divisao é : " + module);

    }

}
