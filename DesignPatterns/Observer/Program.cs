using System;

namespace DesignPatterns.Observer {
    class Program {
        static void Main() {
            Subject subject = new Subject();

            ConcreteObserver observerA = new ConcreteObserver("Observer A", subject);
            ConcreteObserver observerB = new ConcreteObserver("Observer B", subject);

            subject.NotifyObservers("Event 1");

            // Output:
            // Observer A received event Event 1
            // Observer B received event Event 1
        }
    }
}