using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLVEDTASK_9
{
    using System;
    class Student
    {
        public string name;
        public float merit;
        public int fee;
        public Student(string n, float m)
        {
            name = n;
            merit = m;
            fee = 0;
        }
    }
    class Program
    {
        static Student[] s = new Student[100];
        static int count = 0;
        static void Main()
        {
            int ch;
            do
            {
                Console.WriteLine("\n===== STUDENT MANAGEMENT MENU =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show All Students");
                Console.WriteLine("3. Add Fee to Student");
                Console.WriteLine("4. Show Student Fees");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                ch = int.Parse(Console.ReadLine());
                switch (ch)
                {
                    case 1:
                        Console.Write("Enter Name: ");
                        string n = Console.ReadLine();
                        Console.Write("Enter Merit: ");
                        float m = float.Parse(Console.ReadLine());
                        s[count] = new Student(n, m);
                        count++;
                        Console.WriteLine("Student Added Successfully.");
                        break;
                    case 2:
                        Console.WriteLine("\n--- Student List ---");
                        for (int i = 0; i < count; i++)
                        {
                            Console.WriteLine(s[i].name + " | Merit: " + s[i].merit);
                        }
                        break;
                    case 3:
                        Console.Write("Enter Student Name: ");
                        string name = Console.ReadLine();
                        for (int i = 0; i < count; i++)
                        {
                            if (s[i].name == name)
                            {
                                Console.Write("Enter Fee: ");
                                s[i].fee = int.Parse(Console.ReadLine());
                                Console.WriteLine("Fee Added Successfully.");
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("\n--- Fee Details ---");
                        for (int i = 0; i < count; i++)
                        {
                            Console.WriteLine(s[i].name + " | Fee: " + s[i].fee);
                        }
                        break;
                    case 5:
                        Console.WriteLine("Program Ended.");
                        break;
                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }
            } while (ch != 5);
        }
    }
}
