namespace DesignPatterns.Builder {
    public class Director {
        private IBuilder _builder;

        public Director(IBuilder builder) {
            _builder = builder;
        }

        public void BuildMinimalProduct() {
            _builder.SetPartA("DefaultA");
        }

        public void BuildFullProduct() {
            _builder.SetPartA("PartAValue");
            _builder.SetPartB("PartBValue");
            _builder.SetPartC("PartCValue");
        }
    }
}