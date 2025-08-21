namespace DesignPatterns.Composite {
    abstract class TreeElement {
        protected string name;

        public TreeElement(string name) {
            this.name = name;
        }

        public abstract void Add(TreeElement element);
        public abstract void Remove(TreeElement element);
        public abstract void DisplayInfo(int depth);
    }
}