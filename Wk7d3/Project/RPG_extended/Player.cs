using RPG_extended;

public class Player : Character
{
    // Player specific fields
    private List<Item> _inventory;


    public Player(string name) : base(name, 100, 100, 14, 17)
    {
        this._inventory = new List<Item>();
    }

    // Methods specific to the player

    public void PickUpItem(Item item)
    {
        _inventory.Add(item);
    }

    public void DropItem(Item item)
    {
        _inventory.Remove(item);
    }

    public List<Item> GetInventory()
    {
        return _inventory;
    }

    public void UpgradeMana(int mana)
    {
        _stats[1] += mana;
    }

    public void UpgradeAttack(int attack)
    {
        _stats[2] += attack;
    }

    public void UpgradeDefense(int defense)
    {
        _stats[3] += defense;
    }

    public override string Attack(Character target)
    {
        base.Attack(target);
        return "Take that!";
    }


}