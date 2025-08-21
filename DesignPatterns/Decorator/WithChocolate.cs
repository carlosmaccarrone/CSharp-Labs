namespace DesignPatterns.Decorator {
    class WithChocolate : CoffeeDecorator {
        public WithChocolate(ICoffee coffee) : base(coffee) { }

        public override double GetCost() {
            return 5 + coffee.GetCost();
        }
    }
}