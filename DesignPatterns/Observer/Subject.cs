using System;
using System.Collections.Generic;

namespace DesignPatterns.Observer {
    public class Subject {
        private List<IObserver> _observers = new List<IObserver>();

        public void Register(IObserver observer) {
            _observers.Add(observer);
        }

        public void Unregister(IObserver observer) {
            _observers.Remove(observer);
        }

        public void NotifyObservers(string eventInfo) {
            foreach (var observer in _observers) {
                observer.Update(eventInfo);
            }
        }
    }
}