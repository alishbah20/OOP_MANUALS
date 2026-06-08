using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask3
{
    
        public static class UI
        {
            public static void AddSubject()
            {
                Console.Write("Code: "); string code = Console.ReadLine();
                Console.Write("Credit Hours: "); int hours = int.Parse(Console.ReadLine());
                Database.subjects.Add(new Subject(code, hours));
                Console.WriteLine("Subject added!");
            }

            public static void AddProgram()
            {
                Console.Write("Title: "); string title = Console.ReadLine();
                Console.Write("Seats: "); int seats = int.Parse(Console.ReadLine());
                DegreeProgram dp = new DegreeProgram(title, seats);
                while (true)
                {
                    Console.Write("Subject Code (or 'done'): ");
                    string code = Console.ReadLine();
                    if (code == "done") break;
                    Subject s = Database.subjects.Find(x => x.code == code);
                    if (s == null) Console.WriteLine("Not found!");
                    else if (dp.AddSubject(s)) Console.WriteLine("Added!");
                    else Console.WriteLine("Credit limit exceeded (max 20)!");
                }
                Database.programs.Add(dp);
                Console.WriteLine("Program added!");
            }

            public static void AddStudent()
            {
                Console.Write("Name: "); string name = Console.ReadLine();
                Console.Write("FSC Marks: "); double fsc = double.Parse(Console.ReadLine());
                Console.Write("ECAT Marks: "); double ecat = double.Parse(Console.ReadLine());
                Student s = new Student(name, fsc, ecat);
                foreach (DegreeProgram dp in Database.programs)
                    Console.WriteLine($"- {dp.title} (Seats: {dp.seats})");
                while (true)
                {
                    Console.Write("Preference (or 'done'): ");
                    string title = Console.ReadLine();
                    if (title == "done") break;
                    DegreeProgram dp = Database.programs.Find(x => x.title.ToLower() == title.ToLower());
                    if (dp != null) s.AddPreference(dp);
                    else Console.WriteLine("Not found!");
                }
                Database.students.Add(s);
                Console.WriteLine("Student added!");
            }

            public static void ShowRegistered()
            {
                foreach (Student s in Database.students)
                    if (s.registeredDegree != null)
                        Console.WriteLine($"{s.name} - {s.registeredDegree.title} (Merit: {s.Merit})");
            }

            public static void ShowDegreeStudents()
            {
                Console.Write("Degree Title: ");
                string title = Console.ReadLine();
                foreach (Student s in Database.students)
                    if (s.registeredDegree != null && s.registeredDegree.title.ToLower() == title.ToLower())
                        Console.WriteLine($"{s.name} - Merit: {s.Merit}");
            }

            public static void RegisterSubjects()
            {
                Console.Write("Student Name: ");
                string name = Console.ReadLine();
                Student s = Database.students.Find(x => x.name.ToLower() == name.ToLower());
                if (s == null || s.registeredDegree == null) { Console.WriteLine("Student not found or not registered!"); return; }
                foreach (Subject sub in s.registeredDegree.subjects)
                    Console.WriteLine($"{sub.code} ({sub.creditHours} hrs)");
                while (true)
                {
                    Console.Write("Subject Code (or 'done'): ");
                    string code = Console.ReadLine();
                    if (code == "done") break;
                    Subject sub = Database.subjects.Find(x => x.code == code);
                    if (sub == null) Console.WriteLine("Not found!");
                    else if (s.RegisterSubject(sub)) Console.WriteLine("Registered!");
                    else Console.WriteLine("Cannot register (credit limit 9 hrs or subject not in program)!");
                }
            }

            public static void GenerateFees()
            {
                foreach (Student s in Database.students)
                    if (s.registeredDegree != null)
                        Console.WriteLine($"{s.name}: {s.TotalCredits()} credits = Rs. {s.Fee()}");
            }
        }
    
}
