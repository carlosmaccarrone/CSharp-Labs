namespace CSharpLabs.PolymorphismDemo.Users {
    public class User {
        protected string Name;
        protected int Age;
        public bool? IsAlive;

        public User(string name, int age, bool? isAlive) {
            Name = name;
            Age = age;
            IsAlive = isAlive;
        }

        public virtual string GetInfo() {
            string status = IsAlive.HasValue ? (IsAlive.Value ? "Alive" : "Deceased") : "Undefined";
            return $"User: {Name}\t{Age}\t{status}";
        }

        public string GetStatus() {
            return IsAlive.HasValue && IsAlive.Value ? "Alive" : "Deceased";
        }
    }
}