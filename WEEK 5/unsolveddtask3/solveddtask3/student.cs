using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solveddtask3
{
   
        public class Subject
        {
            public string code;
            public int creditHours;
            public Subject(string code, int creditHours) { this.code = code; this.creditHours = creditHours; }
        }

        public class DegreeProgram
        {
            public string title;
            public int seats;
            public List<Subject> subjects = new List<Subject>();
            public DegreeProgram(string title, int seats) { this.title = title; this.seats = seats; }
            public int TotalCredits() { int total = 0; foreach (Subject s in subjects) total += s.creditHours; return total; }
            public bool AddSubject(Subject s) { if (TotalCredits() + s.creditHours <= 20) { subjects.Add(s); return true; } return false; }
            public bool HasSubject(string code) { foreach (Subject s in subjects) if (s.code == code) return true; return false; }
        }

        public class Student
        {
            public string name;
            public double fscMarks, ecatMarks;
            public List<DegreeProgram> preferences = new List<DegreeProgram>();
            public DegreeProgram registeredDegree;
            public List<Subject> registeredSubjects = new List<Subject>();
            public double Merit { get { return (fscMarks * 0.6) + (ecatMarks * 0.4); } }

            public Student(string name, double fsc, double ecat) { this.name = name; this.fscMarks = fsc; this.ecatMarks = ecat; }
            public void AddPreference(DegreeProgram dp) { preferences.Add(dp); }
            public int TotalCredits() { int total = 0; foreach (Subject s in registeredSubjects) total += s.creditHours; return total; }
            public bool RegisterSubject(Subject s) { if (registeredDegree == null || !registeredDegree.HasSubject(s.code) || TotalCredits() + s.creditHours > 9) return false; registeredSubjects.Add(s); return true; }
            public double Fee() { return TotalCredits() * 5000; }
        }

        public static class Database
        {
            public static List<Subject> subjects = new List<Subject>();
            public static List<DegreeProgram> programs = new List<DegreeProgram>();
            public static List<Student> students = new List<Student>();

            public static void GenerateMerit()
            {
                students.Sort((a, b) => b.Merit.CompareTo(a.Merit));
                foreach (Student s in students)
                    foreach (DegreeProgram dp in s.preferences)
                        if (dp.seats > 0) { s.registeredDegree = dp; dp.seats--; break; }
            }
        }
    
}
