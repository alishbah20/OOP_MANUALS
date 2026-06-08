using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtaskkkk3
{
    class StudentDL
    {
        public static List<Student> students = new List<Student>();

        public static void addStudent(Student s)
        {
            students.Add(s);
        }

        public static List<Student> getStudents()
        {
            return students;
        }
    }

}
