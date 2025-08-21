using System;

namespace DesignPatterns.Composite {
    class Leaf : TreeElement {
        public Leaf(string name) : base(name) { }

        public override void Add(TreeElement element) {
            Console.WriteLine("Cannot add elements to a leaf");
        }

        public override void Remove(TreeElement element) {
            Console.WriteLine("Cannot remove elements from a leaf");
        }

        public override void DisplayInfo(int depth) {
            Console.WriteLine($"-{name} level {depth}");
        }
    }
}