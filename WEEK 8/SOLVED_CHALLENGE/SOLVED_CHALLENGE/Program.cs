using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLVED_CHALLENGE
{
    using System;

    class Student
    {
        public string name;
        public string session;
        public bool isDayScholar;
        public int EntryTestMarks;
        public int HSMarks;

        public double calculateMerit()
        {
            double merit = 0.0;

            return merit;
        }
    }

    class Hostelite : Student
    {
        public int RoomNumber;
        public bool isFridgeAvailable;
        public bool isInternetAvailable;

        public int getHostelFee()
        {
            int fee = 0;

            return fee;
        }
    }

    class DayScholar : Student
    {
        public string pickUpPoint;
        public int busNo;
        public int pickUpDistance;

        public int getBusFee()
        {
            int fee = 0;

            return fee;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            DayScholar std1 = new DayScholar();
            std1.name = "Ahmad";
            std1.busNo = 1;
            Console.WriteLine(std1.name + " is Allocated Bus " + std1.busNo);
            Console.ReadKey();


            Hostelite std2 = new Hostelite();
            std2.name = "Ahmad";
            std2.RoomNumber = 12;
            Console.WriteLine(std2.name + " is Allocated Room " + std2.RoomNumber);
            Console.ReadKey();
        }
    }
}
