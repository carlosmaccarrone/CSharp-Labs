using System;

namespace DesignPatterns.NullObject {
    class Dog : IAnimal {
        public void MakeNoise() {
            Console.WriteLine("Woof..");
        }
    }
}