using Verschilrijen;

namespace Verschilrijen_plus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // Voorbeeld gebruik van de classes 
            RijboomGenerator generator = new RijboomGenerator(1); // Max element waarde is 
            generator.MaakStartRijen(); // Maak alle 8 startrijen (en rijbomen)
            Statistieken stats = new Statistieken(generator);
            stats.AantalRijbomen(); // Haal aantal rijbomen op, zou 8 moeten zijn
            generator.BerekenKindrijen(); // Bereken alle kinderen voor elke rijboom
            stats.AantalCyclischeRijbomen(); // Haal aantal cyclische rijbomen op zou 6 moeten zijn

        }
    }
}

