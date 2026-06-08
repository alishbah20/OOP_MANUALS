using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtaskk1
{
    class Student
    {
        public string name;
        public static int studentCount = 0;

        public Student(string name)
        {
            this.name = name;
            studentCount++;

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Sara");
            Student s2 = new Student("Ahmed");
            Student s3 = new Student("Ali");

            Console.WriteLine("Total Students: " + Student.studentCount);
        }
    }

}
