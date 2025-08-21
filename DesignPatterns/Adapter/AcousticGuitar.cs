using System;

namespace DesignPatterns.Adapter {
    class AcousticGuitar {
        public void Play() {
            Console.WriteLine("Playing the guitar");
        }

        public void Stop() {
            Console.WriteLine("I'm tired of playing the guitar");
        }
    }
}