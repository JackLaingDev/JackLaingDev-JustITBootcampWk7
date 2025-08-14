public class UnitTest1
{
    [Fact]
    public void TestBark()
    {
        // Arrange
        string expectedOutput = "Woof, woof";

        Dog dog = new Dog("Banjo", "Labrador", 34.2, true);

        // Act
        string actualOutput = dog.Bark();

        // Assert
        Assert.Equal(expectedOutput, actualOutput);


    }

    [Fact]
    public void TestChewFurniture()
    {
        // Arrange
        string name = "Banjo";
        string expectedOutput = $"Stop chewing the furniture {name}!";

        Dog dog = new Dog(name, "Labrador", 34.2, true);

        // Act
        string actualOutput = dog.ChewFurniture();

        // Assert
        Assert.Equal(expectedOutput, actualOutput);


    }

    [Fact]
    public void TestDogBio()
    {
        // Arrange
        string Name = "Banjo";
        string Breed = "Labrador";
        double WeightKg = 34.2;

        List<string> FeedingTimes = new List<string> { "half past 3", "10 past 2", "30 past 9" };

        string expectedOutput = $"My name is {Name}, I am a {Breed}, I weigh {WeightKg}kg. I like to be fed at the following times: {string.Join(", ", FeedingTimes)}.";

        Dog dog = new Dog(Name, Breed, WeightKg, true);

        // Act
        dog.AddFeedingTime("half past 3");
        dog.AddFeedingTime("10 past 2");
        dog.AddFeedingTime("30 past 9");

        string actualOutput = dog.DogBio();

        // Assert
        Assert.Equal(expectedOutput, actualOutput);


    }
}