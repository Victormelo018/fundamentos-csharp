using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class OperadoresRelacionais
{
    public static void Executar()
    {

        Console.WriteLine("=========Operadores Relacionais ====== \n");
        Console.WriteLine("Digite o primeiro número: ");

        int x = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        int y = Convert.ToInt32(Console.ReadLine());

        string result;

        //Operador de igualdade (==)
        if (x == y)
        {
            result = "x é igual a y ";
        }
        else
        {
            result = "x é diferente de y ";
        }

        Console.WriteLine("\nIgualdade (==): " + result);

        //Operador de Diferença (!=)

        if (x != y)
        {
            result = "x é diferente de y";

        }
        else
        {
            result = "x é igual a y ";
        }


        Console.WriteLine("\nDiferença (!=): " + result);

        // operador maior que (>)

        if (x > y)
        {
            result = "x é maior que y";

        }
        else
        {
            result = "x não é maior que y";
        }
        Console.WriteLine("\nMaior que  (>): " + result);

        //Operador Menor que (<)
        if ( x < y)
        {
            result = "x é menor que y";

        }

        else
        {
            result = "x não é maior que y";
        }

        Console.WriteLine("\nMenor que (<): " + result);

        // Maior ou igual (>=)

        if ( x >= y)
        {
            result = " x é maior ou igual a y ";


        }
        else
        {
            result = " x não é maior ou igual a y";

        }
        Console.WriteLine("\n maior ou igual que (>=): " + result);

        // menor igual que  (<=)

        if (x <= y)
        {
            result = " x é menor ou igual a y";

        }
        else
        {
            result = "x não é menor ou igual a y";
        }
        Console.WriteLine("\n Menor ou Igual (<=): " + result);
    }

}
