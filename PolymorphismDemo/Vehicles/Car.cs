namespace CSharpLabs.PolymorphismDemo.Vehicles {
    public class Car {
        private string PlateNumber;
        private int YearManufactured;

        public Car(string plateNumber, int yearManufactured) {
            PlateNumber = plateNumber;
            YearManufactured = yearManufactured;
        }

        public string GetInfo() {
            string status = YearManufactured < 1952 ? "Out of circulation" : "In circulation";
            return $"Car: {PlateNumber}\t{YearManufactured}\t{status}";
        }
    }
}