using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask_1
{
    class Student
    {
        public string sname;
        public float matricmarks;
        public float fscmarks;
        public float ecatmarks;
        public float aggregate;
        
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Student s2 = new Student();
            s1.sname = "Alishba";
            s1.sname = "b";
            s2 = s1;
            s2.sname = "c";

            Console.WriteLine(s1.sname);
            Console.ReadLine();

        }


    }

}
