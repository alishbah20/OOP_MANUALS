using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtaskkkk3
{
    class StudentUI
    {
        public static Student takeStudentInput()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter CGPA: ");
            float cgpa = float.Parse(Console.ReadLine());
            Student s = new Student(name, age, cgpa);

            return s;
        }

        public static void displayStudent(Student s)
        {
            Console.WriteLine("Name: " + s.name);
            Console.WriteLine("Age: " + s.age);
            Console.WriteLine("CGPA: " + s.cgpa);
        }
    }

}
