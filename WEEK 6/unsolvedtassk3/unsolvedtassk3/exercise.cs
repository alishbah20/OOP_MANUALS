using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk3
{

    public class Exercise
    {
        public string Name { get; set; }
        public string MuscleGroup { get; set; }
        private List<Set> sets;

        public Exercise(string name, string muscleGroup)
        {
            Name = name;
            MuscleGroup = muscleGroup;
            sets = new List<Set>();
        }

        public void AddSet(int repetitions, double weight)
        {
            int setNumber = sets.Count + 1;
            Set newSet = new Set(setNumber, repetitions, weight);
            sets.Add(newSet);
            Console.WriteLine($"  Added Set {setNumber}: {repetitions} reps x {weight} kg");
        }

        public void DisplayExercise()
        {
            Console.WriteLine($"\n  ▶ {Name} ({MuscleGroup})");
            if (sets.Count == 0)
            {
                Console.WriteLine("    No sets recorded yet");
            }
            else
            {
                foreach (Set set in sets)
                {
                    set.DisplaySet();
                }
                Console.WriteLine($"    Total Volume: {GetTotalVolume()} kg");
            }
        }

        public int GetTotalVolume()
        {
            int total = 0;
            foreach (Set set in sets)
            {
                total += set.GetVolume();
            }
            return total;
        }

        public int GetSetCount()
        {
            return sets.Count;
        }
    }
}
