using System;
using System.Collections.Generic;

namespace DesignPatterns.Composite {
    class Node : TreeElement {
        private List<TreeElement> children = new List<TreeElement>();

        public Node(string name) : base(name) { }

        public override void Add(TreeElement element) {
            children.Add(element);
        }

        public override void Remove(TreeElement element) {
            children.Remove(element);
        }

        public override void DisplayInfo(int depth) {
            Console.WriteLine($"{name} level: {depth}");
            foreach (var child in children) {
                child.DisplayInfo(depth + 1);
            }
        }
    }
}