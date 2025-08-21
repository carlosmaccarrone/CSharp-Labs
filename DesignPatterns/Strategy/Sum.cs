using System;

namespace DesignPatterns.Strategy {
    class Sum : IArithmetic {
        public void Execute() {
            Console.WriteLine("Strategy A - Sum 6 + 4 = " + (6 + 4));
        }
    }
}