using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F2
{
class Program
        {
            static void Main(string[] args)
            {
                string path = "D:\\sem2\\OOP LAB\\WEEK1\\LAB 04\\F2";

                if (File.Exists(path))
                {
                    StreamReader file = new StreamReader(path);
                    string line;

                    while ((line = file.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }

                    file.Close();
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }

                Console.ReadLine();
            }
        }
    
    
}
