using System;

namespace DesignPatterns.FactoryMethod {
    class FactoryDemo {
        static void Main() {
            var factory = new FruitFactory();

            IFruit apple = factory.CreateFruit("apple");
            apple.GetColor();

            IFruit orange = factory.CreateFruit("orange");
            orange.GetColor();
        }
    }
}