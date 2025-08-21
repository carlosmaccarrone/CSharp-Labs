using System;
using CSharpLabs.Basics.DelegatesDemo;

namespace CSharpLabs.Basics.DelegatesDemo {
    class Program {
        static void Main() {
            // --- Example 1: MathDelegate ---
            var math = new MathOperations();
            MathDelegate operation;

            // we assign Add to the delegate
            operation = math.Add;
            Console.WriteLine($"Add: {operation(5, 3)}");

            // we point Multiply to the same delegate
            operation = math.Multiply;
            Console.WriteLine($"Multiply: {operation(5, 3)}");

            // multicast delegate with Subtract
            operation += math.Subtract;
            Console.WriteLine("Multicast delegate results:");
            foreach (MathDelegate del in operation.GetInvocationList()) {
                Console.WriteLine(del(10, 4));
            }

            Console.WriteLine();

            // --- Example 2: Notifier ---
            var notifier = new Notifier();
            Notify notifyDelegate;

            notifyDelegate = notifier.SendEmail;
            notifyDelegate += notifier.SendSMS;

            notifyDelegate("Hello world!"); // calls both methods
        }
    }
}