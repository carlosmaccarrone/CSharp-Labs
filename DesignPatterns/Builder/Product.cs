using System;

namespace DesignPatterns.Builder {
    public class Product {
        public string PartA { get; set; } = string.Empty;
        public string PartB { get; set; } = string.Empty;
        public string PartC { get; set; } = string.Empty;

        public void ShowParts() {
            Console.WriteLine($"PartA: {PartA}");
            Console.WriteLine($"PartB: {PartB}");
            Console.WriteLine($"PartC: {PartC}");
        }
    }
}