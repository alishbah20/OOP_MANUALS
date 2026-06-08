using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNSOLVEDTASK_3
{
    
        class Product
        {
            public string Name;
            public double Price;

            public double CalculateTax()
            {
                return Price * 0.1;
            }
        }

        class Customer
        {
            public string Name;
            public List<Product> products = new List<Product>();

            public void AddProduct(Product p)
            {
                products.Add(p);
            }

            public double CalculateBill()
            {
                double total = 0;

                foreach (Product p in products)
                {
                    total += p.Price + p.CalculateTax();
                }

                return total;
            }

            public void ShowBill()
            {
                Console.WriteLine("Customer: " + Name);

                foreach (Product p in products)
                {
                    Console.WriteLine(p.Name + " - " + p.Price);
                }

                Console.WriteLine("Total Bill (with tax): " + CalculateBill());
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Product p1 = new Product { Name = "Shirt", Price = 2000 };
                Product p2 = new Product { Name = "Shoes", Price = 5000 };

                Customer c = new Customer();
                c.Name = "Ahmed";

                c.AddProduct(p1);
                c.AddProduct(p2);

                c.ShowBill();

                Console.ReadKey();
            }
        }
    }