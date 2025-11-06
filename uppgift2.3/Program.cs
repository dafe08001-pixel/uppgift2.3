using System;

namespace uppgift2_3
{
    class Program
    {
        static void Main(string[] args)
        {
            int startavgift = 300;
            int kostnadPerKm = 1;
            int extraDag = 500;

            Console.Write("Hur många dagar vill du hyra bilen? ");
            int dagar = int.Parse(Console.ReadLine());

            Console.Write("Hur många kilometer ska du köra? ");
            int km = int.Parse(Console.ReadLine());

            int kostnad = startavgift + (kostnadPerKm * km) + (extraDag * (dagar - 1));
            Console.WriteLine($"Totala hyran blir {kostnad} kronor.");
        }
    }
}
