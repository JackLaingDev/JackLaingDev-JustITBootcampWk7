using RPG_extended;

public class Enemy : Character
{

    public Enemy(string name, int health, int mana, int attack, int defense)
                : base(name, health, mana, attack, defense)
    {
        // Enemy currently does not need any specific characteristics
    }
    
    public override string Attack(Character target)
    {
        base.Attack(target);
        return "ARGH MONSTER SOUNDS!!!!";
    }


}