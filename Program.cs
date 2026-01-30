using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zufallszahl_raten
{
    internal class Program
    {
        static Random random = new Random();
        static void Main(string[] args)
        {
            int zufallszahl = random.Next(1, 100);
            
            while (true)
            {
                Console.WriteLine("Bitte raten Sie die Zahl (1-99):");

                int benutzerzahl = int.Parse(Console.ReadLine());

                if (benutzerzahl == zufallszahl)
                {
                    Console.WriteLine("Richtig! Sie haben die Zahl erraten.");

                    break;
                }

                else if (benutzerzahl < zufallszahl)

                    Console.WriteLine("Die gesuchte Zahl ist größer.");

                else

                    Console.WriteLine("Die gesuchte Zahl ist kleiner.");
            }
        }
    }
}
