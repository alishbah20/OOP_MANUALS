using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask4
{
    class student
    {
        public string name;
        public student(string n)
        {
            name = n;
        }
        public student( student s) {
            name = s.name;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            student s1 = new student("alishbah");
            student s2 = new student("s1");
            s2.name = "fatimma";
            Console.WriteLine(s1.name);
            Console.WriteLine(s2.name);
        }
    }
}
