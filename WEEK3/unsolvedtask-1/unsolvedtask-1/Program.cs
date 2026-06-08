using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtask_1
{
    class Character
    {
        public string Name;
        public int Health;
        public int Attack;

        
        public Character(string n, int h, int a)
        {
            Name = n;
            Health = h;
            Attack = a;
        }

        
        public Character(Character c)
        {
            Name = c.Name;
            Health = c.Health;
            Attack = c.Attack;
        }

        
        public void AttackEnemy(Character enemy)
        {
            enemy.Health = enemy.Health - Attack;
            Console.WriteLine(Name + " attacks " + enemy.Name +
            " -> " + enemy.Name + " Health: " + enemy.Health);
        }
    }

    class Program
    {
        static void Main()
        {
            Character warrior = new Character("Warrior", 100, 20);
            Character ninja = new Character("Ninja", 90, 15);

            Console.WriteLine("--- BATTLE STARTED ---");

            warrior.AttackEnemy(ninja);
            ninja.AttackEnemy(warrior);

            Character clone = new Character(warrior);

            Console.WriteLine("Clone Warrior joins battle");

            clone.AttackEnemy(ninja);

            if (ninja.Health <= 0)
            {
                Console.WriteLine("Ninja defeated");
                Console.WriteLine("Winner: Warrior");
            }
        }
    }
}