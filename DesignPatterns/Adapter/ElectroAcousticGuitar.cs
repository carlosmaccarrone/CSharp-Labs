namespace DesignPatterns.Adapter {
    class ElectroAcousticGuitar : Guitar {
        private AcousticGuitar acoustic;

        public ElectroAcousticGuitar() {
            acoustic = new AcousticGuitar();
        }

        public override void TurnOn() {
            acoustic.Play();
        }

        public override void TurnOff() {
            acoustic.Stop();
        }
    }
}