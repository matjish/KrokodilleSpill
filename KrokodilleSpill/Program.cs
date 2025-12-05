// Krokodillespillet
// Hver runde skal det printes ut: (tall) (input:_) (tall)
// Tallene må sjekkes opp mot hverandre
// Verifisere om brukeren har valgt riktig alternativ.
// Brukeren får poeng per riktig svar og mister per feil.
// Poengsum printes til skjermen for hvert svar brukeren har gitt.
// Spillet avsluttes når brukeren skriver inn noe annet enn de tre alternativene


namespace KrokodilleSpill
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int score = 0;

            while (true)
            {
                int a = rnd.Next(1, 12);
                int b = rnd.Next(1, 12);

                Console.WriteLine($"{a} _ {b}");
                Console.WriteLine("Velg (<), (>), (=)");

                string input = Console.ReadLine();

                if (input != "<" && input != ">" && input != "=")
                {
                    Console.WriteLine("Ugyldig svar.... Slutt spillet...");
                    break;
                }

                string fasit;
                if (a < b)
                    fasit = "<";
                else if (a > b)
                    fasit = ">";
                else
                    fasit = "=";

                if (input == fasit )
                {
                    score++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Riktig svar +1");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    score--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Feil svar -1 ... Riktig svar var {fasit}");
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.WriteLine($"Poeng: {score}\n");
                
            }
        }
    }
}
