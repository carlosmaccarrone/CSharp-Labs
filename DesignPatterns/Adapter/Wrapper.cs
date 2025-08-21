namespace DesignPatterns.Adapter {
    class Wrapper {
        public Wrapper() {
            Guitar electric = new ElectricGuitar();
            electric.TurnOn();
            electric.TurnOff();

            Guitar electroAcoustic = new ElectroAcousticGuitar();
            electroAcoustic.TurnOn();
            electroAcoustic.TurnOff();
        }
    }
}