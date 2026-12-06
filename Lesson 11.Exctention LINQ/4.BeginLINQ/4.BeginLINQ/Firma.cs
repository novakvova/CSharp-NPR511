namespace _4.BeginLINQ;

public enum ProfileBisnes
{
    Marketing,
    IT,
    Logistics,
    Transport,
    Trade,
    Technology,
    Food,
    Energy,
    Telecommunication,
}

public class Firma
{
    //Назва фірми
    public string Name { get; set; } = null!;
    //Профіль бізнесу
    public ProfileBisnes Profile { get; set; }
    //Дикетор
    public string PIB { get; set; } = null!;
    //Кількість співробітників
    public int Count { get; set; }
    //Адреса
    public string Address { get; set; } = null!;
}
