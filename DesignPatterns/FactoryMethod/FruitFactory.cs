namespace DesignPatterns.FactoryMethod {
    public class FruitFactory {
        public IFruit CreateFruit(string type) {
            return type.ToLower() switch {
                "apple" => new Apple(),
                "orange" => new Orange(),
                _ => throw new ArgumentException("Unknown fruit type")
            };
        }
    }
}