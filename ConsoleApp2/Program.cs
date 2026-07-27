using System;
using System.Collections.Generic;

namespace OopDemo
{
    class Program
    {
        static void Main()
        {
            List<IAnimal> pets = new List<IAnimal>
            {
                new Dog("Buddy"),
                new Cat("Whiskers")
            };

            foreach (IAnimal pet in pets)
            {
                pet.MakeSound();
                pet.Sleep();
            }
        }
    }
}