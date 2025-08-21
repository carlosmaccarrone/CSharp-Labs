using CSharpLabs.Basics.ExceptionsDemo.Exceptions;
using CSharpLabs.Basics.ExceptionsDemo.Models;
using System;

namespace CSharpLabs.Basics.ExceptionsDemo {
    class Program {
        static void Main() {
            var account = new BankAccount("Charly", 100);

            Console.WriteLine($"Account holder: {account.Owner}, Balance: {account.Balance}");

            try {
                account.Withdraw(50);
                Console.WriteLine($"Withdraw successful, new balance: {account.Balance}");

                account.Withdraw(100); // This will throw
            }
            catch (InsufficientFundsException ex) {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
            finally {
                Console.WriteLine("Transaction attempt finished.");
            }
        }
    }
}