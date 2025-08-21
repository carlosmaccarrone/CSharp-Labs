using System;

namespace DesignPatterns.Singleton {
    class Program {
        static void Main() {
            // we try to get the singleton instance
            Singleton singleton1 = Singleton.Instance;
            singleton1.MostrarConfiguracion();

            // we modified the configuration
            singleton1.Configuracion = "Nuevo valor";

            // we get another "instance"
            Singleton singleton2 = Singleton.Instance;
            singleton2.MostrarConfiguracion();

            // we verify that both references point to the same instance
            Console.WriteLine(object.ReferenceEquals(singleton1, singleton2) 
                ? "Ambas referencias son la misma instancia" 
                : "Instancias distintas");
        }
    }
}