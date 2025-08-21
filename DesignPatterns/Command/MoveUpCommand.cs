namespace DesignPatterns.Command {
    class MoveUpCommand : ICommand {
        private Light light;

        public MoveUpCommand(Light light) {
            this.light = light;
        }

        public void Execute() {
            light.TurnOn();
        }
    }
}