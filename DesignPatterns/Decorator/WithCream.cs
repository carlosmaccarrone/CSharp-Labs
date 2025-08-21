namespace DesignPatterns.Decorator {
    class WithCream : CoffeeDecorator {
        public WithCream(ICoffee coffee) : base(coffee) { }

        public override double GetCost() {
            return 1.5 + coffee.GetCost();
        }
    }
}