namespace ExampleGeneric;

//Змінюю значення двох змінних
public class MySwap<T>
{
    //Мають однаковий тип згідно шаблону
    private T _a;
    private T _b;
    public MySwap(T a, T b)
    {
        _a = a; 
        _b = b;
    }
    public override string ToString()
    {
        return $"a = {_a}\tb={_b}";
    }

    public void Swap()
    {
        T temp = _a;
        _a = _b;
        _b = temp;
    }
}
