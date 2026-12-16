using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class OperadoresAtribuicao
{

    public static void Executar()
    {
        Console.WriteLine("--------Operdadore de Atribuição----");

        int x = 10;
        Console.WriteLine("O valor inicial da variavel de x: " + x);


        //Operador de Atribuição Simples (=)

        x = 20;

        Console.WriteLine("\nAtribuição Simples (=)");
        Console.WriteLine("Valor de x: " + x);


        //Atribuição Composta (incremento) (++)

        x++; //Equivale a x =x +1

        Console.WriteLine("\nAtribuição composta Incremento (++)");
        Console.WriteLine("Novo Valor de X: Com  (++) é " + x);


        //Atribuição Composta (+=)

        x += 10; // x = x + 10

        Console.WriteLine("\nAtribuição composta (+=)");
        Console.WriteLine("Novo Valor de X: é " + x);

        x -= 10; // x = x - 10

        Console.WriteLine("\nAtribuição composta (-=)");
        Console.WriteLine("Novo Valor de X: é " + x);

        x *= 10; // x = x * 10

        Console.WriteLine("\nAtribuição composta (*=)");
        Console.WriteLine("Novo Valor de X: é " + x);

        x /= 10; // x = x / 10

        Console.WriteLine("\nAtribuição composta (/=)");
        Console.WriteLine("Novo Valor de X: é " + x);
    }
}
