using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk3
{


    public class WorkoutRoutine
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Difficulty { get; set; }
        private List<Exercise> exercises;

        public WorkoutRoutine(string name, string difficulty)
        {
            Name = name;
            Date = DateTime.Now;
            Difficulty = difficulty;
            exercises = new List<Exercise>();
        }

        public void AddExercise(Exercise exercise)
        {
            exercises.Add(exercise);
            Console.WriteLine($"Added exercise '{exercise.Name}' to routine '{Name}'");
        }

        public void DisplayWorkout()
        {
           
            Console.WriteLine($"\n{new string('=', 50)}");
            Console.WriteLine($"WORKOUT: {Name}");
            Console.WriteLine($"Date: {Date.ToShortDateString()}");
            Console.WriteLine($"Difficulty: {Difficulty}");
            Console.WriteLine($"Total Exercises: {exercises.Count}");
            Console.WriteLine($"{new string('=', 50)}");

            if (exercises.Count == 0)
            {
                Console.WriteLine("No exercises in this routine yet");
            }
            else
            {
                foreach (Exercise exercise in exercises)
                {
                    exercise.DisplayExercise();
                }

                Console.WriteLine($"\n📊 WORKOUT SUMMARY:");
                Console.WriteLine($"  Total Exercises: {exercises.Count}");
                int totalSets = 0;
                int totalVolume = 0;
                foreach (Exercise ex in exercises)
                {
                    totalSets += ex.GetSetCount();
                    totalVolume += ex.GetTotalVolume();
                }
                Console.WriteLine($"  Total Sets: {totalSets}");
                Console.WriteLine($"  Total Volume: {totalVolume} kg");
            }
        }
    }
}
