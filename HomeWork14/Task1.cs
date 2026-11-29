using System;

public static class Task1
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static void Run()
    {
        int x = 1, y = 2;
        Swap(ref x, ref y);
        Console.WriteLine($"x={x}, y={y}");

        string s1 = "a", s2 = "b";
        Swap(ref s1, ref s2);
        Console.WriteLine($"s1={s1}, s2={s2}");
    }
}
