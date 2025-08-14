namespace ZooApp;

class Program
{
    static void Main(string[] args)
    {
        // create some animals
        Animal lion = new Animal("Scar", "lion");
        Animal parrot = new Animal("Zazu", "parrot");

        // create a zoo and add some animals
        var zoo = new Zoo();
        zoo.AddAnimal(lion);
        zoo.AddAnimal(parrot);

        // check zoo has 2 animals in it
        Console.WriteLine($"number of animals in zoo: {zoo.Animals.Count}");
    }
}
