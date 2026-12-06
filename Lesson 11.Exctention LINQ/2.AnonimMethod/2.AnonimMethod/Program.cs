// See https://aka.ms/new-console-template for more information

using System.Reflection.Metadata.Ecma335;
using System.Text;

class Program
{
    //Створив делегат, який вказує на метод, який примає 2 параметра
    //і повертає ціле число
    delegate int MyOperationDelegate(int x, int y);
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Анонімні методи - Лямбда вирази");

        //Делагати - Вказівник на метод, тобто ми можемо робии вказівники
        //на методи за допомогою делегатів
        //Для того, щоб працював делегат, його потрібно зробити функцію на 
        //яку буде вказувати певний делегат і делегат зможе її вкиликати через
        //вказівник.
        //Делегат вказує на метод
        MyOperationDelegate myOperation = MyDodaty;
        Console.WriteLine("12+34 = "+ myOperation(23,34));

        //Для спрощення придумали анонімні функції, тобто, які
        //не мають назви і викликаєть лише для певного телегату
        //Давайте створимо анонімну функцію для делегату - віднімання
        MyOperationDelegate myMinusDelegate = (x, y) => x - y;
        Console.WriteLine("34-9 = " + myMinusDelegate(34,9));

        MyOperationDelegate myDobutokDelegate = (x, y) =>
        {
            return x * y;
        };

        Console.WriteLine("4*7 = " + myDobutokDelegate(4,7));
    }
    //метод на який може вказувати делегат
    public static int MyDodaty(int x, int y)
    {
        return x + y;
    }
}




