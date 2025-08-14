namespace RPGTests;

public class UnitTest1
{
    [Fact]
    public void Attack_SoundIsDifferentPerChildClass()
    {
        // Arrange
        Enemy enemy = new Enemy("Ugnius", 50, 50, 50, 50);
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
        Enemy enemy = new Enemy("Ugnius", 50, 50, 50, 50);
        Player player = new Player("Jack");

        int playerDamage = player.GetAttack();
        int enemyHealth = enemy.GetHealth();

        int expectedHealth = enemyHealth - playerDamage;

        // Act
        player.Attack(enemy);

        // Assert
        Assert.Equal(expectedHealth, enemy.GetHealth());


    }

    [Fact]
    public void HasDied_ReturnsTrueWithNoHealth()
    {
        // Arrange
        Enemy enemy1 = new Enemy("Ugnius", 1, 50, 50, 50);           // 1 Health, used to check that character dies after losing it
        bool hasDied1 = false;

        Enemy enemy2 = new Enemy("Dercio", 0, 50, 50, 50);           // 0 Health, used to check that 0 health means they are dead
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