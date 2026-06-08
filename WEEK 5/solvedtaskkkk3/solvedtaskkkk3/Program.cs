using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtaskkkk3
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s = StudentUI.takeStudentInput();
            StudentDL.addStudent(s);

            Console.WriteLine("\nStudent Added Successfully\n");

            foreach (Student st in StudentDL.getStudents())
            {
                StudentUI.displayStudent(st);
            }
            Console.ReadKey();
        }
    }

}
