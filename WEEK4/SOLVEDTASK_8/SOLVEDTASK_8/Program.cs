using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLVEDTASK_8
{
    
    class Book
    {
        public string title;
        public string isbn;
        public double price;
        public int stock;
        public Book(string t, string i, double p, int s)
        {
            title = t;
            isbn = i;
            price = p;
            stock = s;
        }
        public void ShowBook()
        {
            Console.WriteLine("Title: " + title);
            Console.WriteLine("ISBN: " + isbn);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Stock: " + stock);
        }
    }
    class Member
    {
        public string name;
        public int memberID;
        public int booksBought;
        public double amountSpent;
        public Member(string n, int id)
        {
            name = n;
            memberID = id;
            booksBought = 0;
            amountSpent = 0;
        }
        public void ShowMember()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("ID: " + memberID);
            Console.WriteLine("Books Bought: " + booksBought);
            Console.WriteLine("Amount Spent: " + amountSpent);
        }
    }
    class Program
    {
        static Book[] books = new Book[100];
        static Member[] members = new Member[100];
        static int bookCount = 0;
        static int memberCount = 0;
        static double totalSales = 0;
        static double membershipFees = 0;
        static void Main()
        {
            int choice;
            do
            {
                Console.WriteLine("\n--- BOOK STORE MENU ---");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Search Book by Title");
                Console.WriteLine("3. Search Book by ISBN");
                Console.WriteLine("4. Update Book Stock");
                Console.WriteLine("5. Add Member");
                Console.WriteLine("6. Search Member");
                Console.WriteLine("7. Update Member");
                Console.WriteLine("8. Purchase Book");
                Console.WriteLine("9. Show Sales and Membership");
                Console.WriteLine("10. Exit");
                Console.Write("Enter choice: ");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1: AddBook(); break;
                    case 2: SearchBookTitle(); break;
                    case 3: SearchBookISBN(); break;
                    case 4: UpdateStock(); break;
                    case 5: AddMember(); break;
                    case 6: SearchMember(); break;
                    case 7: UpdateMember(); break;
                    case 8: PurchaseBook(); break;
                    case 9: ShowStats(); break;
                    case 10: Console.WriteLine("Program ended."); break;
                    default: Console.WriteLine("Wrong choice."); break;
                }

            } while (choice != 10);
        }
        static void AddBook()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();
            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine();
            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Enter stock: ");
            int stock = int.Parse(Console.ReadLine());
            books[bookCount] = new Book(title, isbn, price, stock);
            bookCount++;
            Console.WriteLine("Book added.");
        }
        static void SearchBookTitle()
        {
            Console.Write("Enter title: ");
            string t = Console.ReadLine();
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].title == t)
                {
                    books[i].ShowBook();
                    return;
                }
            }
            Console.WriteLine("Book not found.");
        }
        static void SearchBookISBN()
        {
            Console.Write("Enter ISBN: ");
            string id = Console.ReadLine();
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].isbn == id)
                {
                    books[i].ShowBook();
                    return;
                }
            }
            Console.WriteLine("Book not found.");
        }
        static void UpdateStock()
        {
            Console.Write("Enter title: ");
            string t = Console.ReadLine();
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].title == t)
                {
                    Console.Write("Enter quantity to add/remove: ");
                    int q = int.Parse(Console.ReadLine());
                    books[i].stock += q;
                    Console.WriteLine("Stock updated.");
                    return;
                }
            }
            Console.WriteLine("Book not found.");
        }
        static void AddMember()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter member ID: ");
            int id = int.Parse(Console.ReadLine());
            members[memberCount] = new Member(name, id);
            memberCount++;
            membershipFees += 10;
            Console.WriteLine("Member added.");
        }
        static void SearchMember()
        {
            Console.Write("Enter member name: ");
            string name = Console.ReadLine();
            for (int i = 0; i < memberCount; i++)
            {
                if (members[i].name == name)
                {
                    members[i].ShowMember();
                    return;
                }
            }
            Console.WriteLine("Member not found.");
        }
        static void UpdateMember()
        {
            Console.Write("Enter member name: ");
            string name = Console.ReadLine();
            for (int i = 0; i < memberCount; i++)
            {
                if (members[i].name == name)
                {
                    Console.Write("Enter new name: ");
                    members[i].name = Console.ReadLine();
                    Console.Write("Enter new ID: ");
                    members[i].memberID = int.Parse(Console.ReadLine());
                    Console.WriteLine("Member updated.");
                    return;
                }
            }
            Console.WriteLine("Member not found.");
        }
        static void PurchaseBook()
        {
            Console.Write("Enter buyer name: ");
            string buyerName = Console.ReadLine();
            Console.Write("Enter member ID (0 if non-member): ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter book title: ");
            string title = Console.ReadLine();
            Console.Write("Enter quantity: ");
            int qty = int.Parse(Console.ReadLine());
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].title == title)
                {
                    if (books[i].stock >= qty)
                    {
                        double bill = books[i].price * qty;
                        if (id != 0)
                        {
                            bill = bill - (bill * 0.05); 
                            for (int j = 0; j < memberCount; j++)
                            {
                                if (members[j].memberID == id)
                                {
                                    members[j].booksBought += qty;
                                    members[j].amountSpent += bill;
                                    break;
                                }
                            }
                        }
                        books[i].stock -= qty;
                        totalSales += bill;
                        Console.WriteLine("Purchase successful.");
                        Console.WriteLine("Total Bill: " + bill);
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Not enough stock.");
                        return;
                    }
                }
            }
            Console.WriteLine("Book not found.");
        }
        static void ShowStats()
        {
            Console.WriteLine("Total Sales: " + totalSales);
            Console.WriteLine("Total Members: " + memberCount);
            Console.WriteLine("Membership Fee Collected: " + membershipFees);
        }
    }
}
