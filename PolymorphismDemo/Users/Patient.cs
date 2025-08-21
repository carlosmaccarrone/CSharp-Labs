namespace CSharpLabs.PolymorphismDemo.Users {
    public class Patient : User {
        public Patient(string name, int age, bool? isAlive) : base(name, age, isAlive) { }

        public override string GetInfo() {
            string status = IsAlive.HasValue ? (IsAlive.Value ? "Cured" : "Sick") : "Undefined";
            return $"Patient: {Name}\t{Age}\t{status}";
        }
    }
}