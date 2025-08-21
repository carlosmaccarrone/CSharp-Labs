namespace DesignPatterns.Decorator {
    class Coffee : ICoffee {
        protected double baseCost = 0;

        public virtual double GetCost() {
            return baseCost;
        }
    }
}