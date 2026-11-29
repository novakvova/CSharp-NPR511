// See https://aka.ms/new-console-template for more information

using System.Text;

namespace SimpleDelegate;

//Це код у старому стилі

class Program
{
    //У нас завжди має на перед бути створений делегат для фукнції - методу
    //Делегат має таку саму структуру, як фукнція, але прий цьому додвється delegate
    delegate void MyMessageDelegate(string str); // - це клас - просто він прихований
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("-- Робота з делегатами --");

        //Делегат - це вказіник на метод.
        //для побудови делегату використовуємо ключове слова delegate
        //Якщо делегат - це клас, то на основі класу можна створити об'єкт - змінна
        //MyMessageDelegate msgDelegate = ReadMessage; //делегат вказує на фукнцію
        //Через делегат можна викликати функцію
        //msgDelegate("Сало - це круто :)");

        int messageType = 0;
        Console.WriteLine("Який тип повідомлення " +
            "Ви хочтете отримати(1 - попередження, 2 - критична помилка):");
        Console.Write("->_");
        messageType = int.Parse(Console.ReadLine()); //Отримуємо тип повідомлення
        MyMessageDelegate? msgDelegate = null; //делегат пустий і нікуди не вказує
        if (messageType == 1)
            msgDelegate = YellowMessage;
        else
            msgDelegate = ReadMessage;

        //msgDelegate("Зверніть у СТО - трапилася халепа!");
        msgDelegate.Invoke("Зверніть у СТО - трапилася халепа!");

    }

    //Оголосимо фукнцію Наприклад вивід повідмлення певним кольором
    public static void ReadMessage(string msg) // для делегату
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor(); //відновити колір консолі назад
    }
    public static void YellowMessage(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(msg);
        Console.ResetColor();
    }
}


