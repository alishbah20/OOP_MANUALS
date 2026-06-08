using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLVEDTASK_7
{

    using System;
    class Member
    {
        
        private string name;
        private int memberID;
        private string[] books = new string[10];
        private int bookCount;
        private double moneyInBank;
        private double amountSpent;
       
        public Member(string name, int id)
        {
            this.name = name;
            this.memberID = id;
            bookCount = 0;
            moneyInBank = 0;
            amountSpent = 0;
        }
        
        public void SetName(string name)
        {
            this.name = name;
        }
        public void ShowName()
        {
            Console.WriteLine("Name: " + name);
        }
        
        public void AddBook(string book)
        {
            if (bookCount < 10)
            {
                books[bookCount] = book;
                bookCount++;
            }
            else
            {
                Console.WriteLine("Book list full.");
            }
        }
       
        public void ShowBooks()
        {
            Console.WriteLine("Books Bought:");
            for (int i = 0; i < bookCount; i++)
            {
                Console.WriteLine("- " + books[i]);
            }
        }
       

        public void AddMoney(double amount)
        {
            moneyInBank += amount;
        }
        public void SpendMoney(double amount)
        {
            if (moneyInBank >= amount)
            {
                moneyInBank -= amount;
                amountSpent += amount;
            }
            else
            {
                Console.WriteLine("Not enough balance.");
            }
        }
        

        public void ShowDetails()
        {
            Console.WriteLine("\nMember ID: " + memberID);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Books Bought: " + bookCount);
            Console.WriteLine("Money in Bank: " + moneyInBank);
            Console.WriteLine("Amount Spent: " + amountSpent);
        }
    }
    class Program
    {
        static void Main()
        {
            Member m = new Member("Areeba", 101);
            int choice;
            do
            {
                Console.WriteLine("\n1. Set Name");
                Console.WriteLine("2. Add Book");
                Console.WriteLine("3. Add Money");
                Console.WriteLine("4. Spend Money");
                Console.WriteLine("5. Show Details");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        m.SetName(Console.ReadLine());
                        break;
                    case 2:
                        Console.Write("Enter book name: ");
                        m.AddBook(Console.ReadLine());
                        break;
                    case 3:
                        Console.Write("Enter amount: ");
                        m.AddMoney(double.Parse(Console.ReadLine()));
                        break;
                    case 4:
                        Console.Write("Enter amount: ");
                        m.SpendMoney(double.Parse(Console.ReadLine()));
                        break;
                    case 5:
                        m.ShowDetails();
                        m.ShowBooks();
                        break;
                }
            } while (choice != 6);
        }
    }
}