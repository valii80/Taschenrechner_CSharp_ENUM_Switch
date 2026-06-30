using System;

namespace Taschenrechner_CSharp_ENUM
{
    enum Operation { Addition = 1, Subtraktion, Multiplikation, Division }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool wiederholen;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("          ** Taschenrechner ** ");
                Console.WriteLine("_______________________________________ \n");
                Console.ResetColor();

                Console.Write("Gib die 1. Zahl ein: ");
                double zahl1 = Convert.ToDouble(Console.ReadLine()!.Replace(".", ","));

                Console.Write("Gib die 2. Zahl ein: ");
                double zahl2 = Convert.ToDouble(Console.ReadLine()!.Replace(".", ","));

                Console.WriteLine("\nWähle eine Rechenoperation aus:");
                Console.WriteLine("1: Addition\n2: Subtraktion\n3: Multiplikation\n4: Division");

                Operation op = (Operation)int.Parse(Console.ReadLine()!);

                double ergebnis = 0;
                bool fehler = false;

                switch (op)
                {
                    case Operation.Addition: ergebnis = zahl1 + zahl2; break;
                    case Operation.Subtraktion: ergebnis = zahl1 - zahl2; break;
                    case Operation.Multiplikation: ergebnis = zahl1 * zahl2; break;
                    case Operation.Division:
                        if (zahl2 != 0) ergebnis = zahl1 / zahl2;
                        else { 
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("_______________________________________");
                            Console.WriteLine("Fehler: Division durch 0 nicht erlaubt!");
                            Console.ResetColor(); 
                            fehler = true; }
                        break;
                }

                if (!fehler)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("---------------------------------------");
                    Console.WriteLine($"Ergebnis: {ergebnis}");
                    Console.WriteLine("---------------------------------------");
                    Console.ResetColor();
                }

                Console.Write("\nWiederholen? (j/n): ");
                wiederholen = Console.ReadLine()!.ToLower() == "j";

            } while (wiederholen);
        }
    }
}