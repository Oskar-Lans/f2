using System;
namespace fråga2
{
    class Prgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("För att avsluta, skriv in 0");
            int input = 1;
            while (input != 0)
            {
                Console.WriteLine("Skriv in ett heltal");
                input = Int32.Parse(Console.ReadLine());
            }
        }
    }
}