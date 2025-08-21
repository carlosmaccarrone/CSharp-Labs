namespace DesignPatterns.Command {
    class Program {
        static void Main() {
            Client client = new Client();
            client.Proceed("OFF");
            client.Proceed("ON");
            client.Proceed("OFF");
        }
    }
}