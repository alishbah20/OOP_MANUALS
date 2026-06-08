using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNSOLVEDTASK_5
{
   
        class Book
        {
            public string title;
            public string author;
            public int pages;
            public List<string> chapters = new List<string>();
            public int bookMark;
            public int price;
            public bool isAvailable;

            public bool IsBookAvailable()
            {
                return isAvailable;
            }

            public string GetChapter(int num)
            {
                return chapters[num];
            }

            public int GetBookMark()
            {
                return bookMark;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Book b = new Book();

                b.title = "OOP";
                b.author = "ABC";
                b.chapters.Add("Intro");
                b.chapters.Add("Classes");

                Console.WriteLine("Book: " + b.title);
                Console.WriteLine("Chapter 1: " + b.GetChapter(0));

                Console.ReadKey();
            }
        }
    }