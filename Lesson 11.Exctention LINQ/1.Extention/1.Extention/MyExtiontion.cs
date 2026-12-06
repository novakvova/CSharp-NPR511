namespace _1.Extention;

//Клас буде містити розширяючі методи для типів
public static class MyExtiontion
{
    //Буде повертати рядок, який вийде у етапі створення
    //обрізаного рядка
    public static string GetShortString(this string str)
    {
        //Обрізаємо рядок до 10 символів
        string result = str.Substring(0, 10);
        return result; //повертаємо обрізаний рядок
    }
    /// <summary>
    /// Перетворює рядок в тип int, якщо помилка видаємо повідомлення
    /// </summary>
    /// <param name="str">Вхідний рядок</param>
    /// <returns>значення, якщо помилка, то буде 0</returns>
    public static int MyGetInt(this string str) // Буде рядок петворювати в int
    {
        try
        {
            int result = int.Parse(str);
            return result;
        }
        catch(Exception ex)
        {
            Console.WriteLine("Не вірний формат даних!");
            return 0;
        }
    }
}
