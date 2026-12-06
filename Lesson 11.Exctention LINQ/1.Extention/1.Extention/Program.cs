// See https://aka.ms/new-console-template for more information

using _1.Extention;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("-- Робота з розширяючими методами --");
///Розширяючі методи вони розширються функціонал певних типів
///за допомогою ключового клова this
///Для створення розширючих методів ми повинні зробити статичний метод
///класу і вказазати за допомогою слова this - тип, який хочемо розширити
///У мене є string - я хочу до нього додати метод, свій
///який розширить фукнціонал string - Щоб він обрізва речення до 10 символів

string str = "Слвай Україні - Героям слава";
Console.WriteLine("Вхідний рядок "+ str);

string strShort = str.GetShortString(); // викликаю свій розширяючий метод

Console.WriteLine("Short STR = "+strShort);

Console.WriteLine("Скільки Вам років:");
string strAge = Console.ReadLine() ?? "";
int age = strAge.MyGetInt();
Console.WriteLine("Ваш вік, як ціле число = " + age);



