using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicios;

public class WhileEx06
{

    public static void Executar()
    {

        //Solicitando o nome do usuário
        Console.WriteLine("-------LOGIN--------");
        Console.WriteLine("Digite seu nome: ");
        string name = Console.ReadLine();


        // Solicitando idade do usuário
        Console.WriteLine("Digite sua idade: ");

        int age = Convert.ToInt32(Console.ReadLine());


        Console.WriteLine("Nome do Usuário : " + name);

        Console.WriteLine("Idade do Usuário : " + age);

        
    }
}
