using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk1
{
    public class Library
    {
        private List<Book> books;

        public Library()
        {
            books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Book '{book.Title}' added to library");
        }

        public void DisplayAllBooks()
        {
            Console.WriteLine("\n=== All Books in Library ===");
            foreach (Book book in books)
            {
                book.DisplayBookInfo();
            }
        }
    }

}
