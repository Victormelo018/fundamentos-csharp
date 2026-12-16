using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class OperadoresLogicos
{

    public static void Executar()
    {

        Console.WriteLine("=========Operdores Lógicos==========");

        bool isLogged = true;
        bool hasAdminAcces = false;

        Console.WriteLine("\nInformações do Usuário");
        Console.WriteLine("Usuário logado" + isLogged);
        Console.WriteLine("Acesso ao painel de administrador: " + hasAdminAcces);



        // Operador Lógico E (&&)
        if (isLogged && hasAdminAcces )

         {
            Console.WriteLine("Acesso ao painel de ADmin");

 
            }
        else
        {
            Console.WriteLine("Acesso negado");

        }
        // Operador Lógico OU (||)

        if (isLogged || hasAdminAcces)
        {
            Console.WriteLine("o usuario tem acesso ao sistema concedido");
        }
        else
        {
            Console.WriteLine("acesso ao sitema negado");
        }

        // Operador Lógico de Negação (!)

        if (!isLogged )
        { 
            Console.WriteLine("Usuário não está logado");
        }

        else
        {
            Console.WriteLine("Usuário está logado");
        }

    }

}
