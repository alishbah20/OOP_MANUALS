using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk3
{

    class FitnessProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== FITNESS APPLICATION - WORKOUT TRACKING ===\n");

            // Create a workout routine
            WorkoutRoutine chestDay = new WorkoutRoutine("Chest Day", "Intermediate");

            // Create exercises
            Exercise benchPress = new Exercise("Bench Press", "Chest");
            Exercise inclinePress = new Exercise("Incline Press", "Upper Chest");
            Exercise dumbbellFly = new Exercise("Dumbbell Fly", "Chest");

            // Add sets to exercises
            Console.WriteLine("Setting up Bench Press:");
            benchPress.AddSet(12, 60);
            benchPress.AddSet(10, 70);
            benchPress.AddSet(8, 80);
            benchPress.AddSet(6, 90);

            Console.WriteLine("\nSetting up Incline Press:");
            inclinePress.AddSet(10, 50);
            inclinePress.AddSet(8, 60);
            inclinePress.AddSet(8, 65);

            Console.WriteLine("\nSetting up Dumbbell Fly:");
            dumbbellFly.AddSet(12, 15);
            dumbbellFly.AddSet(10, 20);
            dumbbellFly.AddSet(10, 20);

            // Add exercises to workout routine
            Console.WriteLine("\n--- Building Workout Routine ---");
            chestDay.AddExercise(benchPress);
            chestDay.AddExercise(inclinePress);
            chestDay.AddExercise(dumbbellFly);

            // Display complete workout
            chestDay.DisplayWorkout();

            Console.WriteLine("\nNote: WorkoutRoutine → Exercise → Set forms COMPOSITION relationship");
            Console.WriteLine("(If routine is deleted, exercises and sets are also deleted)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
       

