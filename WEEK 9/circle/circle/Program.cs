using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace circle
{
    using System;

    public class Circle
    {
        protected double radius;
        protected string color;

        public Circle()
        {
            radius = 1.0;
            color = "red";
        }

        public Circle(double radius)
        {
            this.radius = radius;
            
        }

        public Circle(double radius, string color)
        {
            this.radius = radius;
            this.color = color;
        }

        public double GetRadius()
        {
            return radius;
        }

        public void SetRadius(double radius)
        {
            this.radius = radius;
        }

        public string GetColor()
        {
            return color;
        }

        public void SetColor(string color)
        {
            this.color = color;
        }

        public double GetArea()
        {
            return Math.PI * radius * radius;
        }

        public  string ToString()
        {
            return "Circle[radius=" + radius + ", color=" + color + "]";
        }
    }

    public class Cylinder : Circle
    {
        protected double height;

        public Cylinder()
        {
            height = 1.0;
        }

        public Cylinder(double radius) : base(radius)
        {
            height = 1.0;
        }

        public Cylinder(double radius, double height) : base(radius)
        {
            this.height = height;
        }

        public Cylinder(double radius, double height, string color) : base(radius, color)
        {
            this.height = height;
        }

        public double GetHeight()
        {
            return height;
        }

        public void SetHeight(double height)
        {
            this.height = height;
        }

        public double GetVolume()
        {
            return GetArea() * height;
        }
    }

    class Program1
    {
        static void Main()
        {
            Cylinder c1 = new Cylinder(); 
            Cylinder c2 = new Cylinder(2.0); 
            Cylinder c3 = new Cylinder(3.0, 5.0, "blue"); 
            c1.SetHeight(4.0);
            c2.SetHeight(6.0);
            Console.WriteLine("Volume of c1 = " + c1.GetVolume());
            Console.WriteLine("Volume of c2 = " + c2.GetVolume());
            Console.WriteLine("Volume of c3 = " + c3.GetVolume());
        }
    }

}
