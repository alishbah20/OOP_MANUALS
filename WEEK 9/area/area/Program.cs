using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace area
{
   
        class Shape
        {
            public virtual double Area()
            {
                return 0;
            }
            public virtual string ShapeType()
            {
                return "Shape";
            }
        }
        class Rectangle : Shape
        {
            double width;
            double height;
            public Rectangle(double width, double height)
            {
                this.width = width;
                this.height = height;
            }
            public override double Area()
            {
                return width * height;
            }
            public override string ShapeType()
            {
                return "Rectangle";
            }
        }
        class Square : Shape
        {
            double side;
            public Square(double side)
            {
                this.side = side;
            }
            public override double Area()
            {
                return side * side;
            }
            public override string ShapeType()
            {
                return "Square";
            }
        }
        class Circle : Shape
        {
            double radius;

            public Circle(double radius)
            {
                this.radius = radius;
            }

            public override double Area()
            {
                return Math.PI * radius * radius;
            }

            public override string ShapeType()
            {
                return "Circle";
            }
        }
        class ShapeUI
        {
            public static Rectangle CreateRectangle()
            {
                Console.Write("Enter Width: ");
                double width = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter Height: ");
                double height = Convert.ToDouble(Console.ReadLine());
                return new Rectangle(width, height);
            }
            public static Square CreateSquare()
            {
                Console.Write("Enter Side: ");
                double side = Convert.ToDouble(Console.ReadLine());

                return new Square(side);
            }
            public static Circle CreateCircle()
            {
                Console.Write("Enter radius: ");
                double radius = Convert.ToDouble(Console.ReadLine());
                return new Circle(radius);
            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                List<Shape> shapes = new List<Shape>();

                shapes.Add(ShapeUI.CreateRectangle());
                shapes.Add(ShapeUI.CreateCircle());
                shapes.Add(ShapeUI.CreateSquare());
                shapes.Add(ShapeUI.CreateRectangle());
                shapes.Add(ShapeUI.CreateCircle());
                Console.WriteLine();
                for (int i = 0; i < shapes.Count; i++)
                {
                    Console.WriteLine((i + 1) + ".The shape is " +
                        shapes[i].ShapeType() +
                        " and its area is " +
                        shapes[i].Area());
                }
            }
        }
    
}
