
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtassk2
{
    public class Document
    {
        private string Title;
        private List<Paragraph> Paragraphs;

        public Document(string title)
        {
            Title = title;
            Paragraphs = new List<Paragraph>();
        }

        public void AddParagraph(string content)
        {
            Paragraphs.Add(new Paragraph(content));
        }

        public void Print()
        {
            Console.WriteLine($"Document: {Title}");
            foreach (Paragraph paragraph in Paragraphs)
            {
                paragraph.Print();
            }
        }
    }

    public class Paragraph
    {
        private string Content;
        public Paragraph(string content)
        {
            Content = content;
        }
        public void Print()
        {
            Console.WriteLine(Content);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Document document = new Document("My Document");
            document.AddParagraph("This is the first paragraph.");
            document.AddParagraph("This is the second paragraph.");
            document.Print();
        }
    }

}
