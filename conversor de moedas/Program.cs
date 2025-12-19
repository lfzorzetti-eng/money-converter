namespace ConversorDeMoedas
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            double value, convertedValue;
            int coinOrigem, coinDestino;
            double dollarRatetoBRL = 5.52;
            double euroRatetoBRl = 6.47;
            double brlRatetoDollar = 0.18;
            double brlRatetoEuro = 0.15;

            while (true)
            {
                Console.WriteLine("money to converter");
                value = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("choose the currency to convert from:\n1 - Dollar\n2 - Brazillian Real\n3 - Euro");
                coinOrigem = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("choose the currency to convert to:\n1 - Dollar\n2 - Brazillian Real\n3 - Euro");
                coinDestino = Convert.ToInt32(Console.ReadLine());

                if (coinOrigem == 1 && coinDestino == 2)
                    convertedValue = value * dollarRatetoBRL;
                else if (coinOrigem == 1 && coinDestino == 3)

                    convertedValue = (value * dollarRatetoBRL) * brlRatetoEuro;
                else if (coinOrigem == 2 && coinDestino == 1)

                    convertedValue = value * brlRatetoDollar;
                else if (coinOrigem == 2 && coinDestino == 3)

                    convertedValue = value * brlRatetoEuro;
                else if (coinOrigem == 3 && coinDestino == 1)

                    convertedValue = (value * euroRatetoBRl) * brlRatetoDollar;
                else if (coinOrigem == 3 && coinDestino == 2)
                    convertedValue = value * euroRatetoBRl;
                else
                    throw new Exception("invalid option");

                Console.WriteLine($"value in {(coinOrigem == 1 ? "dollar" : coinOrigem == 2 ? "brazillian real" : "euro")}\n{value}");
                Console.WriteLine($"equals\n{convertedValue} in {(coinDestino == 1 ? "dollar" : coinDestino == 2 ? "brazillian real" : "euro")}");
            }
        }
    }
}