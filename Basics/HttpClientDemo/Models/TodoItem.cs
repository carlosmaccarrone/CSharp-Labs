namespace CSharpLabs.Basics.HttpClientDemo.Models {
    public class TodoItem {
        public int UserId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
    }
}