using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtaskk2
{
    class FeeCalculator
    {
        public static double calculateFee(double creditHours)
        {
            return creditHours * 5000; 
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            double fee = FeeCalculator.calculateFee(3);
            Console.WriteLine("Total Fee: " + fee);
        }
    }

}
