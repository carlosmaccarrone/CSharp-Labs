using System;

namespace CSharpLabs.Basics.DelegatesDemo {
    // delegate that points to methods that receive a string
    public delegate void Notify(string message);

    public class Notifier {
        public void SendEmail(string message) {
            Console.WriteLine($"Email sent: {message}");
        }

        public void SendSMS(string message) {
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}