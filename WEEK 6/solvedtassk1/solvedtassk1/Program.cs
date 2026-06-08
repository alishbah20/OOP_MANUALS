using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solvedtassk1
{
    public class Engine
    {
        public string Type;
        public Engine(string type)
        {
            Type = type;
        }
    }

    public class Car
    {
        public Engine Engine; 
        public Engine Engine; 
        public Engine Engine; 
        public Car(Engine engine)
        {
            Engine = engine;
        }
        public void Crush()
        {
            Console.WriteLine("Car crushed, including the engine ({0})", Engine.Type);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Engine engine = new Engine("V8");
            Car car = new Car(engine);
            car.Crush();
        }
    }

}
