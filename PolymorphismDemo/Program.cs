using CSharpLabs.PolymorphismDemo.Vehicles;
using CSharpLabs.PolymorphismDemo.Users;
using CSharpLabs.PolymorphismDemo.Utils;

namespace CSharpLabs.PolymorphismDemo {
    class Program {
        static void Main() {
            var scheduler = new Scheduler();

            scheduler.Instantiate<User>("Chiche Gelblung", 75, false);
            scheduler.Instantiate<Patient>("Rene Favaloro", 96, true);
            scheduler.Instantiate<Car>("Ford T", 1924);

            scheduler.PrintAll();
        }
    }
}