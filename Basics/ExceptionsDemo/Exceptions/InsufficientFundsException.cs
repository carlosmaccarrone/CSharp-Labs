using System;

namespace CSharpLabs.Basics.ExceptionsDemo.Exceptions {
    public class InsufficientFundsException : Exception {
        public InsufficientFundsException(string message) : base(message) { }
    }
}