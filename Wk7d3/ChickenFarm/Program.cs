namespace ChickenFarm;

class Program
{
    static void Main(string[] args)
    {
        // Farmer setup
        Farmer farmer = new Farmer("Jack");

        // Farm setup
        Farm farm = new Farm("Scot's Gap");

        // Chicken setup
        Chicken chicken1 = new Chicken("Rosie", 9);
        Chicken chicken2 = new Chicken("Gwen", 3);
        Chicken chicken3 = new Chicken("Francine", 7);
        Chicken chicken4 = new Chicken("Jemima", 0);

        // Add chickens
        farm.AddChicken(chicken1);
        farm.AddChicken(chicken2);
        farm.AddChicken(chicken3);
        farm.AddChicken(chicken4);

        // Farm EggCount
        farm.EggCount();

        // Collect eggs
        farmer.GatherEggs(farm);

        // Assign eggs for sale and keeping
        farmer.AssignEggsForSale(farm);
    }
}
