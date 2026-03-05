using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;

internal class Program
{
    private static void Main(string[] args)
    {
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
            System.Console.WriteLine("s - Sair");
            string? operecao = Console.ReadLine();

            if (operecao == "s")
            {
                deveContinuar = false;

                continue;
            }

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

            if (operecao == "1")
            {
                resultado = numero1 + numero2;

                Console.WriteLine("o primeiro numero foi: " + PrimeiroNumero);
                Console.WriteLine("o segundo numero foi: " + SegundoNumero);

                Console.WriteLine("a soma dos numeros é: " + resultado);
            }
            else if (operecao == "2")
            {
                resultado = numero1 - numero2;

                Console.WriteLine("o primeiro numero foi: " + PrimeiroNumero);
                Console.WriteLine("o segundo numero foi: " + SegundoNumero);

                Console.WriteLine("a subtração dos numeros é: " + resultado);
            }
            else if (operecao == "3")
            {
                resultado = numero1 * numero2;

                Console.WriteLine("o primeiro numero foi: " + PrimeiroNumero);
                Console.WriteLine("o segundo numero foi: " + SegundoNumero);

                Console.WriteLine("a multiplicação dos numeros é: " + resultado);
            }
            else if (operecao == "4")
            {
                if (numero2 == 0)
                {
                    System.Console.WriteLine("Não e possivel fazer uma divisão por zero. Tente novamente.");

                    return;
                }

                resultado = numero1 / numero2;

                Console.WriteLine("o primeiro numero foi: " + PrimeiroNumero);
                Console.WriteLine("o segundo numero foi: " + SegundoNumero);

                Console.WriteLine("a divisão dos numeros é: " + resultado);
            }
            

            System.Console.WriteLine("------------------------------------------------------------");

            Console.ReadLine();
        }

        System.Console.WriteLine("saimaos da calculadora");
        System.Console.WriteLine("----------------------------------------------");

    }


}