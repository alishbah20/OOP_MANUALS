using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask2
{
    using System;
    using System.Collections.Generic;

    namespace DepartmentalStore
    {
        public class Customer
        {
            public static List<Product> products = new List<Product>();

            public static void AddProduct(Product p)
            {
                products.Add(p);
            }

            public static void ViewAllProducts()
            {
                foreach (Product p in products)
                {
                    Console.WriteLine($"Name: {p.name}, Category: {p.category}, Price: {p.price}, Stock: {p.stockQuantity}, Tax: {p.GetSalesTax()}");
                }
            }

            public static Product GetHighestPriceProduct()
            {
                if (products.Count == 0) return null;
                Product highest = products[0];
                foreach (Product p in products)
                    if (p.price > highest.price) highest = p;
                return highest;
            }

            public static void ViewSalesTax()
            {
                foreach (Product p in products)
                    Console.WriteLine($"{p.name}: Price={p.price}, Tax={p.GetSalesTax()}");
            }

            public static void ProductsToOrder()
            {
                foreach (Product p in products)
                    if (p.stockQuantity < p.minStockThreshold)
                        Console.WriteLine($"{p.name}: Stock={p.stockQuantity}, Threshold={p.minStockThreshold}");
            }

            public static Product FindProduct(string name)
            {
                foreach (Product p in products)
                    if (p.name.ToLower() == name.ToLower()) return p;
                return null;
            }

            public static void BuyProduct()
            {
                Console.Write("Enter Product Name: ");
                string name = Console.ReadLine();
                Product p = FindProduct(name);
                if (p == null) { Console.WriteLine("Not found!"); return; }

                Console.Write("Enter Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                if (qty > p.stockQuantity) { Console.WriteLine("Insufficient stock!"); return; }

                p.stockQuantity -= qty;
                Console.WriteLine($"Purchased {qty} {p.name}(s). Remaining: {p.stockQuantity}");
            }

            public static void GenerateInvoice()
            {
                List<Product> cart = new List<Product>();
                List<int> quantities = new List<int>();
                double total = 0;

                while (true)
                {
                    Console.Write("Enter Product Name (or 'done'): ");
                    string name = Console.ReadLine();
                    if (name.ToLower() == "done") break;

                    Product p = FindProduct(name);
                    if (p == null) { Console.WriteLine("Not found!"); continue; }

                    Console.Write("Quantity: ");
                    int qty = int.Parse(Console.ReadLine());
                    if (qty > p.stockQuantity) { Console.WriteLine("Insufficient stock!"); continue; }

                    cart.Add(p);
                    quantities.Add(qty);
                    p.stockQuantity -= qty;
                    total += (p.price + p.GetSalesTax()) * qty;
                }

                Console.WriteLine("\n========== INVOICE ==========");
                for (int i = 0; i < cart.Count; i++)
                    Console.WriteLine($"{cart[i].name} x{quantities[i]} = {(cart[i].price + cart[i].GetSalesTax()) * quantities[i]}");
                Console.WriteLine($"TOTAL: {total}");
                Console.WriteLine("=============================");
            }
        }
    }
}
