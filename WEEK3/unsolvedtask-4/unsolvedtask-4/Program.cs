using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtask_4
{

    class Astronaut
    {
        public string Name;
        public int Oxygen;
        public int Stamina;
        public bool IsConscious;

        public Astronaut(string name)
        {
            Name = name;
            Oxygen = 100;
            Stamina = 60;
            IsConscious = true;
        }

        public void ShowStatus()
        {
            string state = IsConscious ? "Conscious" : "Unconscious";
            Console.WriteLine(Name + " -> Oxygen: " + Oxygen + "  Stamina: " + Stamina + "  " + state);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- SPACE MISSION STARTED ---\n");

            Astronaut Alisha = new Astronaut("AliSHA");
            Astronaut sara = new Astronaut("Sara");
            Astronaut AIRA = new Astronaut("AIRA");
            Astronaut zara = new Astronaut("Zara");

            
            Console.WriteLine("Cycle 1");

            Alisha.Oxygen += 15;
            Console.WriteLine("Alisha refilled oxygen. Oxygen +15");

            sara.Oxygen -= 25;
            Console.WriteLine("Sara hit by meteor. Oxygen -25");

            AIRA.Stamina += 10;
            Console.WriteLine("AIRA took break. Stamina +10");

            zara.Stamina -= 15;
            Console.WriteLine("Zara equipment failure. Stamina -15");

            Console.WriteLine();

            Console.WriteLine("Cycle 2");

            Console.WriteLine("Alisha smooth cycle. No change");

            sara.Oxygen += 15;
            Console.WriteLine("Sara refilled oxygen. Oxygen +15");

            AIRA.Oxygen -= 25;
            Console.WriteLine("AIRA meteor hit. Oxygen -25");

            zara.Stamina += 10;
            Console.WriteLine("Zara took break. Stamina +10");

            Console.WriteLine("\n--- FINAL RESULTS ---");

            Alisha.ShowStatus();
            sara.ShowStatus();
            AIRA.ShowStatus();
            zara.ShowStatus();
        }
    }
}
