using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios
{
    public class Switch
    {

        public static void Executar()
        {

            int dia = 0;

            Console.WriteLine("Digite o dia da semana de 1 a 7");

            dia = Convert.ToInt32( Console.ReadLine());

            switch (dia)
            {

                case 1:
                    Console.WriteLine(" o dia da semana é Domingo ");
                    break;


                case 2:
                    Console.WriteLine(" o dia da semana é Segunda");
                    break;

                case 3:
                    Console.WriteLine("o dia da semana é Terça");
                    break;

                case 4:
                    Console.WriteLine("o dia da semana é Quarta");
                    break;

                case 5:
                    Console.WriteLine(" o dia da semana é Quinta");
                    break;

                case 6:
                    Console.WriteLine(" o dia da semana é Sexta");
                    break;

                case 7:
                    Console.WriteLine(" o dia da semana é Sabado");
                    break;

                    default: 
                    Console.WriteLine("Numero inválido");
                    break;
            }



        }

    }
}
