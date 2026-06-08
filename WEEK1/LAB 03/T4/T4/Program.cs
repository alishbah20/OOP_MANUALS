using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            int sum = 0;

            do
            {
                Console.WriteLine("Enter a number:");
                num = int.Parse(Console.ReadLine());
                sum = sum + num;
            }
            while (num != -1);
    {
                sum = sum + 1;
            }

            Console.WriteLine("Total Sum is{0}", sum);
            Console.Read();
        }
    }
}
