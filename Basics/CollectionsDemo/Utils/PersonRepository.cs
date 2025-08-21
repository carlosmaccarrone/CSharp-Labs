using CSharpLabs.Basics.CollectionsDemo.Models;
using System.Collections.Generic;

namespace CSharpLabs.Basics.CollectionsDemo.Utils {
    public class PersonRepository {
        public List<Person> GetPeople() {
            return new List<Person> {
                new Person(1, "Alice", 25),
                new Person(2, "Bob", 35),
                new Person(3, "Charlie", 30),
                new Person(4, "Diana", 40)
            };
        }
    }
}