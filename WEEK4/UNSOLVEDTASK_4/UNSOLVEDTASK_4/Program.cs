using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNSOLVEDTASK_4
{
   
    
        class Student
        {
            public string name;
            public int rollNumber;
            public float cgpa;
            public int matricMarks;
            public int fscMarks;
            public int ecatMarks;

            public float CalculateMerit()
            {
                return (matricMarks * 0.3f) + (fscMarks * 0.3f) + (ecatMarks * 0.4f);
            }

            public bool IsEligibleForScholarship(float merit)
            {
                return merit > 80;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Student s = new Student();

                s.name = "Ali";
                s.matricMarks = 900;
                s.fscMarks = 850;
                s.ecatMarks = 300;

                float merit = s.CalculateMerit();

                Console.WriteLine("Merit: " + merit);
                Console.WriteLine("Scholarship Eligible: " + s.IsEligibleForScholarship(merit));

                Console.ReadKey();
            }
        }
    }