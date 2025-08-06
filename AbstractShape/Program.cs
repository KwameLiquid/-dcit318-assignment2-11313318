using System;

namespace AbstractShape
{
    // Abstract base class
    abstract class Shape
    {
        public abstract double GetArea();
    }

    // Circle class
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Rectangle class
    class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        public override double GetArea()
        {
            return Length * Width;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Abstract Shape Area Calculator";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== SHAPE AREA CALCULATOR ===\n");
            Console.ResetColor();

            // Circle
            Circle myCircle = new Circle(5.2);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Circle with radius {myCircle.Radius} has area: {Math.Round(myCircle.GetArea(), 2)}");

            // Rectangle
            Rectangle myRect = new Rectangle(4.0, 6.5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Rectangle with length {myRect.Length} and width {myRect.Width} has area: {Math.Round(myRect.GetArea(), 2)}");

            Console.ResetColor();
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}