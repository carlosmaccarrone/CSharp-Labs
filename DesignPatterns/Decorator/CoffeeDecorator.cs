namespace DesignPatterns.Decorator {
    abstract class CoffeeDecorator : ICoffee {
        protected ICoffee coffee;

        public CoffeeDecorator(ICoffee coffee) {
            this.coffee = coffee;
        }

        public abstract double GetCost();
    }
}