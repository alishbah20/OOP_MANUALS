using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtask_2
{
    class Student
    {
        public string sname;
        public float matricmarks;
        public float fscmarks;
        public float ecatmarks;
        public float aggregate;
        public Student()
        {
            Console.WriteLine("Default constructor");
        }

        public Student(Student s)
        {
            sname = s.sname;
            matricmarks = s.matricmarks;
            fscmarks = s.fscmarks;
            ecatmarks = s.ecatmarks;
            aggregate = s.aggregate;


        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.sname = "Alishba";
            s1.matricmarks = 1000;
            Student s2 = new Student(s1);
            Console.WriteLine(s1.sname);
            Console.WriteLine(s2.sname);

        }
    }
}

