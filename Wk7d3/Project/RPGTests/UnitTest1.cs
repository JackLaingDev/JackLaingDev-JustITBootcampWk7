namespace RPGTests;

public class UnitTest1
{
    [Fact]
    public void Attack_SoundIsDifferentPerChildClass()
    {
        // Arrange
        Enemy enemy = new Enemy("Ugnius", 50, 50, 50, 10);
        Player player = new Player("Jack");

        string enemyAttackSound = "";
        string playerAttackSound = "";

        // Act
        enemyAttackSound = enemy.Attack(player);
        playerAttackSound = player.Attack(enemy);

        // Assert
        Assert.Equal("ARGH MONSTER SOUNDS!!!!", enemyAttackSound);
        Assert.Equal("Take that!", playerAttackSound);
    }

    [Fact]
    public void Attack_ReducesTargetHealth()
    {
        // Arrange
        Enemy enemy = new Enemy("Ugnius", 50, 50, 50, 10);
        Player player = new Player("Jack");

        // Act
        player.Attack(enemy);

        // Assert
        Assert.Equal(10, enemy.GetHealth());


    }

    [Fact]
    public void Attack_DefenseAffectsAttack()
    {
        // SEE Character.Attack() to understand how defense is worked out

        // Arrange
        Enemy enemy1 = new Enemy("Ugnius", 50, 50, 10, 10);                   // Defense is half player's attack     defenseImpact: 2
        Enemy enemy2 = new Enemy("Dercio", 50, 50, 10, 20);                   // Defense is player's attack          defenseImpact: 1
        Enemy enemy3 = new Enemy("Luke", 50, 50, 10, 40);                     // Defense is 2x player's attack     defenseImpact: 0.5


        Player player = new Player("Jack");                                   // Player's damage is 20 by default

        // Act
        player.Attack(enemy1);                                                // Attack = 20 * 2 = 40    Health = 50 - 30 = 10
        player.Attack(enemy2);                                                // Attack = 20 * 1 = 20    Health = 50 - 20 = 30
        player.Attack(enemy3);                                                // Attack = 20 * 0.5 = 10  Health = 50 - 10 = 40

        // Assert
        Assert.Equal(10, enemy1.GetHealth());
        Assert.Equal(30, enemy2.GetHealth());
        Assert.Equal(40, enemy3.GetHealth());


    }

    [Fact]
    public void HasDied_ReturnsTrueWithNoHealth()
    {
        // Arrange
        Enemy enemy1 = new Enemy("Ugnius", 1, 50, 50, 10);           // 1 Health, used to check that character dies after losing it
        bool hasDied1 = false;

        Enemy enemy2 = new Enemy("Dercio", 0, 50, 50, 10);           // 0 Health, used to check that 0 health means they are dead
        bool hasDied2 = false;

        Player player = new Player("Jack");


        // Act
        player.Attack(enemy1);
        hasDied1 = enemy1.HasDied();

        hasDied2 = enemy2.HasDied();                                 // Health already 0, no need to attack, this checks that characters
                                                                     // do not survive on 0 health

        // Assert
        Assert.Equal(hasDied1, true);
        Assert.Equal(hasDied2, true);
    }
}