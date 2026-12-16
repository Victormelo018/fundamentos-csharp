using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class ListEx01
{

   

    public static void Executar()
    {

        string separador = "---------------";

        //1. Declaração com inicialização de valores
        List<String> frutas = new List<String>()
        {
            "Manga",
            "Abacate",
            "Pera"
        };

        //2. Acessar os valores 

        Console.WriteLine(frutas[2]);

        Console.WriteLine(separador);

        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }
        Console.WriteLine(separador);
        //3. Adicionar elementos
        frutas.Add("Kiwi");
        frutas.Add("Laranja");


        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }

        Console.WriteLine(separador);

        //4. Remover Elementos
        frutas.Remove("Kiwi");

        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }

        Console.WriteLine(separador);

        //5. Contagem de Elementos 
        Console.WriteLine("Quantidade de Frutas : " + frutas.Count);


        //6. Modificar um Elemento

        frutas[2] = "Maracuja";


        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }

        //7. limpar a lista

        frutas.Clear();
        Console.WriteLine(separador);

        foreach (string fruta in frutas)
        {
            Console.WriteLine(fruta);
        }

        //8.Declarar sem inicializar

        List<int> numbers = new List<int>();

        numbers.Add(1);
        numbers.Add(2);
        numbers.Add(3);


        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }

}
