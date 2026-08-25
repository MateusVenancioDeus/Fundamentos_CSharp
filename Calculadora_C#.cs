using System;
namespace PrimeiroProjeto;

class program {
    static void Main() {

     //Calculadora 
        Console.WriteLine("-- CALCULADORA --");

        Console.Write("Digite um número: ");
        double numero = double.Parse(Console.ReadLine());

        //Double Parse transforme texto em numero

        Console.Write("Digite o segundo numero: ");
        double numero2 = double.Parse(Console.ReadLine());


        Console.Write("Digite uma operaçao matematica que voce queira fazer:(+, -, *, /)");
        string operacao = Console.ReadLine();

        double resultado = 0;

        switch(operacao)
        {

            case "+":
                resultado = numero + numero2;
                break;

            case "-":
                resultado = numero - numero2;
                break;

            case "*":
                resultado = numero * numero2;
                break;

            case "/":
                resultado = numero / numero2;
                break;

        }
        Console.WriteLine($"O resultado de {numero} {operacao} {numero2} é {resultado} ");

    }
}
