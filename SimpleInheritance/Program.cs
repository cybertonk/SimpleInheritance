using System;

namespace Inheritance
{
    // base class
    class Animal
    {
        public string name;

        public Animal()
        {
            name = "";
        }

        public Animal(string name)
        {
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine($"I am an animal, my name is {name}");
        }
    }

    
    // FIRST DERIVED CLASS
    class Cat : Animal
    {
        public string breed;
        public int age;
        public string color;

        public Cat() : base()
        {
            breed = "";
            age = 0;
            color = "";
        }

        public Cat(string name, string breed, int age, string color)
            : base(name)
        {
            this.breed = breed;
            this.age = age;
            this.color = color;
        }

        public void displayCat()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Breed: {breed}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Color: {color}");
        }
    }

    
    // SECOND DERIVED CLASS
    class Dog : Animal
    {
        public string breed;
        public int age;
        public double weight;

        public Dog() : base()
        {
            breed = "";
            age = 0;
            weight = 0.0;
        }

        public Dog(string name, string breed, int age, double weight)
            : base(name)
        {
            this.breed = breed;
            this.age = age;
            this.weight = weight;
        }

        public void displayDog()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Breed: {breed}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Weight: {weight}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Base class object
            Animal myPet = new Animal();
            myPet.name = "Sparky";
            myPet.display();

            
            Console.WriteLine("\nCat using default constructor:");
            Cat cat1 = new Cat();
            cat1.name = "Whiskers";
            cat1.breed = "Tabby";
            cat1.age = 2;
            cat1.color = "Orange";
            cat1.displayCat();

            Console.WriteLine("\nCat using parameterized constructor:");
            Cat cat2 = new Cat("Shadow", "Bombay", 4, "Black");
            cat2.displayCat();

            
            Console.WriteLine("\nDog using default constructor:");
            Dog dog1 = new Dog();
            dog1.name = "Buddy";
            dog1.breed = "Golden Retriever";
            dog1.age = 3;
            dog1.weight = 68.5;
            dog1.displayDog();

            Console.WriteLine("\nDog using parameterized constructor:");
            Dog dog2 = new Dog("Max", "German Shepherd", 5, 82.3);
            dog2.displayDog();
        }
    }
}
