using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T6
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
           
            int age = int.Parse(Console.ReadLine());
            double washingMachinePrice = double.Parse(Console.ReadLine());
            int toyPrice = int.Parse(Console.ReadLine());

            int toyCount = 0;
            double totalMoney = 0;
            double evenMoney = 0;
            int brotherCount = 0;

            for (int i = 1; i <= age; i++)
            {
                if (i % 2 == 0) 
                {
                    evenMoney += 10;
                    totalMoney += evenMoney;
                    brotherCount++;
                }
                else 
                {
                    toyCount++;
                }
            }

           
            totalMoney -= brotherCount;

            
            totalMoney += toyCount * toyPrice;

            double difference = totalMoney - washingMachinePrice;

            if (difference >= 0)
            {
                Console.WriteLine("Yes! " + difference.ToString("F2"));
            }
            else
            {
                Console.WriteLine("No! " + Math.Abs(difference).ToString("F2"));
            }
        }
    }
}
