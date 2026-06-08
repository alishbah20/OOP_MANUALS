using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk3
{
    public class Set
    {
        public int SetNumber { get; set; }
        public int Repetitions { get; set; }
        public double Weight { get; set; }

        public Set(int setNumber, int repetitions, double weight)
        {
            SetNumber = setNumber;
            Repetitions = repetitions;
            Weight = weight;
        }

        public void DisplaySet()
        {
            Console.WriteLine($"  Set {SetNumber}: {Repetitions} reps @ {Weight} kg");
        }

        public int GetVolume()
        {
            return (int)(Repetitions * Weight);
        }
    }
}
