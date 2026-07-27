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
                new Dog("Dog1"),
                new Cat("Cat1")
            };

            foreach (IAnimal pet in pets)
            {
                pet.MakeSound();
                pet.Sleep();
            }
        }
    }
}