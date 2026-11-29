using System;
using System.Collections.Generic;

public class MyPriorityQueue<T>
{
    private readonly List<(T Item, int Priority)> _items = new();

    public int Count => _items.Count;

    public bool IsEmpty => _items.Count == 0;

    public void Enqueue(T item, int priority)
    {
        int index = _items.Count;
        while (index > 0 && _items[index - 1].Priority > priority)
            index--;

        _items.Insert(index, (item, priority));
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Черга порожня");

        return _items[0].Item;
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Черга порожня");

        T item = _items[0].Item;
        _items.RemoveAt(0);
        return item;
    }

    public bool Contains(T item)
    {
        foreach (var entry in _items)
        {
            if (EqualityComparer<T>.Default.Equals(entry.Item, item))
                return true;
        }

        return false;
    }

    public void Clear() => _items.Clear();
}

public static class Task2
{
    public static void Run()
    {
        var queue = new MyPriorityQueue<string>();
        queue.Enqueue("низький", 3);
        queue.Enqueue("високий", 1);
        queue.Enqueue("середній", 2);
        queue.Enqueue("високий 2", 1);

        Console.WriteLine($"Count: {queue.Count}");
        Console.WriteLine($"Peek: {queue.Peek()}");
        Console.WriteLine($"Contains середній: {queue.Contains("середній")}");

        while (!queue.IsEmpty)
            Console.WriteLine(queue.Dequeue());
    }
}
