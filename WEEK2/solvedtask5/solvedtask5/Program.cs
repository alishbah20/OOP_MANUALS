using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask5
{
    class student
    {
        public string name;
        
        
    }
    class Program
    {
        static void Main(string[] args)
        {
            student student = new student();
            student.name = "alishbah";
            student student2 = new student();
            student2.name = "alisha";


            Console.WriteLine(student.name);
            Console.WriteLine(student2.name);
        }
    }
}
