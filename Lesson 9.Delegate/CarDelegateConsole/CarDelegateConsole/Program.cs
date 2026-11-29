// See https://aka.ms/new-console-template for more information

using System.Text;

namespace CarDelegateConsole;

class Program
{
    public static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        //У авмоліля може бути магнітола
        //Може не бути магнітоли - там пусте місце
        //Може бути магнітола - монохромна - чорнобіла
        //Може бути магнітола - кольорова
        Console.WriteLine("-- Приклад використання автомобіля --!");

        MyCar auto = new MyCar("Renault Megane 3", 180, 20);
        //MyCar auto = new MyCar();
        //auto.RegisterDisplay(MessageColor); //вказуємо, що авто має дисплей
        //auto.RegisterDisplay(MessageMonochrome);
        //Хочу, щоб авто мало 2 телевізора
        auto.OnCarDisplay += MessageColor; //Кольоровий дисплей
        auto.OnCarDisplay += MessageMonochrome; //Чорнобілий дисплей

        //Console.WriteLine(auto.ToString());
        Console.WriteLine(auto);

        Console.WriteLine("Розганяю авто---------");
        int speed = 20;
        for (int i = 0; i < 10; i++)
        {
            speed += 20; //40 Швидкість
            Console.WriteLine("Здаю швидкість: " + speed);
            auto.CurrentSpeed = speed;
        }
    }

    public static void MessageMonochrome(string msg) //звичайна консоль - монохромний
    {
        Console.WriteLine(msg);
    }
    public static void MessageColor(string msg) //кольоровий дисплей
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
    }
}



