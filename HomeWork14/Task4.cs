using System;
using System.Collections;
using System.Collections.Generic;

public class SinglyLinkedList<T> : IEnumerable<T>
{
    private class Node
    {
        public T Data;
        public Node? Next;

        public Node(T data)
        {
            Data = data;
        }
    }

    private Node? _head;
    private Node? _tail;

    public int Count { get; private set; }

    public bool IsEmpty => Count == 0;

    public void AddFirst(T item)
    {
        var node = new Node(item) { Next = _head };
        _head = node;

        if (_tail == null)
            _tail = node;

        Count++;
    }

    public void AddLast(T item)
    {
        var node = new Node(item);

        if (_tail == null)
        {
            _head = node;
            _tail = node;
        }
        else
        {
            _tail.Next = node;
            _tail = node;
        }

        Count++;
    }

    public T RemoveFirst()
    {
        if (_head == null)
            throw new InvalidOperationException("Список порожній");

        T data = _head.Data;
        _head = _head.Next;

        if (_head == null)
            _tail = null;

        Count--;
        return data;
    }

    public bool Remove(T item)
    {
        Node? previous = null;
        Node? current = _head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Data, item))
            {
                if (previous == null)
                    _head = current.Next;
                else
                    previous.Next = current.Next;

                if (current == _tail)
                    _tail = previous;

                Count--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false;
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
        _head = null;
        _tail = null;
        Count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (Node? current = _head; current != null; current = current.Next)
            yield return current.Data;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class Task4
{
    public static void Run()
    {
        var list = new SinglyLinkedList<string>();
        list.AddLast("B");
        list.AddLast("C");
        list.AddFirst("A");

        Console.WriteLine($"Count: {list.Count}");
        Console.WriteLine($"Елементи: {string.Join(", ", list)}");
        Console.WriteLine($"Contains C: {list.Contains("C")}");

        list.Remove("B");
        Console.WriteLine($"Після Remove(B): {string.Join(", ", list)}");
        Console.WriteLine($"RemoveFirst: {list.RemoveFirst()}");
    }
}
