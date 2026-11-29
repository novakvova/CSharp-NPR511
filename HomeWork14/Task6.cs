using System;
using System.Collections.Generic;
using System.Linq;

public static class Task6
{
    public static object FindMedian<T>(IEnumerable<T> source) where T : IComparable<T>
    {
        List<T> sorted = source.OrderBy(x => x).ToList();

        if (sorted.Count == 0)
            throw new InvalidOperationException("Колекція порожня");

        int middle = sorted.Count / 2;

        if (sorted.Count % 2 == 1)
            return sorted[middle];

        T left = sorted[middle - 1];
        T right = sorted[middle];

        if (left is int or long or double or float or decimal or short or byte)
            return (Convert.ToDouble(left) + Convert.ToDouble(right)) / 2;

        return left;
    }

    public static void Run()
    {
        Console.WriteLine(FindMedian(new[] { 5, 2, 9, 1, 6 }));
        Console.WriteLine(FindMedian(new[] { "apple", "banana", "cherry", "date", "fig" }));
        Console.WriteLine(FindMedian(new[] { 4, 1, 7, 9, 3, 8 }));
        Console.WriteLine(FindMedian(new[] { "apple", "banana", "cherry", "date" }));
    }
}
