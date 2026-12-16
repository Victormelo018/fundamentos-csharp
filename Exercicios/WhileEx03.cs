using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicios;

public class WhileEx03
{
    public static void Executar()
    {

        int numero = 1;
            while (numero < 31)
        {
            
           if (numero % 2 == 0)
        { Console.WriteLine(numero);
           
        }
            numero = numero + 1;
        }

    }

}
