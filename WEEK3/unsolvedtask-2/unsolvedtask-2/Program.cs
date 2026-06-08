using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtask_2
{
    class Product
    {
        public string Name;
        public double Price;
        public int Stock;
        public double TaxRate;

        public double GetTax()
        {
            return Price * TaxRate;
        }
    }

    class Program
    {
        static void Main()
        {
            Product[] p = new Product[5];

            p[0] = new Product { Name = "Milk", Price = 200, Stock = 5, TaxRate = 0.1 };
            p[1] = new Product { Name = "Bread", Price = 150, Stock = 8, TaxRate = 0.1 };
            p[2] = new Product { Name = "Laptop", Price = 120000, Stock = 3, TaxRate = 0.15 };
            p[3] = new Product { Name = "Phone", Price = 80000, Stock = 15, TaxRate = 0.12 };
            p[4] = new Product { Name = "Juice", Price = 300, Stock = 12, TaxRate = 0.08 };

            double totalTax = 0;
            Product expensive = p[0];

            Console.WriteLine("STORE SYSTEM STARTED");

            foreach (Product item in p)
            {
                if (item.Stock != 0)
                    totalTax += item.GetTax();

                if (item.Stock < 10)
                    Console.WriteLine("Low Stock: " + item.Name);

                if (item.Price > expensive.Price)
                    expensive = item;
            }

            Console.WriteLine("Total Tax: " + totalTax);
            Console.WriteLine("Most Expensive: " + expensive.Name);
        }
    }
}
