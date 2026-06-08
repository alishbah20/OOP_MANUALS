using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLVEDTASK_6
{
    using System;
    class Book
    {
        private string title;
        private string[] authors;
        private int authorCount;
        private string publisher;
        private string isbn;
        private double price;
        private int stock;
        private int yearOfPublication;
       
        public Book()
        {
            title = "";
            authors = new string[4];
            authorCount = 0;
            publisher = "";
            isbn = "";
            price = 0;
            stock = 0;
            yearOfPublication = 0;
        }
        
        public Book(string title, string[] authors, int authorCount, string publisher, string isbn, double price, int stock, int yearOfPublication)
        {
            this.title = title;
            this.authors = new string[4];
            this.authorCount = authorCount;
            for (int i = 0; i < authorCount; i++)
            {
                this.authors[i] = authors[i];
            }
            this.publisher = publisher;
            this.isbn = isbn;
            this.price = price;
            this.stock = stock;
            this.yearOfPublication = yearOfPublication;
        }
       
        public string ShowTitle()
        {
            return title;
        }
        public void SetTitle(string title)
        {
            this.title = title;
        }
        public bool CheckTitle(string title)
        {
            return this.title.Equals(title, StringComparison.OrdinalIgnoreCase);
        }
        
        public int ShowStock()
        {
            return stock;
        }
        public void SetStock(int stock)
        {
            this.stock = stock;
        }
        public void UpdateStock(int amount)
        {
            stock += amount;
        }
        public int GetStock()
        {
            return stock;
        }
        
        public string ShowPublisher()
        {
            return publisher;
        }
        public void SetPublisher(string publisher)
        {
            this.publisher = publisher;
        }
        public bool CheckPublisher(string publisher)
        {
            return this.publisher.Equals(publisher, StringComparison.OrdinalIgnoreCase);
        }
        
        public string ShowISBN()
        {
            return isbn;
        }
        public void SetISBN(string isbn)
        {
            this.isbn = isbn;
        }
        public bool CheckISBN(string isbn)
        {
            return this.isbn.Equals(isbn, StringComparison.OrdinalIgnoreCase);
        }
        
        public double ShowPrice()
        {
            return price;
        }
        public void SetPrice(double price)
        {
            this.price = price;
        }
       
        public int ShowYearOfPublication()
        {
            return yearOfPublication;
        }
        public void SetYearOfPublication(int yearOfPublication)
        {
            this.yearOfPublication = yearOfPublication;
        }
        
        public void SetAuthors(string[] authors, int authorCount)
        {
            this.authorCount = authorCount;
            this.authors = new string[4];

            for (int i = 0; i < authorCount; i++)
            {
                this.authors[i] = authors[i];
            }
        }
        public string[] GetAuthors()
        {
            return authors;
        }
        public int GetAuthorCount()
        {
            return authorCount;
        }

        public void DisplayBook()
        {
            Console.WriteLine("Title: " + title);
            Console.Write("Authors: ");
            for (int i = 0; i < authorCount; i++)
            {
                Console.Write(authors[i]);
                if (i < authorCount - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("Publisher: " + publisher);
            Console.WriteLine("ISBN: " + isbn);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Stock: " + stock);
            Console.WriteLine("Year of Publication: " + yearOfPublication);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[100];
            int count = 0;
            int choice;
            do
            {
                Console.WriteLine("\n===== BOOK MENU =====");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Search Book by Title");
                Console.WriteLine("3. Search Book by ISBN");
                Console.WriteLine("4. Update Stock");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        if (count < 100)
                        {
                            Console.Write("Enter Title: ");
                            string title = Console.ReadLine();
                            Console.Write("Enter number of authors (1 to 4): ");
                            int authorCount = Convert.ToInt32(Console.ReadLine());
                            string[] authors = new string[4];
                            for (int i = 0; i < authorCount; i++)
                            {
                                Console.Write("Enter Author " + (i + 1) + ": ");
                                authors[i] = Console.ReadLine();
                            }
                            Console.Write("Enter Publisher: ");
                            string publisher = Console.ReadLine();
                            Console.Write("Enter ISBN: ");
                            string isbn = Console.ReadLine();
                            Console.Write("Enter Price: ");
                            double price = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Enter Stock: ");
                            int stock = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter Year of Publication: ");
                            int year = Convert.ToInt32(Console.ReadLine());
                            books[count] = new Book(title, authors, authorCount, publisher, isbn, price, stock, year);
                            count++;
                            Console.WriteLine("Book added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Book array is full.");
                        }
                        break;
                    case 2:
                        Console.Write("Enter title to search: ");
                        string searchTitle = Console.ReadLine();
                        bool foundTitle = false;
                        for (int i = 0; i < count; i++)
                        {
                            if (books[i].CheckTitle(searchTitle))
                            {
                                Console.WriteLine("\nBook found:");
                                books[i].DisplayBook();
                                foundTitle = true;
                                break;
                            }
                        }
                        if (!foundTitle)
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case 3:
                        Console.Write("Enter ISBN to search: ");
                        string searchISBN = Console.ReadLine();
                        bool foundISBN = false;
                        for (int i = 0; i < count; i++)
                        {
                            if (books[i].CheckISBN(searchISBN))
                            {
                                Console.WriteLine("\nBook found:");
                                books[i].DisplayBook();
                                foundISBN = true;
                                break;
                            }
                        }
                        if (!foundISBN)
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case 4:
                        Console.Write("Enter ISBN of book to update stock: ");
                        string updateISBN = Console.ReadLine();
                        bool updated = false;
                        for (int i = 0; i < count; i++)
                        {
                            if (books[i].CheckISBN(updateISBN))
                            {
                                Console.Write("Enter quantity to add/remove: ");
                                int amount = Convert.ToInt32(Console.ReadLine());
                                books[i].UpdateStock(amount);
                                Console.WriteLine("Stock updated successfully.");
                                Console.WriteLine("New Stock: " + books[i].GetStock());
                                updated = true;
                                break;
                            }
                        }
                        if (!updated)
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            } while (choice != 5);
        }
    }
}
