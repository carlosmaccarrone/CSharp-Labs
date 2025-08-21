namespace DesignPatterns.Builder {
    public class ConcreteBuilder : IBuilder {
        private Product _product = new Product();

        public void SetPartA(string value) {
            _product.PartA = value;
        }

        public void SetPartB(string value) {
            _product.PartB = value;
        }

        public void SetPartC(string value) {
            _product.PartC = value;
        }

        public Product GetProduct() {
            Product result = _product;
            _product = new Product(); // reset for a new product
            return result;
        }
    }
}