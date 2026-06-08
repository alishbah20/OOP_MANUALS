using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK9
{
    class Program
    
        {
            static void Main(string[] args)
            {
                string str;
                Console.WriteLine("enter floating point value:");
                str = Console.ReadLine();
                float num = float.Parse(str); Console.WriteLine("The floating value is: ");
                Console.Write(num);
                Console.ReadKey();
            }
        }
    
    
}
