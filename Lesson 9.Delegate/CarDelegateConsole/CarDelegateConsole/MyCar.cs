namespace CarDelegateConsole;

//Цей делегат - це є дисплей в автомобілі
//Якщо він наявний, то він вказує на метод - дисплей,
//який вивводить інформацію користувачу
public delegate void CarDisplayDelegate(string msg);
public class MyCar
{
    private string _petName; //назва авто
    private int _currentSpeed; //поточна швидкість
    private int _maxSpeed;
    //Дисплей, який є в автомобілі для виводу інформації
    private CarDisplayDelegate? _displayDelegate = null; //диплею немає на початку
    //для спрощення роботи з делегатом придумали подію
    public event CarDisplayDelegate OnCarDisplay; //Це подія, аналогічно, який взичайни делегат
    //1. Реєстрація, того, що у нас є екран
    public void RegisterDisplay(CarDisplayDelegate carDelegate)
    {
        _displayDelegate = carDelegate; //маємо в авто дисплей
    }

    public void UnRegisterDisplay() //виняли дисплей з авто
    { _displayDelegate = null; }

    public MyCar()
    {
        _currentSpeed = 0;
        _maxSpeed = 200;
        _petName = "bmw e39";
    }
    public MyCar(string petName, int maxSpeed, int currentSpeed)
    {
        _petName=petName;
        _maxSpeed=maxSpeed;
        _currentSpeed=currentSpeed;
    }

    public override string ToString()
    {
        return $"Назва: {_petName}\tМаксимальна швидкість: {_maxSpeed}\t" +
            $"Поточна швидкість: {_currentSpeed}";
    }

    //Зміна швидкості авто 
    public int CurrentSpeed //Задаємо шкидікість для авто
    {
        set
        {
            if(value>_maxSpeed)
            {
                if(_displayDelegate!=null)
                {
                    _displayDelegate("Досягли максимальної швидкості "+_maxSpeed);
                }
                if (OnCarDisplay != null)
                {
                    OnCarDisplay("Працює подія. Щось Ви дуже навалюєте " + _maxSpeed);
                }
                _currentSpeed = _maxSpeed;
                return;
            }
            _currentSpeed = value;
        }
    }

}
