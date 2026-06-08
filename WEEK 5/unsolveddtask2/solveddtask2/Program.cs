using System;
using System.Collections.Generic;

namespace solveddtask2
{
    using System;

    namespace DepartmentalStore
    {
        class Program
        {
            static void Main(string[] args)
            {
                while (true)
                {
                    Console.WriteLine("\n1. Sign In\n2. Sign Up\n3. Exit");
                    Console.Write("Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    if (choice == 1)
                    {
                        Console.Write("Username: ");
                        string user = Console.ReadLine();
                        Console.Write("Password: ");
                        string pass = Console.ReadLine();

                        Credentials loggedIn = Credentials.SignIn(user, pass);
                        if (loggedIn == null) { Console.WriteLine("Invalid!"); continue; }

                        Console.WriteLine($"Welcome {loggedIn.username}!");

                        if (loggedIn.role.ToLower() == "admin")
                            AdminMenu();
                        else
                            CustomerMenu();
                    }
                    else if (choice == 2)
                        Credentials.SignUp();
                    else
                        break;
                }
            }

            static void AdminMenu()
            {
                while (true)
                {
                    Console.WriteLine("\n1. Add Product\n2. View All\n3. Highest Price\n4. Sales Tax\n5. Products to Order\n6. Exit");
                    Console.Write("Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    if (choice == 1)
                    {
                        Console.Write("Name: "); string name = Console.ReadLine();
                        Console.Write("Category (Grocery/Fruit/Other): "); string cat = Console.ReadLine();
                        Console.Write("Price: "); double price = double.Parse(Console.ReadLine());
                        Console.Write("Stock: "); int stock = int.Parse(Console.ReadLine());
                        Console.Write("Threshold: "); int threshold = int.Parse(Console.ReadLine());
                        Customer.AddProduct(new Product(name, cat, price, stock, threshold));
                        Console.WriteLine("Product added!");
                    }
                    else if (choice == 2) Customer.ViewAllProducts();
                    else if (choice == 3)
                    {
                        Product p = Customer.GetHighestPriceProduct();
                        if (p != null) Console.WriteLine($"Highest: {p.name} - ${p.price}");
                    }
                    else if (choice == 4) Customer.ViewSalesTax();
                    else if (choice == 5) Customer.ProductsToOrder();
                    else break;
                }
            }

            static void CustomerMenu()
            {
                while (true)
                {
                    Console.WriteLine("\n1. View Products\n2. Buy Product\n3. Generate Invoice\n4. Exit");
                    Console.Write("Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    if (choice == 1) Customer.ViewAllProducts();
                    else if (choice == 2) Customer.BuyProduct();
                    else if (choice == 3) Customer.GenerateInvoice();
                    else break;
                }
            }
        }
    }
}