namespace DesignPatterns.Command {
    class Button {
        private ICommand upCommand;
        private ICommand downCommand;

        public Button(ICommand upCommand, ICommand downCommand) {
            this.upCommand = upCommand;
            this.downCommand = downCommand;
        }

        public void PressUp() {
            upCommand.Execute();
        }

        public void PressDown() {
            downCommand.Execute();
        }
    }
}