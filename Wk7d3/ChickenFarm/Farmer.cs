public class Farmer
{
    public string Name { get; set; }
    public int CollectedEggs { get; set; }

    public Farmer(string name)
    {
        Name = name;
        CollectedEggs = 0;
    }

    public void GatherEggs(Farm farm)
    {
        foreach (Chicken chicken in farm.Chickens)
        {
            CollectedEggs += chicken.Eggs;
            chicken.Eggs = 0;
            Console.WriteLine($"{Name} has collected eggs from {chicken.Name}");
        }
        Console.WriteLine($"{Name} has collected {CollectedEggs} eggs!");
    }

    // Farmer keeps 2
    public void AssignEggsForSale(Farm farm)
    {
        farm.EggsForSale = CollectedEggs - 2;
        CollectedEggs = 2;
    }
}