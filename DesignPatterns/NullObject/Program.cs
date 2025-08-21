using System;

namespace DesignPatterns.NullObject {
    class Program {
        static void Main() {
            string animalType = "elephant";
            IAnimal animal;

            switch (animalType) {
                case "dog":
                    animal = new Dog();
                    break;
                case "cat":
                    animal = new Cat();
                    break;
                default:
                    animal = new NullAnimal();
                    break;
            }

            animal.MakeNoise();
        }
    }
}