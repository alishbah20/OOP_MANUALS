using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolveddtask1
{
    
        class Program
        {
            static void Main()
            {
                MyLine line = null;
                int choice;
                do
                {
                    Console.WriteLine("\n1. Make a Line");
                    Console.WriteLine("2. Update the begin point");
                    Console.WriteLine("3. Update the end point");
                    Console.WriteLine("4. Show the begin Point");
                    Console.WriteLine("5. Show the end point");
                    Console.WriteLine("6. Get the Length of the line");
                    Console.WriteLine("7. Get the Gradient of the Line");
                    Console.WriteLine("8. Find the distance of begin point from zero coordinates");
                    Console.WriteLine("9. Find the distance of end point from zero coordinates");
                    Console.WriteLine("10. Exit");
                    Console.Write("Enter choice: ");
                    choice = int.Parse(Console.ReadLine());

                    if (choice == 1)
                    {
                        Console.Write("Enter begin point x: ");
                        int bx = int.Parse(Console.ReadLine());
                        Console.Write("Enter begin point y: ");
                        int by = int.Parse(Console.ReadLine());
                        Console.Write("Enter end point x: ");
                        int ex = int.Parse(Console.ReadLine());
                        Console.Write("Enter end point y: ");
                        int ey = int.Parse(Console.ReadLine());
                        line = new MyLine(new MyPoint(bx, by), new MyPoint(ex, ey));
                        Console.WriteLine("Line created!");
                    }
                    else if (choice == 6 && line != null) Console.WriteLine($"Length of line: {line.getLength():0.00}");
                    else if (choice == 7 && line != null) Console.WriteLine($"Gradient of line: {line.getGradient():0.00}");
                    else if (choice == 8 && line != null) Console.WriteLine($"Distance of begin from origin: {line.getBegin().distanceFromZero():0.00}");
                    else if (choice == 9 && line != null) Console.WriteLine($"Distance of end from origin: {line.getEnd().distanceFromZero():0.00}");
                    else if (choice == 10) break;
                    else if (line == null) Console.WriteLine("Please create a line first!");
                } while (choice != 10);
            }
        }
    
}
