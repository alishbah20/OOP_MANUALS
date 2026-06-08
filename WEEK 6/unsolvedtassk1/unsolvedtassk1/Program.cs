using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk1
{
    class LibraryProgram
{
        static void Main(string[] args)
        {
        Console.WriteLine("=== LIBRARY MANAGEMENT SYSTEM ===\n");

        // Create authors (independent)
        Author author1 = new Author("J.K. Rowling", "jk@rowling.com", "British");
        Author author2 = new Author("George Orwell", "george@orwell.com", "British");
        Author author3 = new Author("Jane Austen", "jane@austen.com", "British");

        // Create books
        Book book1 = new Book("Harry Potter", "978-0-7475-3269-9", 1997);
        Book book2 = new Book("1984", "978-0-452-28423-4", 1949);
        Book book3 = new Book("Pride and Prejudice", "978-0-14-143951-8", 1813);

        // Assign authors to books (Aggregation)
        book1.AssignAuthor(author1);
        book2.AssignAuthor(author2);
        book3.AssignAuthor(author3);

        // Create library and add books
        Library library = new Library();
        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        // Display all books
        library.DisplayAllBooks();

        Console.WriteLine("\nNote: Book and Author have AGGREGATION relationship");
        Console.WriteLine("(They can exist independently of each other)");
    }
}
}
