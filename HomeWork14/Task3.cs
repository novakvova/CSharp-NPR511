using System;
using System.Collections;
using System.Collections.Generic;

public class CircularQueue<T> : IEnumerable<T>
{
    private readonly T[] _buffer;
    private int _head;
    private int _tail;

    public CircularQueue(int capacity)
    {
        _buffer = new T[capacity];
    }

    public int Count { get; private set; }

    public int Capacity => _buffer.Length;

    public bool IsEmpty => Count == 0;

    public bool IsFull => Count == _buffer.Length;

    public void Enqueue(T item)
    {
        if (IsFull)
            throw new InvalidOperationException("Черга заповнена");

        _buffer[_tail] = item;
        _tail = (_tail + 1) % _buffer.Length;
        Count++;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Черга порожня");

        return _buffer[_head];
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Черга порожня");

        T item = _buffer[_head];
        _buffer[_head] = default!;
        _head = (_head + 1) % _buffer.Length;
        Count--;
        return item;
    }

    public bool Contains(T item)
    {
        foreach (T value in this)
        {
            if (EqualityComparer<T>.Default.Equals(value, item))
                return true;
        }

        return false;
    }

    public void Clear()
    {
        Array.Clear(_buffer, 0, _buffer.Length);
        _head = 0;
        _tail = 0;
        Count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
            yield return _buffer[(_head + i) % _buffer.Length];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class Task3
{
    public static void Run()
    {
        var queue = new CircularQueue<int>(3);
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        Console.WriteLine($"IsFull: {queue.IsFull}");
        Console.WriteLine($"Dequeue: {queue.Dequeue()}");

        queue.Enqueue(4);

        Console.WriteLine($"Contains 4: {queue.Contains(4)}");
        Console.WriteLine($"Елементи: {string.Join(", ", queue)}");
        Console.WriteLine($"Peek: {queue.Peek()}");
    }
}
