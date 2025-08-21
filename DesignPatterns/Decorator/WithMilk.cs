namespace DesignPatterns.Decorator {
    class WithMilk : CoffeeDecorator {
        public WithMilk(ICoffee coffee) : base(coffee) { }

        public override double GetCost() {
            return 4 + coffee.GetCost();
        }
    }
}