using System;

namespace OopDemo
{
    public abstract class Animal : IAnimal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public abstract void MakeSound();

        public void Sleep()
        {
            Console.WriteLine(Name + " is sleeping... Zzz");
        }
    }
}