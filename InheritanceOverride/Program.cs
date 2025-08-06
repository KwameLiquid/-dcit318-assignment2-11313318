using System;

namespace InheritanceOverride
{
    // Base class
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic animal sound...");
        }
    }

    // Derived class: Dog
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("🐶 Dog says: Bark!");
        }
    }

    // Derived class: Cat
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("🐱 Cat says: Meow!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Inheritance and Method Overriding Demo";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== ANIMAL SOUND SIMULATOR ===\n");
            Console.ResetColor();

            Animal genericAnimal = new Animal();
            Dog myDog = new Dog();
            Cat myCat = new Cat();

            Console.Write("Generic Animal: ");
            genericAnimal.MakeSound();

            Console.Write("Dog: ");
            myDog.MakeSound();

            Console.Write("Cat: ");
            myCat.MakeSound();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
