namespace DesignPatterns.Strategy {
    class Button {
        private IArithmetic _operation;

        public Button(IArithmetic operation) {
            _operation = operation;
        }

        public void Run() {
            _operation.Execute();
        }
    }
}