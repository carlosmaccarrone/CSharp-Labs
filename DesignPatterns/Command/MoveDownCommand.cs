namespace DesignPatterns.Command {
    class MoveDownCommand : ICommand {
        private Light light;

        public MoveDownCommand(Light light) {
            this.light = light;
        }

        public void Execute() {
            light.TurnOff();
        }
    }
}