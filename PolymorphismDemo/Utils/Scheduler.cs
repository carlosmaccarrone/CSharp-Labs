using CSharpLabs.PolymorphismDemo.Vehicles;
using CSharpLabs.PolymorphismDemo.Users;
using System.Collections.Generic;
using System;

namespace CSharpLabs.PolymorphismDemo.Utils {
    public class Scheduler {
        private List<object> collection = new List<object>();

        public void Instantiate<T>(params object[] args) {
            var instance = (T)Activator.CreateInstance(typeof(T), args)!;
            collection.Add(instance);
        }

        public void PrintAll() {
            foreach (var obj in collection) {
                switch (obj) {
                    case User u:
                        Console.WriteLine(u.GetInfo());
                        break;
                    case Car c:
                        Console.WriteLine(c.GetInfo());
                        break;
                    default:
                        Console.WriteLine("Unknown object");
                        break;
                }
            }
        }
    }
}