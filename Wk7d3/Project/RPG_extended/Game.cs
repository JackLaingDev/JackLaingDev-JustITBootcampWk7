using RPG_extended;

public class Game
{
    // Private
    private Player _player;
    private int _turn;
    private string[] _menuOptions;
    private bool _isRunning = false;
    private List<Enemy> _enemies;
    private List<Item> _items;

    // Public
    public Game(Player player)
    {
        this._player = player;
        this._menuOptions = new string[] { "Open Inventory", "View Stats", "Fight", "Exit" };
        this._turn = 0;

        // Add more enemies here
        this._enemies = new List<Enemy>
        {
            new Enemy("Ugnius", 50, 50, 12, 15),
            new Enemy("Dercio", 75, 75, 14, 18),
            new Enemy("Luke", 100, 100, 18, 23),
            new Enemy("Yusuf",125, 125, 22, 29),
            new Enemy("Max", 150, 150, 28, 35)
        };

        // Add more items here, NOTE: you must also add items functionality in useItem, use stat to make more effects.
        this._items = new List<Item>
        {
            new Item("Health Potion", 25, 0),
            new Item("Mana Potion", 25, 1),
            new Item("Attack Upgrade", 4, 2),
            new Item("Defense Upgrade", 7, 3)
        };
    }

    // RUN
    public void Run()
    {
        _isRunning = true;
        Console.WriteLine("To navigate menus, enter the number of your desired option!");

        // Begins main game loop
        while (_isRunning)
        {
            DisplayHUD();
        }
    }

    // EXIT
    public void Exit()
    {
        _isRunning = false;
        Console.WriteLine("You are now exiting the game, goodbye!");
    }

    // HUD
    public void DisplayHUD()
    {
        Console.WriteLine("========HUD========");

        // Lists all of the menu options in console
        for (int i = 0; i < _menuOptions.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {_menuOptions[i]}");
        }
        HudInput();
    }

