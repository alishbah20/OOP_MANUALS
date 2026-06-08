using solvedtask_7;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask_7
{
    class clocktype
    {
        public int hours;
        public int minutes;
        public int seconds;

        public clocktype()
        {
            hours = 0;
            minutes = 0;
            seconds = 0;
        }

        public clocktype(int h)
        {
            hours = h;
        }

        public clocktype(int h, int m)
        {
            hours = h;
            minutes = m;
        }

        public clocktype(int h, int m, int s)
        {
            hours = h;
            minutes = m;
            seconds = s;
        }

        public void incrementsecond()
        {
            seconds++;
        }

        public void incrementhour()
        {
            hours++;
        }

        public void incrementminute()
        {
            minutes++;
        }

        public void printtime()
        {
            Console.WriteLine(hours + ":" + minutes + ":" + seconds);
        }

        public bool isequal(int h, int m, int s)
        {
            if (hours == h && minutes == m && seconds == s)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool isequal(clocktype temp)
        {
            if (hours == temp.hours && minutes == temp.minutes && seconds == temp.seconds)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            clocktype empty_time = new clocktype();
            Console.Write("EMPTY TIME : ");
            empty_time.printtime();

            clocktype hour_time = new clocktype(6);
            Console.Write("HOUR TIME : ");
            hour_time.printtime();

            clocktype minute_time = new clocktype(6, 10);
            Console.Write("MINUTE TIME : ");
            minute_time.printtime();

            clocktype full_time = new clocktype(6, 10, 10);
            Console.Write("FULL TIME : ");
            full_time.printtime();

            full_time.incrementsecond();
            Console.Write("full time (increment second) : ");
            full_time.printtime();

            full_time.incrementhour();
            Console.Write("full time (increment hour) : ");
            full_time.printtime();

            full_time.incrementminute();
            Console.Write("full time (increment minute) : ");
            full_time.printtime();

            bool flag = full_time.isequal(empty_time);
            Console.WriteLine("object flag = " + flag);
        }
    }
}