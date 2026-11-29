// See https://aka.ms/new-console-template for more information

//using System.Collections;
using ExampleGeneric;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

/*
Console.WriteLine("-- Object і його використання --");

int a = 12;
//boxing - запакували в object
object ivan = (object)a; //тип int присвоїли object
Console.WriteLine("object = " + ivan);
int c = (int)ivan; //unboxing - для того, щоб на співбесіді було цікавіше
Console.WriteLine("c = "+c);

ArrayList arrayList = new ArrayList(); //він працює із object
arrayList.Add(23);
arrayList.Add(45.22);
arrayList.Add("Смачний сніг :)");

Console.WriteLine("Набір елементів ArrayList");
foreach(var item in arrayList)
    Console.WriteLine(item);

var items = new List<int>();//Це готовий список для зберігання даних
items.Add(23);
//items.Add("Сало"); //лише типи згідно Generic
char ch = 'o';
items.Add(ch); //символ перевоело в int автоматично по таблиці кодування

foreach(var val in items)
{
    Console.WriteLine("val = " + val);
}
*/

Console.WriteLine("-- Тест Swap --");

MySwap<int> swap = new MySwap<int>(23, 78);
Console.WriteLine(swap);
swap.Swap();
Console.WriteLine(swap);