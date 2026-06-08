using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtaskk4
{
    class Program
    {
        static void Main()
        {
            int option;
            do
            {
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. Search Book");
                Console.WriteLine("4. Exit");
                option = int.Parse(Console.ReadLine());

                if (option == 1)
                {
                    BookBL b = BookUI.takeInput();
                    BookDL.addBook(b);
                }
                else if (option == 2)
                {
                    foreach (BookBL b in BookDL.books)
                        BookUI.showBook(b);
                }
                else if (option == 3)
                {
                    Console.Write("Enter Title: ");
                    string title = Console.ReadLine();
                    BookBL b = BookDL.searchBook(title);
                    if (b != null)
                        BookUI.showBook(b);
                    else
                        Console.WriteLine("Book Not Found");
                }
            } while (option != 4);

        }
    }
}
