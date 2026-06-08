using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CHALLENGE_05
{
    
    class Car
    {
        public string model;
        public string color;
        public double price;

        public void Show()
        {
            Console.WriteLine(model + " | " + color + " | " + price);
        }
    }

    class BMW : Car
    {
        public void Fuel()
        {
            Console.WriteLine("BMW Fuel: 15 km/l");
        }
    }

    class Audi : Car
    {
        public void Fuel()
        {
            Console.WriteLine("Audi Fuel: 12 km/l");
        }
    }

    class Program
    {
        static void Main()
        {
            BMW b = new BMW();
            b.model = "BMW X5";
            b.color = "Black";
            b.price = 10000000;

            b.Show();
            b.Fuel();

            Audi a = new Audi();
            a.model = "Audi A4";
            a.color = "White";
            a.price = 8000000;

            a.Show();
            a.Fuel();
        }
    }
}
