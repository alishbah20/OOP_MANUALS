using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace animal
{
        class Animal
        {
            protected string name;
            public Animal(string name)
            {
                this.name = name;
            }
            public override string ToString()
            {
                return "Animal [ name = \"" + name + "\" ]";
            }
        }
        class Mammal : Animal
        {
            public Mammal(string name) : base(name)
            {
            }
            public override string ToString()
            {
                return "Mamma [ " + base.ToString() + " ]";
            }
        }
        class Cat : Mammal
        {
            public Cat(string name) : base(name)
            {
            }
            public void greets()
            {
                Console.WriteLine("Meow");
            }
            public override string ToString()
            {
                return "Cat [ " + base.ToString() + " ]";
            }
        }
        class Dog : Mammal
        {
            public Dog(string name) : base(name)
            {
            }
            public void greets()
            {
                Console.WriteLine("Woof");
            }
            public void greets(Dog another)
            {
                Console.WriteLine("Woooof");
            }
            public override string ToString()
            {
                return "Dog [ " + base.ToString() + " ] ";
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Cat c1 = new Cat("Kitty");
                Cat c2 = new Cat("Tom");

                Dog d1 = new Dog("Bruno");
                Dog d2 = new Dog("Rocky");

                c1.greets();
                c2.greets();

                d1.greets();
                d1.greets(d2);

                Console.WriteLine(c1.ToString());
                Console.WriteLine(c2.ToString());

                Console.WriteLine(d1.ToString());
                Console.WriteLine(d2.ToString());
            }
        }
    
}

