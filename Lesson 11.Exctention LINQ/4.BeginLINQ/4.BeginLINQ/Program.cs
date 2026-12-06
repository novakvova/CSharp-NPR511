// See https://aka.ms/new-console-template for more information

using _4.BeginLINQ;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

//Є Мова запитів SQL - це дуже класно і чудово
//У C# - ми хочемо зробити SQL, але для об'єктів
//Тобто свою власну мову запитів, але для C#
//і щоб дана мова була схожа на SQL

//Ми хочемо, щоб ця мова могла керувати багатьма речами
//SQL, XML, Object, ...

//Дана мова має назву LINQ
//LINQ - обробка колецій даних

int[] list = {23, 67, 9, 5,  7, 9, 12, 63, 50, 33};

//Це запис дуже схожий до SQL - але на C#
//Він перебрає усі елементи в list - кожен кладе в x
//where перевіряє умову
//select - читає дані
var itemsFind = from x in list
                where x > 12
                select x;

Console.WriteLine("Здайні елементи > 12");

foreach(var item in itemsFind)
{
    Console.Write($"{item}\t");
}

//Трошки інше використання LINQ за допомогою розширяючих методів LINQ
string[] names = { "Світлана", "Олена", "Сніжана", "Вова", "Степан" };
//Знайти усі імена, які починаються на С
//IEnumerable - Це список, який можна перебирати через foreach
IEnumerable<string> result = names.Where(x => x.StartsWith("С"));

Console.WriteLine("\n\nІмена, які починаються на C");
foreach(var item in result)
{
    Console.Write($"{item}\t");
}
Console.WriteLine();


Firma[] firmas =
{
    new Firma()
    {
        Name = "Glovo",
        PIB = "Мельник Семен Васильович",
        Profile = ProfileBisnes.Marketing,
        Address = "Соборна 23",
        Count = 200
    },
    new Firma()
    {
        Name = "Rozetka",
        PIB = "Шевченко Олександр Петрович",
        Profile = ProfileBisnes.Marketing,
        Address = "Київ, Хрещатик 10",
        Count = 150
    },
    new Firma()
    {
        Name = "Nova Poshta",
        PIB = "Коваленко Андрій Іванович",
        Profile = ProfileBisnes.Logistics,
        Address = "Київ, вул. Столичне шосе 103",
        Count = 300
    },
    new Firma()
    {
        Name = "Uklon",
        PIB = "Бондаренко Ігор Миколайович",
        Profile = ProfileBisnes.Transport,
        Address = "Київ, вул. Саксаганського 120",
        Count = 100
    },
    new Firma()
    {
        Name = "Silpo",
        PIB = "Ткаченко Дмитро Сергійович",
        Profile = ProfileBisnes.Trade,
        Address = "Київ, вул. Берковецька 6",
        Count = 250
    },
    new Firma()
    {
        Name = "АТБ",
        PIB = "Мороз Віктор Олександрович",
        Profile = ProfileBisnes.Trade,
        Address = "Дніпро, вул. Незалежності 15",
        Count = 400
    },
    new Firma()
    {
        Name = "Epicentr",
        PIB = "Лисенко Роман Володимирович",
        Profile = ProfileBisnes.Trade,
        Address = "Київ, вул. Полярна 20",
        Count = 350
    },
    new Firma()
    {
        Name = "Microsoft",
        PIB = "Павленко Максим Ігорович",
        Profile = ProfileBisnes.IT,
        Address = "Київ, вул. Ділова 5",
        Count = 500
    },
    new Firma()
    {
        Name = "SoftServe",
        PIB = "Кравченко Олег Петрович",
        Profile = ProfileBisnes.IT,
        Address = "Львів, вул. Садова 2",
        Count = 450
    },
    new Firma()
    {
        Name = "EPAM",
        PIB = "Романенко Юрій Васильович",
        Profile = ProfileBisnes.IT,
        Address = "Київ, вул. Жилянська 75",
        Count = 600
    },
    new Firma()
    {
        Name = "Samsung",
        PIB = "Гриценко Павло Андрійович",
        Profile = ProfileBisnes.Technology,
        Address = "Київ, вул. Антоновича 50",
        Count = 180
    },
    new Firma()
    {
        Name = "Apple",
        PIB = "Савченко Артем Олександрович",
        Profile = ProfileBisnes.Technology,
        Address = "Львів, просп. Свободи 10",
        Count = 220
    },
    new Firma()
    {
        Name = "Toyota",
        PIB = "Мазур Володимир Іванович",
        Profile = ProfileBisnes.Transport,
        Address = "Рівне, вул. Київська 77",
        Count = 130
    },
    new Firma()
    {
        Name = "BMW",
        PIB = "Захарченко Сергій Миколайович",
        Profile = ProfileBisnes.Transport,
        Address = "Одеса, вул. Балківська 25",
        Count = 160
    },
    new Firma()
    {
        Name = "McDonald's",
        PIB = "Данилюк Олексій Петрович",
        Profile = ProfileBisnes.Food,
        Address = "Київ, вул. Хрещатик 19",
        Count = 280
    },
    new Firma()
    {
        Name = "KFC",
        PIB = "Остапенко Іван Сергійович",
        Profile = ProfileBisnes.Food,
        Address = "Львів, вул. Городоцька 50",
        Count = 190
    },
    new Firma()
    {
        Name = "WOG",
        PIB = "Кириленко Михайло Олександрович",
        Profile = ProfileBisnes.Energy,
        Address = "Рівне, вул. Соборна 100",
        Count = 170
    },
    new Firma()
    {
        Name = "OKKO",
        PIB = "Білоус Андрій Вікторович",
        Profile = ProfileBisnes.Energy,
        Address = "Луцьк, вул. Ковельська 15",
        Count = 210
    },
    new Firma()
    {
        Name = "Lifecell",
        PIB = "Федоренко Денис Олегович",
        Profile = ProfileBisnes.Telecommunication,
        Address = "Київ, вул. Амосова 12",
        Count = 140
    },
    new Firma()
    {
        Name = "Vodafone",
        PIB = "Клименко Віталій Сергійович",
        Profile = ProfileBisnes.Telecommunication,
        Address = "Харків, вул. Сумська 35",
        Count = 230
    }
};

//Усі фірми
var all = from x in firmas
          select x;

Console.WriteLine("Усі фрми, які ми маємо");
foreach (var f in all)
{
    Console.WriteLine("f => " + f.Name);
}

Console.WriteLine("Фірми, які у назві мають слова Food -> Profile:");
var findFood = from x in firmas
               where x.Profile == ProfileBisnes.Food
               select x;
foreach(var x in findFood)
{
    Console.WriteLine("f => " + x.Name);
}


Console.WriteLine("Кількість > 300:");
var findCount = from x in firmas
               where x.Count > 300
               select x;
foreach (var x in findCount)
{
    Console.WriteLine("f => " + x.Name);
}
