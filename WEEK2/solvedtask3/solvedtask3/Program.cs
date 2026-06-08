using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask3
{
    class student
    {
        public string name;
        public student(string n)
        {
            name = n;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            student s = new student("alishbah");
            Console.WriteLine(s.name);
        }
    }
}
