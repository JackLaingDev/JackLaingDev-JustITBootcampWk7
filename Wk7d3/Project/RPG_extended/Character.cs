using System.Collections.Generic; // Recommended to have usings in one place

public abstract class Character
{
    // Changed to 'protected' so derived classes (Player, Enemy) can access them
    protected int[] _stats;
    protected string _name;

    public Character(string name, int health, int mana, int attack, int defense)
    {
        this._stats = new int[4];
        this._name = name;

        this._stats[0] = health;        // Health
        this._stats[1] = mana;          // Mana
        this._stats[2] = attack;        // Attack
        this._stats[3] = defense;       // Defense
    }

    // Both Players and enemies need these functions
    public string GetName()
    {
        return _name;
    }

    public void TakeDamage(int damage)
    {
        _stats[0] -= damage;
    }

    public void Heal(int health)
    {
        _stats[0] += health;
    }

    public int GetHealth()
    {
        return _stats[0];
    }

    public int GetMana()
    {
        return _stats[1];
    }

    public int GetAttack()
    {
        return _stats[2];
    }

    public int GetDefense()
    {
        return _stats[3];
    }

    public bool HasDied()
    {
        return _stats[0] <= 0;                         // True if less than 0 Health
    }

    public virtual string Attack(Character target)
    {
        // Get players damage
        int damage = GetAttack();

        // Get enemy's defense
        int targetDefense = target.GetDefense();

        // Defense affects damage by working out the percentage size difference, and adding that to attack.
        // EXAMPLE:
        // damage = 10
        // defense = 15
        // defenseImpact = 0.66
        // finalDamage = damage * 0.66 = round(6.6) = 7
        double defenseImpact = (double)damage / targetDefense;                      // Cast to double to avoid integer division bugs
        double finalDamage = Math.Round(damage * defenseImpact);


        target.TakeDamage((int)finalDamage);
        return "";
    }
}