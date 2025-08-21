namespace CSharpLabs.Basics.NullableDemo.Models {
    public class Employee {
        public string Name { get; set; }
        public int? Age { get; set; } // nullable int

        public Employee(string name, int? age) {
            Name = name;
            Age = age;
        }
    }
}