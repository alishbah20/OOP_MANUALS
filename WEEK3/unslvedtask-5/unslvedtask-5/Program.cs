using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unslvedtask_5
{
    using System;

    class Book
    {
        public string Title;
        public string Author;
        public string Genre;
        public float Rating;

        public Book(string t, string a, string g, float r)
        {
            Title = t;
            Author = a;
            Genre = g;
            Rating = r;
        }

        
        public Book(Book b)
        {
            Title = b.Title;
            Author = b.Author;
            Genre = b.Genre;
            Rating = b.Rating;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- LIBRARY SYSTEM STARTED ---\n");

            Book[] books = new Book[5];

            books[0] = new Book("Atomic Habits", "James Clear", "Self Help", 4.8f);
            books[1] = new Book("Deep Work", "Cal Newport", "Self Help", 4.7f);
            books[2] = new Book("Mindset", "Carol Dweck", "Self Help", 4.3f);
            books[3] = new Book("Clean Code", "Robert Martin", "Programming", 4.6f);
            books[4] = new Book("The Alchemist", "Paulo Coelho", "Fiction", 4.2f);

            Console.WriteLine("Top Rated Books:");

            Book highest = books[0];

            foreach (Book b in books)
            {
                if (b.Rating > 4.5)
                {
                    Console.WriteLine(b.Title + " (Rating: " + b.Rating + ")");
                }

                if (b.Rating > highest.Rating)
                {
                    highest = b;
                }
            }

            Console.WriteLine("\nSearch Genre: Self Help");
            Console.WriteLine("Results:");

            foreach (Book b in books)
            {
                if (b.Genre == "Self Help")
                {
                    Console.WriteLine(b.Title);
                }
            }

            Book recommended = new Book(highest);

            Console.WriteLine("\nRecommended Book Added:");
            Console.WriteLine(recommended.Title);

            Console.WriteLine("\n--- LIBRARY REPORT COMPLETE ---");
        }
    }
}
