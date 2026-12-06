// See https://aka.ms/new-console-template for more information

using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.WriteLine("-- Використання стандартних - вбудованих делегатів");

//У С# взяли і придумали свої делегати
//Придумали делегата, який повертає значення bool 
//і примає 1 параметр і при цьому делегат є generic - Шаблоний

//Predicate<int> myCallback = IsEvenNumber; // Цей делегат відповідає нашій фукнції

int[] myList = { 34, 78, 1, 7, 2, 89, 12}; //Треба зробити пошук праних числе в даному масиві
//Для пошуку у C# є розширяючі методи, які уже написані
//Буду брати метод FindAll() - приймає на себе вказівник на метод, який треба шукати
//var result = myList.ToList().FindAll(myCallback); //буде робити пошук по List елементів
//var result = myList.ToList().FindAll((x) => (x%2)==0); //буде робити пошук по List елементів
//анонімний делегат - тобто у середині ми створили делегат - анонімний метод, який вкионує роботу
var result = myList.ToList().FindAll(delegate (int x)
{
    return (x % 2) == 0;
});

Console.WriteLine("Парні елемент в колекції");
foreach(int item in result)
{
    Console.Write($"{item}\t");
}
Console.WriteLine();
//static bool IsEvenNumber(int i) //приймає int вертає bool - нам треба такий делегат
//{
//    return (i % 2) == 0;
//}
