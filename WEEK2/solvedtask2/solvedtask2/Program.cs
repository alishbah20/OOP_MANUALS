using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask2
{
    class student
    {
        public string name;
        public student ()
        {
            name = "Default name";
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            student s = new student();
           
            Console.WriteLine(s.name);
        }
    }
}
