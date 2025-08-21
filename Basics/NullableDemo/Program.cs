using CSharpLabs.Basics.NullableDemo.Models;
using System.Collections.Generic;
using System;

namespace CSharpLabs.Basics.NullableDemo {
    class Program {
        static void Main() {
            var employees = new List<Employee> {
                new Employee("Alice", 25),
                new Employee("Bob", null),
                new Employee("Charlie", 30),
                new Employee("Diana", null)
            };

            Console.WriteLine("=== Employees and their ages ===");
            foreach (var e in employees) {
                // Nullable int
                Console.WriteLine($"{e.Name} -> Age: {e.Age?.ToString() ?? "Undefined"}");
            }

            Console.WriteLine("\n=== Employees over 28 ===");
            foreach (var e in employees) {
                // Safe check with nullable and optional pattern
                if (e.Age.HasValue && e.Age.Value > 28) {
                    Console.WriteLine($"{e.Name} is older than 28: {e.Age}");
                }
            }

            Console.WriteLine("\n=== Using null-coalescing operator ===");
            foreach (var e in employees) {
                int ageOrDefault = e.Age ?? -1;
                Console.WriteLine($"{e.Name} -> Age (or default -1): {ageOrDefault}");
            }
        }
    }
}