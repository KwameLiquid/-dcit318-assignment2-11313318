using System;

namespace InterfaceMovable
{
    // Interface
    interface IMovable
    {
        void Move();
    }

    // Car class
    class Car : IMovable
    {
        public void Move()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("🚗 Car is moving smoothly on the highway.");
            Console.ResetColor();
        }
    }

    // Bicycle class
    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("🚴 Bicycle is pedaling through the park.");
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Interface IMovable Demo";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== MOVEMENT DEMONSTRATION ===\n");
            Console.ResetColor();

            IMovable myCar = new Car();
            IMovable myBike = new Bicycle();

            myCar.Move();
            myBike.Move();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
