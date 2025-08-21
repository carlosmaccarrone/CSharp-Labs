using System;

namespace DesignPatterns.Command {
    class Client {
        private Light light;
        private ICommand moveUp;
        private ICommand moveDown;
        private Button button;

        public Client() {
            light = new Light();
            moveUp = new MoveUpCommand(light);
            moveDown = new MoveDownCommand(light);

            button = new Button(moveUp, moveDown);
        }

        public void Proceed(string action) {
            if (action != "ON" && action != "OFF") {
                Console.WriteLine("Argument must be ON or OFF");
                return;
            }

            switch (action) {
                case "ON":
                    button.PressUp();
                    break;
                case "OFF":
                    button.PressDown();
                    break;
            }
        }
    }
}