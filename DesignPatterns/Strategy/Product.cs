using System;

namespace DesignPatterns.Strategy {
    class Product : IArithmetic {
        public void Execute() {
            Console.WriteLine("Strategy B - Product 6 * 4 = " + (6 * 4));
        }
    }
}