using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNSOLVEDTASK_2
{

    using System;

    namespace UNSOLVEDTASK_2
    {
        class Product
        {
            public string Name;
            public double Price;

            public double CalculateTax()
            {
                return Price * 0.1;
            }

            public void ShowProduct()
            {
                Console.WriteLine("Product: " + Name);
                Console.WriteLine("Price: " + Price);
                Console.WriteLine("Tax: " + CalculateTax());
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Product p = new Product();
                p.Name = "Laptop";
                p.Price = 50000;

                p.ShowProduct();

                Console.ReadKey();
            }
        }
    }
    }