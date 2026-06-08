using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtask_3
{

    using System;

    class ClockType
    {
        public int hours;
        public int minutes;
        public int seconds;

        
        public ClockType(int h, int m, int s)
        {
            hours = h;
            minutes = m;
            seconds = s;
        }

       
        public int ElapsedSeconds()
        {
            int total;
            total = (hours * 3600) + (minutes * 60) + seconds;
            return total;
        }

        
        public int RemainingSeconds()
        {
            int remaining;
            remaining = 86400 - ElapsedSeconds();
            return remaining;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- CLOCK ANALYZER STARTED ---");

            ClockType clock1 = new ClockType(9, 15, 20);
            ClockType clock2 = new ClockType(14, 40, 10);
            ClockType clock3 = new ClockType(22, 10, 5);

            
            Console.WriteLine("\nClock 1 -> 09:15:20");
            int elapsed1 = clock1.ElapsedSeconds();
            Console.WriteLine("Elapsed Seconds: " + elapsed1);

            int remaining1 = clock1.RemainingSeconds();
            Console.WriteLine("Remaining Seconds: " + remaining1);

            
            Console.WriteLine("\nClock 2 -> 14:40:10");
            int elapsed2 = clock2.ElapsedSeconds();

            int difference = Math.Abs(elapsed2 - elapsed1);
            Console.WriteLine("Difference with Clock 1: " + difference + " seconds");

           
            Console.WriteLine("\nClock 3 -> 22:10:05");
            int remaining3 = clock3.RemainingSeconds();
            Console.WriteLine("Remaining Seconds: " + remaining3);

            Console.WriteLine("\n ANALYSIS COMPLETE ");
        }
    }
}
