using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios
{
    public class CalculadoraSimples
    {
        public static void Executar()
        {

            bool varContinue = true;

            while (varContinue)
            {



                Console.WriteLine("======== Calculadora Simples====== \n");
                Console.WriteLine("Digite o primeiro numero: ");
                double num1 = Convert.ToDouble(Console.ReadLine());


                Console.WriteLine("Digite o segundo numero: ");
                double num2 = Convert.ToDouble(Console.ReadLine());


                Console.WriteLine("\n Escolha uma operação: \n");
                Console.WriteLine("1. Adição (+)");
                Console.WriteLine("2. Subtração (-)");
                Console.WriteLine("3. Multiplicação (*)");
                Console.WriteLine("4. Divisão (/)");
                Console.WriteLine(" Digite o número da operação desejada: ");

                int operacao = Convert.ToInt32(Console.ReadLine());
                double resultado = 0;
                if (operacao == 1)
                {
                    resultado = (num1 + num2);


                }
                else if (operacao == 2)
                {
                    resultado = (num1 - num2);
                }
                else if (operacao == 3)
                {
                    resultado = (num1 * num2);
                }
                else if (operacao == 4)
                {
                    if (num2 != 0)
                    {
                        resultado = (num1 / num2);
                    }
                    else
                    {
                        Console.WriteLine("Erro: Divisão por zero não é permitida.");

                    }
                }
                else
                {
                    Console.WriteLine("Operação inválida.");

                }
                Console.WriteLine("Resultado: {0}", resultado + "\n");
                Console.WriteLine("Deseja realizar outra operação? (s/n)");
                string resposta = Console.ReadLine();
                if (resposta != "s" && resposta != "S")
                {
                    varContinue = false;
                }
            }
        }

    }
}
