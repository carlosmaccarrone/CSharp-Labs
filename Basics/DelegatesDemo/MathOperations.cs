namespace CSharpLabs.Basics.DelegatesDemo {
    // we define a delegate that points to functions that receive two integers and return int
    public delegate int MathDelegate(int a, int b);

    public class MathOperations {
        public int Add(int a, int b) => a + b;
        public int Multiply(int a, int b) => a * b;
        public int Subtract(int a, int b) => a - b;
    }
}