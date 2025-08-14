public class Farm
{
    public string Name { get; set; }
    public int EggsForSale { get; set; }
    public List<Chicken> Chickens { get; private set; }

    public Farm(string name)
    {
        Name = name;
        Chickens = new List<Chicken>();
        EggsForSale = 0;
    }

    public void AddChicken(Chicken chicken)
    {
        Chickens.Add(chicken);
    }

    public void RemoveChicken(Chicken chicken)
    {
        Chickens.Remove(chicken);
    }

    public void EggCount()
    {
        int totalEggs = 0;
        foreach (var chicken in Chickens)
        {
            totalEggs += chicken.Eggs;
        }
        Console.WriteLine($"There are {totalEggs} eggs on the farm! The farmer needs to collect them!");
    }
}