    public void HudInput()
    {
        try
        {
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    // Open Inventory
                    OpenInventory();
                    break;
                case 2:
                    // View stats
                    ViewStats();
                    break;
                case 3:
                    // Fight
                    Fight();
                    break;
                case 4:
                    // Exit
                    Exit();
                    break;

            }
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Please only enter a number to choose your option!: {ex.Message}");
        }
    }
    
    // STATS
    public void ViewStats()
    {
        Console.WriteLine("=======STATS=======");
        Console.WriteLine($"Health: {_player.GetHealth()}");
        Console.WriteLine($"Mana: {_player.GetMana()}");
        Console.WriteLine($"Attack: {_player.GetAttack()}");
        Console.WriteLine($"Defense: {_player.GetDefense()}");
    }

    // INVENTORY
    public void OpenInventory()
    {
        Console.WriteLine("=====INVENTORY=====");
        List<Item> inventory = _player.GetInventory();
        if (inventory.Count() == 0)
        {
            Console.WriteLine("You have no Items in your inventory");
        }
        else 
        {
            Console.WriteLine("Choose the Item you want to use!");

            // Loop through each inventory Item
            for (int i = 0; i < inventory.Count(); i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[i].getName()}");             // Use i + 1 to start menu at 1 instead of 0
            }
            InventoryInput();
        }

    }

    public void InventoryInput()
    {
        try
        {
            int choice = int.Parse(Console.ReadLine());
            int index = choice - 1;                                                 // Use i-1 to revert menu choice back to index (SEE ABOVE)

            Item chosenItem = _player.GetInventory()[index];                        // Gets Item at user choice
            UseItem(chosenItem);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Please only enter a number to choose your option!: {ex.Message}");
        }
    }

    public void UseItem(Item item)
    {
        int stat = item.getStat();
        Console.WriteLine($"You have used {item.getName()}! Check stats to see its effect!");

        switch (stat)
        {
            case 0:
                _player.Heal(item.getValue());                                   // Items use their stat to decide what to add their value to
                break;
            case 1:
                _player.UpgradeMana(item.getValue());
                break;
            case 2:
                _player.UpgradeAttack(item.getValue());
                break;
            case 3:
                _player.UpgradeDefense(item.getValue());
                break;
        }
        _player.DropItem(item);
    }

    // COMBAT
    public void Fight()
    {
        Console.WriteLine("=======FIGHT=======");
        bool isFighting = true;

        // If there are no more enemies
        if (_turn > _enemies.Count() - 1)
        {
            Console.WriteLine("You've beaten everyone, GG WP");
            return;
        }

        // Get next enemy in line use the Game's _turn property (increase per won fight)
        Enemy enemy = _enemies[_turn];

        Console.WriteLine($"{_player.GetName()}, you have chosen to fight: {enemy.GetName()}");

        // Show player stats so user can compare easily
        Console.WriteLine($"======={_player.GetName()}=======");
        Console.WriteLine($"Health: {_player.GetHealth()}");
        Console.WriteLine($"Mana: {_player.GetMana()}");
        Console.WriteLine($"Attack: {_player.GetAttack()}");
        Console.WriteLine($"Defense: {_player.GetDefense()}");

        Console.WriteLine("------------------------------");

        // Show enemy stats so user can compare easily
        Console.WriteLine($"======={enemy.GetName()}=======");
        Console.WriteLine($"Health: {enemy.GetHealth()}");
        Console.WriteLine($"Mana: {enemy.GetMana()}");
        Console.WriteLine($"Attack: {enemy.GetAttack()}");
        Console.WriteLine($"Defense: {enemy.GetDefense()}");

        // Once user is certain they want to fight, they can enter Y/n.
        Console.WriteLine("Do you wish to proceed? [y/n]");
        char answer = char.Parse(Console.ReadLine());

        // If no, exit function and fight
        if (answer == 'n')
        {
            return;
        }

        while (isFighting)
        {
            // Attack returns the attack sound to be outputted, whilst also reducing enemy's health
            Console.WriteLine(_player.Attack(enemy));

            // Show attack effects
            Console.WriteLine($"{_player.GetName()} attacked! {enemy.GetName()}'s health is now: {enemy.GetHealth()}");
            Console.WriteLine("------------------");

            // Check if enemy was killed by previous attack
            if (enemy.HasDied())
            {
                Console.WriteLine("====================");
                Console.WriteLine($"Congrats, you beat {enemy.GetName()}");
                Console.WriteLine("====================");
                _turn++;                                                               // Increment turn for next enemy
                GiveRewards();
                isFighting = false;
            }

             // Attack returns the attack sound to be outputted, whilst also reducing player's health
            Console.WriteLine(enemy.Attack(_player));

            // Show attack effects
            Console.WriteLine($"{enemy.GetName()} attacked! {_player.GetName()}'s health is now: {_player.GetHealth()}");
            Console.WriteLine("------------------");

            // Check if enemy was killed by previous attack
            if (_player.HasDied())
            {
                Console.WriteLine("====================");
                Console.WriteLine($"WOMP WOMP, you lost to {enemy.GetName()}");
                Console.WriteLine("Now you have to restart ;)");
                Console.WriteLine("====================");
                isFighting = false;
                _isRunning = false;                                                  // Set to false to end the game
            }
        }
    }

    public void GiveRewards()
    {
        // Create random object for random numbers
        Random rand = new Random();

        // Gets a random amount of items to reward between 0-9
        int amountOfItems = rand.Next(10);
        List<string> rewards = new List<string>();

        for (int i = 0; i < amountOfItems; i++)
        {
            // Get a random item from the _items options
            int randomItemIndex = rand.Next(_items.Count());
            Item randomItem = _items[randomItemIndex];

            // Add to player inventory
            _player.PickUpItem(randomItem);

            // Add to rewards list to display to user
            rewards.Add(randomItem.getName());
        }
        Console.WriteLine($"Here are your rewards:\n {string.Join(", ", rewards)}");
    }
}