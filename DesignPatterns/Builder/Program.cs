using System;

namespace DesignPatterns.Builder {
    class BuilderDemo {
        static void Main() {
            IBuilder builder = new ConcreteBuilder();
            Director director = new Director(builder);

            Console.WriteLine("Building minimal product:");
            director.BuildMinimalProduct();
            Product minimalProduct = builder.GetProduct();
            minimalProduct.ShowParts();

            Console.WriteLine("\nBuilding full product:");
            director.BuildFullProduct();
            Product fullProduct = builder.GetProduct();
            fullProduct.ShowParts();
        }
    }
}