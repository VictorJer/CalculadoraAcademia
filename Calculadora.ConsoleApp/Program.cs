using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;

internal class Program
{
    private static void Main(string[] args)
    {
        string[] historicoOpercao = new string [10];

        bool deveContinuar = true;

        while (deveContinuar == true)
        {
            Console.Clear();

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Calculadora!");
            Console.WriteLine("-------------------------------------------");

            System.Console.WriteLine("1 - soma");
            System.Console.WriteLine("2 - subtração");
            System.Console.WriteLine("3 - multiplicação");
            System.Console.WriteLine("4 - divisão");
            System.Console.WriteLine("5 - tabuada");
            System.Console.WriteLine("6 - Historico de operações");
            System.Console.WriteLine("s - Sair");
            string? operecao = Console.ReadLine();

            if (operecao == "s")
            {
                deveContinuar = false;

                continue;
            }

            // Logica da tabuada
            if (operecao == "5")
            {
                System.Console.WriteLine("Digite o numero para a tabuada: ");

                int numeroTabuada = Convert.ToInt32(Console.ReadLine());

                // for = para cada
                for (int contador = 1; contador <= 10; contador++)
                {
                    System.Console.WriteLine(numeroTabuada + "X" + contador + "=" + numeroTabuada * contador);

                    
                }
                System.Console.WriteLine("--------------------------");
                Console.ReadLine();

                continue;
            }
            else if (operecao == "6")
            {
                for (int Cont = 1; Cont <= 10; Cont++)
                {
                    
                }
            }



            // Logica das operações de calculo

            Console.WriteLine("Digite o primeiro numero: ");
            string? PrimeiroNumero = Console.ReadLine();

            Console.WriteLine("Digite o segundo numero: ");
            string? SegundoNumero = Console.ReadLine();

            bool primeiroNumeroVazio = string.IsNullOrEmpty(PrimeiroNumero);
            bool segundoNumeroVazio =string.IsNullOrEmpty(SegundoNumero);

            

            if (primeiroNumeroVazio == true || segundoNumeroVazio == true)
            {
                System.Console.WriteLine("Digite um numero valido!");
                Console.ReadLine();

                continue;
            }

            decimal numero1 = Convert.ToDecimal(PrimeiroNumero);
            decimal numero2 = Convert.ToDecimal(SegundoNumero);

            decimal resultado;

            switch (operecao)
            {
                case "1":
                    resultado = numero1 + numero2;
                    System.Console.WriteLine("a soma de" + numero1 + "e" + numero2 + "é: " + resultado);
                    break;
                case "2":
                    resultado = numero1 - numero2;
                    System.Console.WriteLine("a subitração de" + numero1 + "e" + numero2 + "é: " + resultado);
                    break;
                case "3":
                    resultado = numero1 * numero2;
                    System.Console.WriteLine("a multiplicação de" + numero1 + "e" + numero2 + "é: " + resultado);
                    break;
                case "4":
                    if (numero2 == 0)
                {
                    System.Console.WriteLine("Não e possivel fazer uma divisão por zero. Tente novamente.");

                    return;
                }

                resultado = numero1 / numero2;
                System.Console.WriteLine("a divizão de" + numero1 + "e" + numero2 + "é: " + resultado);
                    break;

                    default:
                        System.Console.WriteLine("selecione uma operação valida!");
                        Console.ReadLine();

                        continue;

            }

            System.Console.WriteLine("");
           
            System.Console.WriteLine("------------------------------------------------------------");

            Console.ReadLine();
        }

        System.Console.WriteLine("saimaos da calculadora");
        System.Console.WriteLine("----------------------------------------------");

    }


}