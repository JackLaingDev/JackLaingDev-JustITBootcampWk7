using RPG_extended;

public class Item
{
    private string _name;
    private int _value;
    private int _stat;

    public Item(string name, int value, int stat)
    {
        this._name = name;
        this._value = value;
        this._stat = stat;
    }

    public string getName()
    {
        return _name;
    }

    public int getValue()
    {
        return _value;
    }

    public int getStat()
    {
        return _stat;
    }
}