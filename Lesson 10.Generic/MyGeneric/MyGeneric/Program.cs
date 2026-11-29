// See https://aka.ms/new-console-template for more information

using MyGeneric;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("-- Працюємо із Generic --");

//int a = "12";
//string str = 12;

Box<int> myInt = new Box<int>(23);
Console.WriteLine(myInt);
Box<string> myStr = new Box<string>("Сало");
Console.WriteLine(myStr);
var dd = new Box<double>(23);
Console.WriteLine(dd);
Box<int> ss = new (23);
Console.WriteLine(ss);