using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNSOLVEDTASK_1
{
  
        class Student
        {
            public string Name;
            public int Age;

            public void ShowStudent()
            {
                Console.WriteLine("Student Name: " + Name);
                Console.WriteLine("Student Age: " + Age);
            }
        }

        class Degree
        {
            public string Title;

            public void ShowDegree()
            {
                Console.WriteLine("Degree: " + Title);
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Student s = new Student();
                s.Name = "AliSHA";
                s.Age = 20;

                Degree d = new Degree();
                d.Title = "BS Computer Science";

                s.ShowStudent();
                d.ShowDegree();

                Console.ReadKey();
            }
        }
    
}
