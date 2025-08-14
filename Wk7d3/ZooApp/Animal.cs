public class Animal
{
    public string Name { get; set; }
    
    public Animal(string name) 
    {
        Name = name;
    }

    public string MakeNoise()
    {
        return $"Hello my name is {Name}";
    }

    public string Eat()
    {
        return "Yum!";
    }
}