namespace RPG_extended;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("====================\n WELCOME TO MY RPG!\n====================");
            Console.WriteLine("To begin, please enter your name:");

            string name = Console.ReadLine();

            Player player = new Player(name);

            Game game = new Game(player);
            game.Run();
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"You must only enter a string!: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Uh oh! Something went wrong: {ex.Message}");
        }
    }
}
