using System;

namespace DesignPatterns.Decorator {
    class Program {
        static void Main() {
            ICoffee coffeeWithMilk = new WithMilk(new Coffee());
            ICoffee blackCoffeeWithChocolate = new WithChocolate(new BlackCoffee());
            ICoffee fullCoffee = new WithChocolate(new WithMilk(new WithCream(new BlackCoffee())));

            Console.WriteLine("The cost of coffee with milk is: $" + coffeeWithMilk.GetCost());
            Console.WriteLine("The cost of black coffee with chocolate is: $" + blackCoffeeWithChocolate.GetCost());
            Console.WriteLine("The cost of the full coffee is: $" + fullCoffee.GetCost());
        }
    }
}