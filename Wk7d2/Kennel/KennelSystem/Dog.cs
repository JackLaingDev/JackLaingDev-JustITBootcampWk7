public class Dog
{
    public string Name { get; set; }
    public string Breed { get; set; }
    public double WeightKg { get; set; }
    public bool IsVaccinated { get; set; }
    public List<string> FeedingTimes { get; set; }

    public Dog(string name, string breed, double weightKg, bool isVaccinated)
    {
        Name = name;
        Breed = breed;
        WeightKg = weightKg;
        IsVaccinated = isVaccinated;
        FeedingTimes = new List<string>();
    }

    public void AddFeedingTime(string newTime)  // ADDED
    {
        FeedingTimes.Add(newTime);
    }

    public string DogBio()
    {
        return $"My name is {Name}, I am a {Breed}, I weigh {WeightKg}kg. I like to be fed at the following times: {string.Join(", ", FeedingTimes)}.";
    }

    public string ChewFurniture()
    {
        return $"Stop chewing the furniture {Name}!";
    }

    public string Bark()
    {
        return $"Woof, woof";
    }
}