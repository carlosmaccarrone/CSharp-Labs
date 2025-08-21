using System;

namespace DesignPatterns.Singleton {
    public sealed class Singleton {
        private static Singleton? instance = null;
        private static readonly object padlock = new object();

        public string Configuracion { get; set; }

        // private constructor to avoid external instantiation
        private Singleton() {
            Configuracion = "Valor por defecto";
        }

        public static Singleton Instance {
            get {
                lock (padlock) {
                    if (instance == null) {
                        instance = new Singleton();
                    }
                    return instance;
                }
            }
        }

        public void MostrarConfiguracion() {
            Console.WriteLine("Configuración actual: " + Configuracion);
        }
    }
}