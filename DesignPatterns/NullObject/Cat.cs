using System;

namespace DesignPatterns.NullObject {
    class Cat : IAnimal {
        public void MakeNoise() {
            Console.WriteLine("Meowww..");
        }
    }
}