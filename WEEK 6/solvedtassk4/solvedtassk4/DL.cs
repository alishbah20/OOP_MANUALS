using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtassk4
{
    public class SubjectDL
    {
        public static List<Subject> subjectList = new List<Subject>();

        public static void addSubjectIntoList(Subject s)
        {
            subjectList.Add(s);
        }

        public static Subject isSubjectExists(string type)
        {
            foreach (Subject s in subjectList)
            {
                if (s.type == type)
                    return s;
            }
            return null;
        }
    }

    public class DegreeProgramDL
    {
        public static List<DegreeProgram> programList = new List<DegreeProgram>();

        public static void addIntoDegreeList(DegreeProgram d)
        {
            programList.Add(d);
        }

        public static DegreeProgram isDegreeExists(string degreeName)
        {
            foreach (DegreeProgram d in programList)
            {
                if (d.degreeName == degreeName)
                    return d;
            }
            return null;
        }
    }

    public class StudentDL
    {
        public static List<Student> studentList = new List<Student>();

        public static void addIntoStudentList(Student s)
        {
            studentList.Add(s);
        }

        public static Student StudentPresent(string name)
        {
            foreach (Student s in studentList)
            {
                if (name == s.name && s.regDegree != null)
                    return s;
            }
            return null;
        }

        public static List<Student> sortStudentsByMerit()
        {
            foreach (Student s in studentList)
            {
                s.calculateMerit();
            }
            return studentList.OrderByDescending(o => o.merit).ToList();
        }

        public static void giveAdmission(List<Student> sortedStudentList)
        {
            foreach (Student s in sortedStudentList)
            {
                foreach (DegreeProgram d in s.preferences)
                {
                    if (d.seats > 0 && s.regDegree == null)
                    {
                        s.regDegree = d;
                        d.seats--;
                        break;
                    }
                }
            }
        }
    }

}
