namespace MyGeneric;

public class Box<Alina> //Ми вказуємо назву, яку ми самі придумали для типу Generic
{
    private Alina _value;

    //public Box(Alina value) => _value = value;
    public Box(Alina value)
    {
        _value = value;
    }

    public Alina Value
    {
        get => _value;
        set => _value = value;
    }
    public override string ToString() => 
        $"Box{typeof(Alina).Name}: {_value}";
}
