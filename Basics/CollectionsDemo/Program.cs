using CSharpLabs.Basics.CollectionsDemo.Models;
using CSharpLabs.Basics.CollectionsDemo.Utils;
using System.Collections.Generic;
using System.Linq;
using System;

namespace CSharpLabs.Basics.CollectionsDemo {
    class Program {
        static void Main() {
            var repository = new PersonRepository();
            var people = repository.GetPeople();

            Console.WriteLine("=== All People ===");
            foreach (var person in people) {
                Console.WriteLine(person);
            }

            Console.WriteLine("\n=== People older than 30 ===");
            var olderThan30 = people.Where(p => p.Age > 30).OrderBy(p => p.Name);
            foreach (var person in olderThan30) {
                Console.WriteLine(person);
            }

            Console.WriteLine("\n=== Dictionary of people by ID ===");
            var peopleDict = people.ToDictionary(p => p.Id);
            foreach (var kvp in peopleDict) {
                Console.WriteLine($"ID: {kvp.Key} -> {kvp.Value.Name}, Age: {kvp.Value.Age}");
            }
        }
    }
}