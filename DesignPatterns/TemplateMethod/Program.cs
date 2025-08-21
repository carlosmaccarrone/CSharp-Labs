using System;

namespace DesignPatterns.TemplateMethod {
    class Program {
        static void Main() {
            Game monopoly = new Monopoly();
            monopoly.Play(2);

            Console.WriteLine();

            Game chess = new Chess();
            chess.Play(2);
        }
    }
}