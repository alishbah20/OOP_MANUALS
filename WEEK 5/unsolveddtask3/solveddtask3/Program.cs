using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask3
{
   

        class Program
        {
            static void Main(string[] args)
            {
                // Sample data
                Database.subjects.Add(new Subject("CS101", 3));
                Database.subjects.Add(new Subject("CS102", 3));
                Database.subjects.Add(new Subject("MATH101", 3));

                while (true)
                {
                    Console.WriteLine("\n1. Add Subject\n2. Add Degree Program\n3. Add Student\n4. Generate Merit\n5. Registered Students\n6. Students by Degree\n7. Register Subjects\n8. Generate Fees\n9. Exit");
                    Console.Write("Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    if (choice == 1) UI.AddSubject();
                    else if (choice == 2) UI.AddProgram();
                    else if (choice == 3) UI.AddStudent();
                    else if (choice == 4) { Database.GenerateMerit(); Console.WriteLine("Merit generated!"); UI.ShowRegistered(); }
                    else if (choice == 5) UI.ShowRegistered();
                    else if (choice == 6) UI.ShowDegreeStudents();
                    else if (choice == 7) UI.RegisterSubjects();
                    else if (choice == 8) UI.GenerateFees();
                    else break;

                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                }
            }
        }
    
}
