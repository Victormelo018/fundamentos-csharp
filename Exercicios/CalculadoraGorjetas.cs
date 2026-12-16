using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicios;

public class CalculadoraGorjetas
{

    public static void Executar()
    {


        // Collect the bill amount and tip percentage

        decimal ValorConta = 45.50m;
        decimal PorcentagemGorjeta = 18.0m;


        // Display the entered values


        Console.WriteLine(" detalhes da fatura: ");
        Console.WriteLine($" BValor da conta:    ${ValorConta}");
        Console.WriteLine($" Porcentagem da gorjeta: {PorcentagemGorjeta}%");


        // Calculate the tip and total

        decimal CalcGorjeta = ValorConta * (PorcentagemGorjeta / 100);
        decimal Total = ValorConta + CalcGorjeta;


        // Display the results


        Console.WriteLine($" Valor da gorjeta: ${CalcGorjeta}");
        Console.WriteLine($" Valor total da conta: ${Total}");
    }

}
