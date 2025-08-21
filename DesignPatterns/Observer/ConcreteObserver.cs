using System;

namespace DesignPatterns.Observer {
    public class ConcreteObserver : IObserver {
        private string _name;

        public ConcreteObserver(string name, Subject subject) {
            _name = name;
            subject.Register(this);
        }

        public void Update(string eventInfo) {
            Console.WriteLine($"{_name} received event {eventInfo}");
        }
    }
}