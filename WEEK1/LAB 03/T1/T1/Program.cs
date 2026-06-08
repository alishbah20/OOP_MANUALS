using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input; 
            float marks;

            Console.WriteLine("Enter marks:");
            input = Console.ReadLine(); 

            marks = float.Parse(input); static void Main(string[] args)
            {
                string input; // Yahan variable ka naam 'input' rakhein
                float marks;

                Console.WriteLine("Enter marks:");
                input = Console.ReadLine(); // 'L' capital aur naam sahi

                marks = float.Parse(input); // Ab yeh sahi chalega

                if (marks > 50)
                {
                    Console.WriteLine("You are Passed");
                }
                else
                {
                    Console.WriteLine("You are Failed");
                }
            }
            if (marks > 50)
            {
                Console.WriteLine("You are Passed");
            }
            else
            {
                Console.WriteLine("You are Failed");
            }
        }
    }
}
