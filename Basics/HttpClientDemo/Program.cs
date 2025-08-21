using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Net.Http;
using System;

namespace CSharpLabs.Basics.HttpDemo {
    public class Todo {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
    }

    class Program {
        static async Task Main() {
            Console.WriteLine("Fetching a Todo item from JSONPlaceholder...");

            using var client = new HttpClient();
            try {
                // ID válido para que devuelva datos reales
                var todo = await client.GetFromJsonAsync<Todo>("http://jsonplaceholder.typicode.com/todos/1");

                if (todo != null) {
                    Console.WriteLine($"Todo ID: {todo.Id}");
                    Console.WriteLine($"Title: {todo.Title}");
                    Console.WriteLine($"Completed: {todo.Completed}");
                }
                else {
                    Console.WriteLine("Todo item not found.");
                }
            }
            catch (HttpRequestException ex) {
                Console.WriteLine($"Request error: {ex.Message}");
            }

            Console.WriteLine("Finished fetching Todo item.");
        }
    }
}