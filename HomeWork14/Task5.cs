using System;
using System.Collections;
using System.Collections.Generic;

public class DoublyLinkedList<T> : IEnumerable<T>
{
    private class Node
    {
        public T Data;
        public Node? Prev;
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

        if (_head != null)
            _head.Prev = node;
        else
            _tail = node;

        _head = node;
        Count++;
    }

    public void AddLast(T item)
    {
        var node = new Node(item) { Prev = _tail };

        if (_tail != null)
            _tail.Next = node;
        else
            _head = node;

        _tail = node;
        Count++;
    }

    public T RemoveFirst()
    {
        if (_head == null)
            throw new InvalidOperationException("Список порожній");

        T data = _head.Data;
        RemoveNode(_head);
        return data;
    }

    public T RemoveLast()
    {
        if (_tail == null)
            throw new InvalidOperationException("Список порожній");

        T data = _tail.Data;
        RemoveNode(_tail);
        return data;
    }

    public bool Remove(T item)
    {
        Node? current = _head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Data, item))
            {
                RemoveNode(current);
                return true;
            }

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

    public IEnumerable<T> Backward()
    {
        for (Node? current = _tail; current != null; current = current.Prev)
            yield return current.Data;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (Node? current = _head; current != null; current = current.Next)
            yield return current.Data;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void RemoveNode(Node node)
    {
        if (node.Prev != null)
            node.Prev.Next = node.Next;
        else
            _head = node.Next;

        if (node.Next != null)
            node.Next.Prev = node.Prev;
        else
            _tail = node.Prev;

        Count--;
    }
}

public static class Task5
{
    public static void Run()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(2);
        list.AddLast(3);
        list.AddFirst(1);

        Console.WriteLine($"Вперед: {string.Join(", ", list)}");
        Console.WriteLine($"Назад: {string.Join(", ", list.Backward())}");
        Console.WriteLine($"RemoveLast: {list.RemoveLast()}");
        Console.WriteLine($"Contains 2: {list.Contains(2)}");
        Console.WriteLine($"Count: {list.Count}");
    }
}
