using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
                string path = "D:\\sem2\\OOP LAB\\WEEK1\\LAB 04\\F3";

                StreamWriter filevariable = new StreamWriter(path, true);

                filevariable.WriteLine("Hello");
                filevariable.Flush();
                filevariable.Close();

               
            
        }
    }
    
}
