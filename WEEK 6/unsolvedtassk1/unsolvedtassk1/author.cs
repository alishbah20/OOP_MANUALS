using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk1
{
    public class Author
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Nationality { get; set; }

        public Author(string name, string email, string nationality)
        {
            Name = name;
            Email = email;
            Nationality = nationality;
        }

        public void DisplayAuthorInfo()
        {
            Console.WriteLine($"Author: {Name} | Email: {Email} | Nationality: {Nationality}");
        }
    }
}
