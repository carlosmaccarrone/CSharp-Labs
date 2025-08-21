namespace DesignPatterns.Composite {
    class Client {
        public Client() {
            Node root = new Node("root");

            Node node1 = new Node("node_1");
            Node node1_1 = new Node("node_1_1");
            Leaf leaf1_2 = new Leaf("leaf_1_2");
            Node node1_1_1 = new Node("node_1_1_1");
            Leaf leaf1_1_2 = new Leaf("leaf_1_1_2");

            Leaf leaf2 = new Leaf("leaf_2");
            Node node3 = new Node("node_3");
            Leaf leaf3_1 = new Leaf("leaf_3_1");

            root.Add(node1);
            root.Add(leaf2);
            root.Add(node3);

            node3.Add(leaf3_1);

            node1.Add(leaf1_2);
            node1.Add(node1_1);

            node1_1.Add(node1_1_1);
            node1_1.Add(leaf1_1_2);

            root.DisplayInfo(1);
        }
    }
}