using System;

namespace Taschenrechner_CSharp_ENUM
{
    enum Rechenoperation { Addition = 1, Subtraktion, Multiplikation, Division, Modulo }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool wiederholen;

            do
            {
                Console.Clear();

                // --- DESIGN: Header ---
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("          ** Taschenrechner ** ");
                Console.WriteLine("--------------------------------------- \n");
                Console.ResetColor();

                // Aufruf von ZahlEingabe für die Zahlen
                double zahl1 = ZahlEingabe("Gib die 1. Zahl ein: ");
                double zahl2 = ZahlEingabe("Gib die 2. Zahl ein: ");

                // --- DESIGN: Menü ---
                Console.WriteLine("\nWähle eine Rechenoperation aus:");
                Console.WriteLine("1: Addition\n2: Subtraktion\n3: Multiplikation\n4: Division\n5: Modulo % (Rest)");
                Console.WriteLine("---------------------------------------");

                Console.ForegroundColor = ConsoleColor.DarkYellow; 
                Rechenoperation op = RechenoperationEingabe();  // Aufruf von RechenoperationEingabe
                Console.ResetColor();

                // Aufruf von Berechne
                Berechne(zahl1, zahl2, op);

                // --- DESIGN: Wiederholung ---
                Console.Write("\nWiederholen? (y/n): ");
                wiederholen = Console.ReadLine()?.ToLower() == "y";

            } while (wiederholen);
        }

        // -----------
        //  METHODEN
        // -----------

        // Methode: Berechne
        static double Berechne(double zahl1, double zahl2, Rechenoperation operation)
        {
            double ergebnis = 0;
            string zeichen = "";

            switch (operation)
            {
                case Rechenoperation.Addition:
                    ergebnis = zahl1 + zahl2;
                    zeichen = "+";
                    break;
                case Rechenoperation.Subtraktion:
                    ergebnis = zahl1 - zahl2;
                    zeichen = "-";
                    break;
                case Rechenoperation.Multiplikation:
                    ergebnis = zahl1 * zahl2;
                    zeichen = "*";
                    break;
                case Rechenoperation.Division:
                    if (zahl2 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Fehler: Division durch 0 nicht erlaubt!");
                        Console.ResetColor();
                        return double.NaN;
                    }
                    ergebnis = zahl1 / zahl2;
                    zeichen = "/";
                    break;
                case Rechenoperation.Modulo:
                    if (zahl2 == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Fehler: Modulo durch 0 nicht erlaubt!");
                        Console.ResetColor();
                        return double.NaN;
                    }
                    ergebnis = zahl1 % zahl2;
                    zeichen = "%";
                    break;
            }

            // --- DESIGN ---
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("---------------------------------------");

            // Ausgabe der kompletten Rechnung (z.B. 25,9 % 1,7 = 0,4)
            Console.WriteLine($"Ergebnis: {zahl1} {zeichen} {zahl2} = {Math.Round(ergebnis, 4)}");

            Console.WriteLine("---------------------------------------");
            Console.ResetColor();

            return ergebnis;
        }

        // Methode: ZahlEingabe
        static double ZahlEingabe(string text)
        {
            double zahl;
            Console.Write(text);

            // Punkt durch Komma ersetzen
            string eingabe = (Console.ReadLine() ?? "").Replace(".", ",");

            while (!double.TryParse(eingabe, out zahl))
            {
                Console.Write("Ungültige Eingabe! " + text);
                eingabe = (Console.ReadLine() ?? "").Replace(".", ",");
            }
            return zahl;
        }

        // Methode: RechenoperationEingabe
        static Rechenoperation RechenoperationEingabe()
        {
            double auswahl;
            do
            {
                // Auswahl der Rechenoperation
                auswahl = ZahlEingabe("Bitte die gewünschte Operation auswählen: ");

                if (!Enum.IsDefined(typeof(Rechenoperation), (int)auswahl))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Bitte eine gültige Zahl (1-5) eingeben.");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                }

            } while (!Enum.IsDefined(typeof(Rechenoperation), (int)auswahl));

            return (Rechenoperation)(int)auswahl;
        }
    }
}