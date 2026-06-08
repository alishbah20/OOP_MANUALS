using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CHALLENGE_02
{
    using System;

    
    class Circle
    {
       
        protected double radius = 1.0;
        protected string color = "red";

        
        public Circle() { }

        public Circle(double r)
        {
            radius = r;
        }

        public Circle(double r, string c)
        {
            radius = r;
            color = c;
        }

      
        public double GetRadius()
        {
            return radius;
        }

        public void SetRadius(double r)
        {
            radius = r;
        }

        public string GetColor()
        {
            return color;
        }

        public void SetColor(string c)
        {
            color = c;
        }

       
        public double GetArea()
        {
            return 3.14 * radius * radius;
        }

        
        public override string ToString()
        {
            return "Circle[radius=" + radius + ", color=" + color + "]";
        }
    }

    
    class Cylinder : Circle
    {
        private double height = 1.0;

       
        public Cylinder() { }

        public Cylinder(double r) : base(r) { }

        public Cylinder(double r, double h) : base(r)
        {
            height = h;
        }

        public Cylinder(double r, double h, string c) : base(r, c)
        {
            height = h;
        }

        
        public double GetHeight()
        {
            return height;
        }

        public void SetHeight(double h)
        {
            height = h;
        }

        
        public double GetVolume()
        {
            return GetArea() * height;
        }
    }

    
    class Program
    {
        static void Main()
        {
            Cylinder c = new Cylinder(5.0, 10.0, "blue");

            Console.WriteLine(c.ToString());
            Console.WriteLine("Radius: " + c.GetRadius());
            Console.WriteLine("Height: " + c.GetHeight());
            Console.WriteLine("Area: " + c.GetArea());
            Console.WriteLine("Volume: " + c.GetVolume());
        }
    }
}
