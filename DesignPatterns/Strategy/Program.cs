using System;

namespace DesignPatterns.Strategy {
    class Program {
        static void Main() {
            Button btn1 = new Button(new Sum());
            btn1.Run();

            Button btn2 = new Button(new Product());
            btn2.Run();

            Button btn3 = new Button(new Subtract());
            btn3.Run();
        }
    }
}