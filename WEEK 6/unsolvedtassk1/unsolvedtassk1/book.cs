using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk1
{
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int YearPublished { get; set; }
        public Author BookAuthor { get; set; } // Aggregation relationship

        public Book(string title, string isbn, int yearPublished)
        {
            Title = title;
            ISBN = isbn;
            YearPublished = yearPublished;
            BookAuthor = null;
        }

        public void AssignAuthor(Author author)
        {
            BookAuthor = author;
            Console.WriteLine($"Author '{author.Name}' assigned to book '{Title}'");
        }

        public void DisplayBookInfo()
        {
            Console.WriteLine($"\n--- Book Information ---");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Year: {YearPublished}");
            if (BookAuthor != null)
            {
                BookAuthor.DisplayAuthorInfo();
            }
            else
            {
                Console.WriteLine("Author: Not assigned yet");
            }
        }
    }

}
