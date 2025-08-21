namespace DesignPatterns.NullObject {
    class NullAnimal : IAnimal {
        public void MakeNoise()
        {
            Console.WriteLine("silence...");            
        }
    }
}