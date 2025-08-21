using System;

namespace DesignPatterns.Strategy {
    class Subtract : IArithmetic {
        public void Execute() {
            Console.WriteLine("Strategy C - Subtract 6 - 4 = " + (6 - 4));
        }
    }
}