using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace waterLevel
{
    internal class Tasks
    {
        private const int MeasurementCount = 14; // 7 nap * 2 mérés / nap
        private List<waterLevel> measurements = new List<waterLevel>();
        private short lowCount = 0;

        public void GenerateMeasurements()
        {
            Random r = new Random();
            for (int i = 0; i < MeasurementCount; i++)
            {
                int turn = r.Next(1, 25);
                short theWaterLevel = 0;
                if (turn > 15 && turn <= 20)
                {
                    theWaterLevel = Convert.ToInt16(r.Next(1, 100));
                    lowCount++;
                }
                else if (turn <= 15) { 

                    theWaterLevel = Convert.ToInt16(r.Next(100, 200));
                }
                if (turn > 20)
                {
                    theWaterLevel = Convert.ToInt16(r.Next(201, 300));
                }
                waterLevel waterlevel = new waterLevel(theWaterLevel);
                measurements.Add(waterlevel);
            }
           
        }

        public void DisplayMeasurements()
        {
            Console.WriteLine("A heti vízmagasság mérései:");
            foreach (var item in measurements)
            {
                if (item.wLevel < 100)
                    Console.ForegroundColor = ConsoleColor.Red;
                else if (item.wLevel <= 200)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine($"{item.wLevel} cm");
                Console.ResetColor();
            }
            if (lowCount >= 5)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nA következő héten TILOS a hajóvonták találkozása!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nA következő héten ENGEDÉLYEZETT a hajóvonták találkozása!");
            }
            Console.ResetColor();
        }
    }
}
