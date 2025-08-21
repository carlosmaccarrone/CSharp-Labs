namespace DesignPatterns.Builder {
    public interface IBuilder {
        void SetPartA(string value);
        void SetPartB(string value);
        void SetPartC(string value);
        Product GetProduct();
    }
}