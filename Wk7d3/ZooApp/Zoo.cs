public class Zoo
{
    public List<Animal> Animals { get; private set; }

    public Zoo()
    {
        Animals = new List<Animal>();
    }

    public void AddAnimal(Animal animal)
    {
        Animals.Add(animal);
    }
}