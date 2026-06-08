using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CHALLENGE_01
{
  

class Bicycle
    {
        public int cadence;
        public int gear;
        public int speed;

        public Bicycle(int cadence, int speed, int gear)
        {
            this.cadence = cadence;
            this.speed = speed;
            this.gear = gear;
        }

        public void setCadence(int cadence)
        {
            this.cadence = cadence;
        }
    }

    class MountainBike : Bicycle
    {
        public int seatHeight;

        public MountainBike(int seatHeight, int cadence, int speed, int gear)
            : base(cadence, speed, gear)
        {
            this.seatHeight = seatHeight;
        }

        public void setGear(int gear)
        {
            this.gear = gear;
        }

        public void applyBrake(int decrement)
        {
            speed -= decrement;
        }

        public void speedUp(int increment)
        {
            speed += increment;
        }

        public void setSeatHeight(int seatHeight)
        {
            this.seatHeight = seatHeight;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MountainBike mb = new MountainBike(5, 60, 20, 3);
            mb.speedUp(10);
            Console.WriteLine("MountainBike Speed: " + mb.speed);
            Console.ReadKey();
        }
    }

}
