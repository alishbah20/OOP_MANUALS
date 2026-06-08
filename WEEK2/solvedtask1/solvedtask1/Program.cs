using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask1
{
    class student
    {
        public string name;
    }
     class Program
    {
        static void Main(string[] args)
        {
            student s = new student();
            s.name = "Test";
            Console.WriteLine(s.name);
        }
    }
}
