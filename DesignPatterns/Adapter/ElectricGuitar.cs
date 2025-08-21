using System;

namespace DesignPatterns.Adapter {
    class ElectricGuitar : Guitar {
        public override void TurnOn() {
            Console.WriteLine("Playing the guitar");
        }

        public override void TurnOff() {
            Console.WriteLine("I'm tired of playing the guitar");
        }
    }
}